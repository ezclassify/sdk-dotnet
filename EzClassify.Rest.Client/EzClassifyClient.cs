using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace EzClassify;

/// <summary>Response from <see cref="EzClassifyClient.PingAsync"/>.</summary>
public sealed record PingResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="engineVersion">Engine version currently running on the rest-api.</param>
    /// <param name="engineSha">Git commit SHA of the deployed rest-api build (empty string when unavailable).</param>
    /// <param name="gitTag">Git tag of the deployed rest-api build (empty string when unavailable).</param>
    public PingResult(string engineVersion, string engineSha, string gitTag)
    {
        EngineVersion = engineVersion ?? throw new ArgumentNullException(nameof(engineVersion));
        EngineSha = engineSha ?? throw new ArgumentNullException(nameof(engineSha));
        GitTag = gitTag ?? throw new ArgumentNullException(nameof(gitTag));
    }

    /// <summary>Engine version currently running on the rest-api.</summary>
    public string EngineVersion { get; }

    /// <summary>Git commit SHA of the deployed rest-api build (empty string when unavailable).</summary>
    public string EngineSha { get; }

    /// <summary>Git tag of the deployed rest-api build (empty string when unavailable).</summary>
    public string GitTag { get; }
}

/// <summary>Controls response caching on one connected Context client; supplied when connecting and fixed for the client's lifetime.</summary>
public sealed record ContextCacheOptions
{
    /// <summary>Whether repeated read operations share validated responses.</summary>
    public bool Enabled { get; set; } = true;
}

/// <summary>
/// HTTP client for a running EzClassify REST API server.
///
/// <para>Uses the remote server's GET discovery and read endpoints and JSON POST
/// operation endpoints; no local runtime is required.</para>
///
/// <para>Example against the <c>capco-demo</c> Context of the free developer runtime, a demo
/// subset of IC Classification and Control Markings (CAPCO):</para>
/// <code>
/// using var ctx = await EzClassifyClient.ConnectAsync("http://localhost:3000", "capco-demo", "1.0.0");
/// var read = (await ctx.Scheme!.ValidateAsync("SECRET//NOFORN")).Result;   // read.Valid is true
/// var overall = (await ctx.Scheme.AggregateAsync(new[] {
///     "SECRET//REL TO USA, GBR, CAN", "CONFIDENTIAL//REL TO USA, GBR", "UNCLASSIFIED" })).Result;
/// // overall.Rendered is "SECRET//REL TO USA, GBR"
/// var decision = (await ctx.Access!.CheckByMarkingAsync(
///     "SECRET//NOFORN", """{"clearance":"SECRET","nationality":"GBR"}""")).Result;
/// // decision.Granted is false
/// </code>
///
/// <para>The root client provides server discovery and health operations.
/// <see cref="ConnectAsync(string, string, string?, CancellationToken)"/> returns a client bound
/// to a server-resolved Context for classification operations, pinned to a
/// concrete version or, with the version omitted or <c>latest</c>, following the
/// version the server chooses.</para>
///
/// <para>The application id in <see cref="RestClientCredentials"/> names the
/// calling application on Context requests so the runtime can count its usage.
/// It is not a credential.</para>
///
/// <para>Every call finishes within the request timeout, the
/// <see cref="HttpClient.Timeout"/> of the transport: 100 seconds on the
/// <see cref="HttpClient"/> the client creates for a base URL, and whatever
/// a supplied one is set to when the client is built. A supplied client whose
/// timeout is <see cref="Timeout.InfiniteTimeSpan"/>, a common setup when a
/// resilience handler such as Polly owns per-try timeouts, gets the same
/// 100 seconds as the whole-request deadline. The deadline covers
/// sending, the response and the whole body, including a handler or body
/// stream that ignores cancellation. A call that runs past it throws
/// <see cref="EzClassifyClientException"/> whose
/// <see cref="Exception.InnerException"/> is a <see cref="TimeoutException"/>.
/// A caller's <see cref="CancellationToken"/> that fires first still wins and
/// surfaces as <see cref="OperationCanceledException"/>.</para>
/// </summary>
public sealed class EzClassifyClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly TimeSpan _requestTimeout;
    private readonly bool _ownsClient;
    private readonly RestClientCredentials _credentials;
    // One generation for both caches below: a composition move starts a new one
    // and empties both under its lock.
    private readonly BindingGeneration _generation = new();
    private readonly ContextResponseCache _responseCache;
    // Connection state: what the client holds about the Context it is bound to,
    // apart from operation results: the description and the scheme resources.
    // ClearCache leaves it alone, and it has no lifetime of its own. It is
    // dropped only when the composition moves.
    private readonly ContextResponseCache _connectionState;
    private readonly bool _cacheEnabled = true;
    private int _versionWarnEmitted;

    // Context-binding state. Null on the root discovery client and populated
    // only on a client returned by ConnectAsync. A bound client with no version
    // segment is token-defaulted: its operation paths carry none, so the
    // server settles the version from the Context token, or the newest
    // published when there is none.
    private readonly string? _contextId;
    private readonly string? _ctxVersionSegment;
    private string? _resolvedVersion;
    // The composition the binding's answers name. Read and written under the
    // generation's lock.
    private string? _composition;

    /// <summary>
    /// Concrete version the bound Context resolved to, surfaced from the
    /// <c>X-EzClassify-Resolved-Version</c> response header. Populated at
    /// <see cref="ConnectAsync(string, string, string?, CancellationToken)"/>
    /// time and refreshed when a server response supplies the header. Cached
    /// calls do not contact the server. Null until a response supplies it.
    /// </summary>
    public string? ResolvedVersion => Volatile.Read(ref _resolvedVersion);

    /// <summary>
    /// Discard cached operation results without disconnecting this Context.
    /// Connection state stays: the description
    /// <see cref="DescribeContextAsync"/> returns and the scheme resources
    /// (summary, concepts, categories, formats, scopes and label presets).
    /// </summary>
    public void ClearCache() => _responseCache.Clear();

    // Test seams. The clock is the only one the cache reads for entry lifetimes;
    // the pending count lets a test see every caller of a concurrent call has
    // joined the in-flight entry.
    internal Func<DateTimeOffset> CacheClock { set => _responseCache.Clock = value; }

    internal int PendingCacheCallers => _responseCache.PendingCallers + _connectionState.PendingCallers;

    // The whole-request deadline this client settled on when it was built.
    internal TimeSpan RequestTimeout => _requestTimeout;

    /// <summary>
    /// Scheme-domain operations on the connected Context's primary scheme
    /// (<c>/v1/ctx/{ctxId}/{version}/scheme/*</c>). Null on the root discovery
    /// client. <see cref="Schemes"/> reaches the other schemes the Context holds.
    /// </summary>
    public ContextSchemeOps? Scheme { get; }

    /// <summary>
    /// The schemes the connected Context holds, each reached by its key. Null
    /// on the root discovery client.
    /// </summary>
    public ContextSchemes? Schemes { get; }

    /// <summary>
    /// Guide-domain operations bound to the connected Context
    /// (<c>/v1/ctx/{ctxId}/{version}/guide/*</c>). Null on the root discovery client.
    /// </summary>
    public ContextGuideOps? Guide { get; }

    /// <summary>
    /// Access-control operations bound to the connected Context
    /// (<c>/v1/ctx/{ctxId}/{version}/access/*</c>). Null on the root discovery client.
    /// </summary>
    public ContextAccessOps? Access { get; }

    /// <summary>
    /// Crosswalk operations bound to the connected Context
    /// (<c>/v1/ctx/{ctxId}/{version}/crosswalk/*</c>). Null on the root discovery client.
    /// </summary>
    public ContextCrosswalkOps? Crosswalk { get; }

    /// <summary>
    /// Document-level operations bound to the connected Context
    /// (<c>/v1/ctx/{ctxId}/{version}/document/*</c>). Null on the root discovery client.
    /// </summary>
    public ContextDocumentOps? Document { get; }

    /// <summary>
    /// The whole-request deadline when the transport sets none: the timeout of
    /// the <see cref="HttpClient"/> the client creates for a base URL, and of a
    /// supplied one whose timeout is infinite. It matches
    /// <see cref="HttpClient"/>'s own default.
    /// </summary>
    internal static readonly TimeSpan DefaultRequestTimeout = TimeSpan.FromSeconds(100);

    /// <summary>
    /// Create a root discovery client for <paramref name="baseUrl"/>. A new
    /// <see cref="HttpClient"/> is created and owned by this instance.
    /// </summary>
    public EzClassifyClient(string baseUrl)
        : this(baseUrl, RestClientCredentials.None)
    { }

    /// <summary>Create a root discovery client with independent caller and Context credentials.</summary>
    /// <param name="baseUrl">REST API base URL.</param>
    /// <param name="credentials">Caller and Context tokens and the application id.</param>
    /// <exception cref="ArgumentException"><paramref name="baseUrl"/> is empty or is not an absolute URL.</exception>
    public EzClassifyClient(string baseUrl, RestClientCredentials credentials)
        : this(CreateOwnedHttpClient(baseUrl, credentials), ownsClient: true, credentials, DefaultRequestTimeout)
    { }

    // Owned transport. A client that connects once at startup and lives for
    // days would otherwise hold its pooled connections indefinitely and keep
    // targeting a stale address after the rest-api's address moves behind a
    // load balancer or a rolling Kubernetes service. A bounded connection
    // lifetime forces periodic reconnects and DNS re-resolution. Callers who
    // supply their own HttpClient, including through IHttpClientFactory, own
    // this setting themselves. netstandard2.0 has no SocketsHttpHandler, so
    // that target keeps the platform default.
    //
    // The owned transport never follows a redirect. A 307 or 308 repeats the
    // request and its body, which would send a recorded guide decision twice,
    // and the client talks to one configured address. The redirect comes back
    // as the answer and surfaces as an EzClassifyClientException.
    private static HttpClient CreateOwnedHttpClient(string baseUrl, RestClientCredentials credentials)
    {
        var baseAddress = BaseAddressOf(baseUrl);
#if NET
        var handler = new System.Net.Http.SocketsHttpHandler
        {
            PooledConnectionLifetime = TimeSpan.FromMinutes(2),
            AllowAutoRedirect = false,
        };
        return new HttpClient(handler) { BaseAddress = baseAddress, Timeout = DefaultRequestTimeout };
#else
        var handler = new HttpClientHandler { AllowAutoRedirect = false };
        return new HttpClient(handler) { BaseAddress = baseAddress, Timeout = DefaultRequestTimeout };
#endif
    }

    // Public boundary: an empty or unparseable base URL is a caller mistake,
    // reported as ArgumentException naming the parameter rather than as the
    // NullReferenceException or UriFormatException the raw construction gives.
    private static Uri BaseAddressOf(string baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
            throw new ArgumentException("baseUrl must not be empty", nameof(baseUrl));
        if (!Uri.TryCreate(baseUrl.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var uri))
            throw new ArgumentException("baseUrl must be an absolute URL", nameof(baseUrl));
        return uri;
    }

    // The request timeout is the transport's own, read once when the client is
    // built so a later change to the HttpClient cannot lift the bound. Every
    // request is held to it as one deadline, whatever the handler underneath
    // does. An infinite timeout is how IHttpClientFactory setups hand per-try
    // timeouts to a resilience handler such as Polly; the handler bounds each
    // attempt, but nothing would bound the call as a whole, and a stalled
    // server or a handler that ignores cancellation could hold it open forever.
    // Such a client gets the default deadline instead. HttpClient refuses every
    // other value that is not positive, so infinite is the only one that can
    // reach this check.
    private static TimeSpan RequestTimeoutOf(HttpClient http, TimeSpan fallback)
    {
        var timeout = http.Timeout;
        return timeout <= TimeSpan.Zero ? fallback : timeout;
    }

    /// <summary>
    /// Create a client using a supplied <see cref="HttpClient"/>. The caller is
    /// responsible for the lifetime of <paramref name="httpClient"/>. It is used
    /// as given: the client it creates for a base URL refuses redirects, but a
    /// supplied handler that follows a 307 or 308 repeats the request and its
    /// body, which can send a recorded guide decision twice, so configure it
    /// not to follow redirects. Its
    /// <see cref="HttpClient.Timeout"/> is read now and bounds every request;
    /// an infinite one gets the default 100 seconds.
    /// </summary>
    public EzClassifyClient(HttpClient httpClient)
        : this(httpClient, RestClientCredentials.None)
    { }

    /// <summary>Create a client over a caller-owned transport with independent credentials.</summary>
    /// <param name="httpClient">Caller-owned HTTP transport. Its <see cref="HttpClient.Timeout"/> is read now and bounds every request; an infinite one gets the default 100 seconds.</param>
    /// <param name="credentials">Caller and Context tokens and the application id.</param>
    /// <exception cref="ArgumentException">The application id conflicts with a header already on the transport.</exception>
    public EzClassifyClient(HttpClient httpClient, RestClientCredentials credentials)
        : this(httpClient, ownsClient: false, credentials, DefaultRequestTimeout)
    { }

    // Caller-owned transport with a different fallback deadline, so tests can
    // reach the infinite-timeout path without waiting the full default.
    internal EzClassifyClient(HttpClient httpClient, TimeSpan defaultRequestTimeout)
        : this(httpClient, ownsClient: false, RestClientCredentials.None, defaultRequestTimeout)
    { }

    private EzClassifyClient(
        HttpClient http, bool ownsClient, RestClientCredentials credentials, TimeSpan defaultRequestTimeout)
    {
        if (http is null) throw new ArgumentNullException("httpClient");
        _requestTimeout = RequestTimeoutOf(http, defaultRequestTimeout);
        _responseCache = new ContextResponseCache(_generation);
        _connectionState = new ContextResponseCache(_generation);
        _http = http;
        _ownsClient = ownsClient;
        _credentials = credentials ?? RestClientCredentials.None;
        _credentials.ValidateTransport(http);
    }

    // Context-binding constructor. The version segment is the literal that goes
    // into the URL: a concrete semver, "latest", or null when the caller named
    // no version, in which case operation paths carry no segment and the server
    // settles the version (the Context token's default, else the newest
    // installed). Either way the concrete version comes back in
    // X-EzClassify-Resolved-Version.
    private EzClassifyClient(
        HttpClient http,
        string contextId,
        string? versionSegment,
        bool ownsClient,
        RestClientCredentials credentials,
        ContextCacheOptions cacheOptions)
    {
        if (http is null) throw new ArgumentNullException("httpClient");
        if (string.IsNullOrEmpty(contextId)) throw new ArgumentException("contextId must not be empty", nameof(contextId));
        RefuseDotSegment(contextId, nameof(contextId));
        RefuseDotSegment(versionSegment, "version");
        _requestTimeout = RequestTimeoutOf(http, DefaultRequestTimeout);
        _responseCache = new ContextResponseCache(_generation);
        _connectionState = new ContextResponseCache(_generation);
        _http = http;
        _ownsClient = ownsClient;
        _credentials = credentials ?? RestClientCredentials.None;
        _credentials.ValidateTransport(http);
        _contextId = contextId;
        _ctxVersionSegment = versionSegment;
        if (cacheOptions is null) throw new ArgumentNullException(nameof(cacheOptions));
        _cacheEnabled = cacheOptions.Enabled;
        Scheme = new ContextSchemeOps(this, key: null);
        Schemes = new ContextSchemes(this);
        Guide = new ContextGuideOps(this);
        Access = new ContextAccessOps(this);
        Crosswalk = new ContextCrosswalkOps(this);
        Document = new ContextDocumentOps(this);
    }

    /// <summary>
    /// Connect to a named, versioned Context on a running EzClassify REST API
    /// and return a context-bound client. Every operation on the returned
    /// client routes through <c>/v1/ctx/{contextId}/{version}/*</c>; request
    /// bodies carry payload only; the context selects the scheme, guides, and
    /// access policy.
    /// </summary>
    /// <param name="baseUrl">Base URL of the REST API, e.g. <c>http://localhost:3000</c>.</param>
    /// <param name="contextId">Published Context id to bind to.</param>
    /// <param name="version">
    /// Concrete semver to pin. Omit it (null or empty) to let the server choose:
    /// the Context token's default version, or the newest published. Operation
    /// paths then carry no version segment. <c>latest</c> asks for the newest
    /// published by name. The resolved concrete version is available on
    /// <see cref="ResolvedVersion"/> after this call.
    /// </param>
    /// <param name="cancellationToken">Cancels the Context description read.</param>
    /// <exception cref="ArgumentException">A Context id or version is a literal dot segment, or the application id conflicts with a header already on the supplied transport.</exception>
    /// <exception cref="EzClassifyClientException">The server refused the binding, such as an unknown Context, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The Context description is a body the contract does not allow; <see cref="JsonException.Path"/> names the member, such as <c>$.schemes</c>.</exception>
    public static async Task<EzClassifyClient> ConnectAsync(
        string baseUrl,
        string contextId,
        string? version = null,
        CancellationToken cancellationToken = default)
    {
        return await ConnectAsync(
            baseUrl, contextId, version, RestClientCredentials.None, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Connect with independent caller identity and Context authorization.</summary>
    /// <param name="baseUrl">REST API base URL.</param>
    /// <param name="contextId">Published Context id.</param>
    /// <param name="version">Concrete version, or <c>null</c> to let the server choose: the Context token's default version, or the newest published.</param>
    /// <param name="credentials">Caller and Context tokens and the application id.</param>
    /// <param name="cancellationToken">Cancels the Context description read.</param>
    /// <returns>A resolved Context-bound client.</returns>
    /// <exception cref="ArgumentException">A Context id or version is a literal dot segment, or the application id conflicts with a header already on the supplied transport.</exception>
    /// <exception cref="EzClassifyClientException">The server refused the binding, such as an unknown Context, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The Context description is a body the contract does not allow; <see cref="JsonException.Path"/> names the member, such as <c>$.schemes</c>.</exception>
    public static Task<EzClassifyClient> ConnectAsync(
        string baseUrl,
        string contextId,
        string? version,
        RestClientCredentials credentials,
        CancellationToken cancellationToken = default) =>
        ConnectAsync(baseUrl, contextId, version, credentials, new ContextCacheOptions(), cancellationToken);

    /// <summary>Connect with credentials and explicit response-cache options.</summary>
    /// <param name="baseUrl">REST API base URL.</param>
    /// <param name="contextId">Published Context id.</param>
    /// <param name="version">Concrete version, or <c>null</c> to let the server choose: the Context token's default version, or the newest published.</param>
    /// <param name="credentials">Caller and Context tokens and the application id.</param>
    /// <param name="cacheOptions">Response-cache choices, fixed for the life of the returned client.</param>
    /// <param name="cancellationToken">Cancels the Context description read.</param>
    /// <returns>A resolved Context-bound client.</returns>
    /// <exception cref="ArgumentException">A Context id or version is a literal dot segment, or the application id conflicts with a header already on the supplied transport.</exception>
    /// <exception cref="EzClassifyClientException">The server refused the binding, such as an unknown Context, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The Context description is a body the contract does not allow; <see cref="JsonException.Path"/> names the member, such as <c>$.schemes</c>.</exception>
    public static async Task<EzClassifyClient> ConnectAsync(
        string baseUrl,
        string contextId,
        string? version,
        RestClientCredentials credentials,
        ContextCacheOptions cacheOptions,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(contextId)) throw new ArgumentException("contextId must not be empty", nameof(contextId));
        RefuseDotSegment(contextId, nameof(contextId));
        RefuseDotSegment(version, nameof(version));
        var http = CreateOwnedHttpClient(baseUrl, credentials);
        return await ConnectOwnedAsync(http, contextId, version, credentials, cacheOptions, cancellationToken)
            .ConfigureAwait(false);
    }

    // Owned-client connect core: the description read can fail (server down, unknown
    // context, cancellation), and the HttpClient created above must not leak
    // its handler and sockets on that path. Internal so the failure-path
    // disposal has direct test coverage.
    internal static async Task<EzClassifyClient> ConnectOwnedAsync(
        HttpClient http,
        string contextId,
        string? version,
        CancellationToken cancellationToken) =>
        await ConnectOwnedAsync(
            http, contextId, version, RestClientCredentials.None, cancellationToken).ConfigureAwait(false);

    internal static async Task<EzClassifyClient> ConnectOwnedAsync(
        HttpClient http,
        string contextId,
        string? version,
        RestClientCredentials credentials,
        CancellationToken cancellationToken) =>
        await ConnectOwnedAsync(
            http, contextId, version, credentials, new ContextCacheOptions(), cancellationToken).ConfigureAwait(false);

    internal static async Task<EzClassifyClient> ConnectOwnedAsync(
        HttpClient http,
        string contextId,
        string? version,
        RestClientCredentials credentials,
        ContextCacheOptions cacheOptions,
        CancellationToken cancellationToken)
    {
        try
        {
            var client = new EzClassifyClient(
                http, contextId, VersionSegmentOf(version), ownsClient: true, credentials, cacheOptions);
            await client.DescribeContextAsync(cancellationToken).ConfigureAwait(false);
            return client;
        }
        catch
        {
            http.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Connect to a named, versioned Context using a caller-supplied
    /// <see cref="HttpClient"/>. The caller owns the client's lifetime, and its
    /// <see cref="HttpClient.Timeout"/>, read now, bounds every request; an
    /// infinite one gets the default 100 seconds. See
    /// <see cref="ConnectAsync(string, string, string?, CancellationToken)"/>.
    /// </summary>
    /// <exception cref="ArgumentException">A Context id or version is a literal dot segment, or the application id conflicts with a header already on the supplied transport.</exception>
    /// <exception cref="EzClassifyClientException">The server refused the binding, such as an unknown Context, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The Context description is a body the contract does not allow; <see cref="JsonException.Path"/> names the member, such as <c>$.schemes</c>.</exception>
    public static async Task<EzClassifyClient> ConnectAsync(
        HttpClient httpClient,
        string contextId,
        string? version = null,
        CancellationToken cancellationToken = default)
    {
        return await ConnectAsync(
            httpClient, contextId, version, RestClientCredentials.None, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Connect over a caller-owned transport with independent credentials.</summary>
    /// <param name="httpClient">Caller-owned HTTP transport. Its <see cref="HttpClient.Timeout"/> is read now and bounds every request; an infinite one gets the default 100 seconds.</param>
    /// <param name="contextId">Published Context id.</param>
    /// <param name="version">Concrete version, or <c>null</c> to let the server choose: the Context token's default version, or the newest published.</param>
    /// <param name="credentials">Caller and Context tokens and the application id.</param>
    /// <param name="cancellationToken">Cancels the Context description read.</param>
    /// <returns>A resolved Context-bound client.</returns>
    /// <exception cref="ArgumentException">A Context id or version is a literal dot segment, or the application id conflicts with a header already on the supplied transport.</exception>
    /// <exception cref="EzClassifyClientException">The server refused the binding, such as an unknown Context, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The Context description is a body the contract does not allow; <see cref="JsonException.Path"/> names the member, such as <c>$.schemes</c>.</exception>
    public static Task<EzClassifyClient> ConnectAsync(
        HttpClient httpClient,
        string contextId,
        string? version,
        RestClientCredentials credentials,
        CancellationToken cancellationToken = default) =>
        ConnectAsync(httpClient, contextId, version, credentials, new ContextCacheOptions(), cancellationToken);

    /// <summary>Connect over a caller-owned transport with credentials and explicit response-cache options.</summary>
    /// <param name="httpClient">Caller-owned HTTP transport. Its <see cref="HttpClient.Timeout"/> is read now and bounds every request; an infinite one gets the default 100 seconds.</param>
    /// <param name="contextId">Published Context id.</param>
    /// <param name="version">Concrete version, or <c>null</c> to let the server choose: the Context token's default version, or the newest published.</param>
    /// <param name="credentials">Caller and Context tokens and the application id.</param>
    /// <param name="cacheOptions">Response-cache choices, fixed for the life of the returned client.</param>
    /// <param name="cancellationToken">Cancels the Context description read.</param>
    /// <returns>A resolved Context-bound client.</returns>
    /// <exception cref="ArgumentException">A Context id or version is a literal dot segment, or the application id conflicts with a header already on the supplied transport.</exception>
    /// <exception cref="EzClassifyClientException">The server refused the binding, such as an unknown Context, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The Context description is a body the contract does not allow; <see cref="JsonException.Path"/> names the member, such as <c>$.schemes</c>.</exception>
    public static async Task<EzClassifyClient> ConnectAsync(
        HttpClient httpClient,
        string contextId,
        string? version,
        RestClientCredentials credentials,
        ContextCacheOptions cacheOptions,
        CancellationToken cancellationToken = default)
    {
        if (httpClient is null) throw new ArgumentNullException(nameof(httpClient));
        var client = new EzClassifyClient(
            httpClient, contextId, VersionSegmentOf(version), ownsClient: false, credentials, cacheOptions);
        await client.DescribeContextAsync(cancellationToken).ConfigureAwait(false);
        return client;
    }

    private static string? VersionSegmentOf(string? version) => version is null or "" ? null : version;

    // Connecting reads the description and nothing else, and holds it as
    // connection state, so it verifies the binding and the first describe
    // after it costs no trip. Without a version segment the bare Context URL
    // lists versions instead, so a token-defaulted binding reads its
    // description at latest, which the server resolves the same way.
    private string DescriptionPath =>
        $"v1/ctx/{Uri.EscapeDataString(_contextId!)}/{Uri.EscapeDataString(_ctxVersionSegment ?? "latest")}";

    // Only a concrete version is a pin. latest and a token-defaulted binding
    // can be answered by a different artifact tomorrow.
    private bool Pinned => _ctxVersionSegment is not null and not "latest";

    /// <summary>
    /// Describe the Context this client is bound to: its composed scheme,
    /// every scheme it holds, its layers, guides, access policy and crosswalks,
    /// each with the version the Context declares and the concrete version that
    /// answered. Record these component versions to say which artifacts a
    /// decision was made against.
    ///
    /// <para>The description is connection state, not a cached operation
    /// result. Connecting reads it and holds it, so this call costs no trip
    /// while it is held; callers that race a read share one request, and
    /// canceling one caller leaves the others untouched. <see cref="ClearCache"/>
    /// does not drop it. It is dropped when a response names a different
    /// resolved composition in <c>X-EzClassify-Resolved-Composition</c>, so the
    /// next call describes the moved composition. A failed or malformed read is
    /// not held.</para>
    /// </summary>
    /// <param name="cancellationToken">Cancels this caller's wait.</param>
    /// <returns>The resolved composition of the bound Context.</returns>
    /// <exception cref="InvalidOperationException">This is the root discovery client, which is bound to no Context.</exception>
    /// <exception cref="EzClassifyClientException">The server rejected the request, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The response is missing a member the contract requires, at any depth; <see cref="JsonException.Path"/> names it, such as <c>$.schemes[0].roles</c>.</exception>
    public Task<ContextDescription> DescribeContextAsync(CancellationToken cancellationToken = default)
    {
        if (_contextId is null)
            throw new InvalidOperationException(
                "DescribeContextAsync requires a Context-bound client; create one with ConnectAsync.");
        var path = DescriptionPath;
        return _connectionState.GetAsync(
            "context.describe",
            ttl: TimeSpan.Zero,
            pinned: true,
            async scope => ContextResultParser.ParseContextDescription(
                await SendCoreAsync(HttpMethod.Get, path, body: null, scope.Token, scope).ConfigureAwait(false)),
            cancellationToken);
    }

    // A scheme resource read, held as connection state beside the description.
    // It is always sent at a concrete version, never at latest. A pinned
    // binding names that version itself, so the read needs no description. A
    // latest or token-defaulted binding takes the version the held description
    // names, reading the description first when none is held. Parsing runs
    // inside the held call, so a malformed answer is not held, and the answer
    // is held only in the generation it belongs to.
    internal Task<T> ResourceAsync<T>(string opPath, Func<string, T> parse, CancellationToken cancellationToken) =>
        _connectionState.GetAsync(
            "resource|" + opPath,
            ttl: TimeSpan.Zero,
            pinned: true,
            async scope =>
            {
                var version = Pinned
                    ? _ctxVersionSegment!
                    : (await DescribeContextAsync(scope.Token).ConfigureAwait(false)).Version;
                var path = $"v1/ctx/{Uri.EscapeDataString(_contextId!)}/{Uri.EscapeDataString(version)}/{opPath}";
                return parse(await SendCoreAsync(HttpMethod.Get, path, body: null, scope.Token, scope).ConfigureAwait(false));
            },
            cancellationToken);

    /// <summary>List every Context id the caller may use.</summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The Context ids, in the order the server lists them.</returns>
    /// <exception cref="EzClassifyClientException">The server rejected the request, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The response is not the shape the contract declares; <see cref="JsonException.Path"/> names the member, such as <c>$.contexts</c>.</exception>
    public async Task<IReadOnlyList<string>> ListContextsAsync(
        CancellationToken cancellationToken = default)
    {
        var json = await SendCoreAsync(HttpMethod.Get, "v1/ctx", body: null, cancellationToken)
            .ConfigureAwait(false);
        return ReadStringList(json, "CtxListResponseBody", "contexts");
    }

    /// <summary>List every published version of one Context that the caller may use, highest first.</summary>
    /// <param name="contextId">Published Context id.</param>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The concrete versions, in the order the server lists them.</returns>
    /// <exception cref="ArgumentException"><paramref name="contextId"/> is empty or a literal dot segment.</exception>
    /// <exception cref="EzClassifyClientException">The server rejected the request, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The response is not the shape the contract declares; <see cref="JsonException.Path"/> names the member, such as <c>$.versions</c>.</exception>
    public async Task<IReadOnlyList<string>> ListContextVersionsAsync(
        string contextId,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(contextId))
            throw new ArgumentException("contextId must not be empty", nameof(contextId));
        RefuseDotSegment(contextId, nameof(contextId));
        var path = $"v1/ctx/{Uri.EscapeDataString(contextId)}";
        var json = await SendCoreAsync(HttpMethod.Get, path, body: null, cancellationToken)
            .ConfigureAwait(false);
        return ReadStringList(json, "CtxVersionsResponseBody", "versions");
    }

    // Discovery answers are a required array of strings under one member.
    private static IReadOnlyList<string> ReadStringList(string json, string component, string member)
    {
        using var document = JsonDocument.Parse(json);
        ResponseCheck.Require(component, document.RootElement);
        var result = new List<string>();
        var index = 0;
        foreach (var item in document.RootElement.GetProperty(member).EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String)
                throw new JsonException($"Response member $.{member}[{index}] must be a string.", $"$.{member}[{index}]", null, null);
            result.Add(item.GetString()!);
            index++;
        }
        return result.AsReadOnly();
    }

    /// <summary>
    /// Return the engine spec version this client was built against.
    ///
    /// <para>This is a compile-time constant taken from <c>vendor/spec/MANIFEST.json</c>
    /// at publish time. It equals the rest-api version this client is intended to
    /// communicate with.</para>
    /// </summary>
    public string EngineSpecVersion => SpecVersion.ClientSpecVersion;

    // Receives the one-time server-version-skew notice raised by PingAsync.
    // Internal so the public surface carries no logging hook: a host observes the
    // notice through System.Diagnostics.Trace listeners, and the tests observe
    // it here. The callback runs on the thread that called PingAsync.
    internal Action<string>? DiagnosticSink { get; set; }

    /// <summary>
    /// Ping the live rest-api and return its wire version, git SHA, and git tag.
    ///
    /// <para>On the first call, if the rest-api major.minor version differs from
    /// <see cref="EngineSpecVersion"/>, a one-time notice is written through
    /// <see cref="System.Diagnostics.Trace"/>, which is compiled into Release
    /// builds and observable with any trace listener.</para>
    /// </summary>
    /// <param name="cancellationToken">Cancels the request.</param>
    /// <returns>The versions the server reports.</returns>
    /// <exception cref="EzClassifyClientException">The server rejected the request, could not be reached, or did not answer within the request timeout.</exception>
    /// <exception cref="JsonException">The response lacks a member the contract requires; <see cref="JsonException.Path"/> names it, such as <c>$.engineVersion</c>.</exception>
    public async Task<PingResult> PingAsync(CancellationToken cancellationToken = default)
    {
        var responseBody = await SendCoreAsync(
            HttpMethod.Get, "v1/health", body: null, cancellationToken).ConfigureAwait(false);

        using var doc = JsonDocument.Parse(responseBody);
        var root = doc.RootElement;
        ResponseCheck.Require("HealthResponse", root);
        var result = new PingResult(
            engineVersion: HealthString(root, "engineVersion"),
            engineSha: HealthString(root, "engineSha"),
            gitTag: HealthString(root, "gitTag"));

        if (Interlocked.CompareExchange(ref _versionWarnEmitted, 1, 0) == 0)
        {
            if (MajorMinor(SpecVersion.ClientSpecVersion) != MajorMinor(result.EngineVersion))
            {
                var notice =
                    $"ezclassify-dotnet v{SpecVersion.ClientSpecVersion} is intended for use with " +
                    $"rest-api v{SpecVersion.ClientSpecVersion}. " +
                    $"Connected to rest-api v{result.EngineVersion}. Mixed minor versions are unsupported.";

                // Debug.WriteLine is [Conditional("DEBUG")], so it is compiled
                // out of the Release build that gets packed and a package
                // consumer would never see this. Trace survives Release.
                var sink = DiagnosticSink;
                if (sink is not null) sink(notice);
                else System.Diagnostics.Trace.WriteLine(notice);
            }
        }

        return result;
    }

    private static string HealthString(JsonElement root, string member)
    {
        var value = root.GetProperty(member);
        if (value.ValueKind != JsonValueKind.String)
            throw new JsonException($"Response member $.{member} must be a string.", $"$.{member}", null, null);
        return value.GetString()!;
    }

    private static string MajorMinor(string version)
    {
        var parts = version.Split('.');
        var major = parts.Length > 0 ? parts[0] : "0";
        var minor = parts.Length > 1 ? parts[1] : "0";
        return $"{major}.{minor}";
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (_ownsClient) _http.Dispose();
    }

    // --- Transport -----------------------------------------------------------

    /// <summary>
    /// POST a payload-only body to a context op and return the response body.
    /// <paramref name="opPath"/> may carry an already-appended query string.
    /// </summary>
    internal Task<string> PostCtxAsync(string opPath, object body, CancellationToken cancellationToken)
        => SendCoreAsync(HttpMethod.Post, BuildCtxOpPath(opPath), body, cancellationToken);

    private sealed class SerializedJsonBody
    {
        public SerializedJsonBody(string json) => Json = json;

        public string Json { get; }
    }

    internal Task<T> CachedPostCtxAsync<T>(
        string operation, string opPath, object body, Func<string, T> parse, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var json = JsonSerializer.Serialize(body);
        return CachedCtxAsync(operation, opPath, json, parse, cancellationToken,
            (token, scope) => SendCoreAsync(HttpMethod.Post, BuildCtxOpPath(opPath), new SerializedJsonBody(json), token, scope));
    }

    internal Task<T> CachedGetCtxAsync<T>(
        string operation, string opPath, Func<string, T> parse, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return CachedCtxAsync(operation, opPath, "null", parse, cancellationToken,
            (token, scope) => SendCoreAsync(HttpMethod.Get, BuildCtxOpPath(opPath), body: null, token, scope));
    }

    /// <summary>POST a context op and parse the response; the result is never cached.</summary>
    internal async Task<T> PostCtxAsync<T>(
        string opPath, object body, Func<string, T> parse, CancellationToken cancellationToken)
    {
        var json = await PostCtxAsync(opPath, body, cancellationToken).ConfigureAwait(false);
        return parse(json);
    }

    private Task<T> CachedCtxAsync<T>(
        string operation, string opPath, string keyBody, Func<string, T> parse, CancellationToken caller,
        Func<CancellationToken, RequestScope?, Task<string>> send)
    {
        if (!_cacheEnabled)
            return ParseAsync(send(caller, null), parse);
        var ttl = operation switch
        {
            "scheme.scan" => TimeSpan.FromMinutes(2),
            "scheme.describeConcept" or "access.describeAllAccessRules" or "context.describeCrosswalks" => TimeSpan.FromHours(1),
            _ => TimeSpan.FromMinutes(5),
        };
        var key = operation + "|ctx:" + _contextId + "@" + (_ctxVersionSegment ?? "") + "|" + opPath + "|"
            + ContextResponseCache.Canonicalize(keyBody);
        return _responseCache.GetAsync(key, ttl, Pinned,
            async scope => parse(await send(scope.Token, scope).ConfigureAwait(false)), caller);
    }

    private static async Task<T> ParseAsync<T>(Task<string> response, Func<string, T> parse) =>
        parse(await response.ConfigureAwait(false));

    // URI resolution removes literal dot segments even after EscapeDataString.
    private static void RefuseDotSegment(string? value, string parameter)
    {
        if (value is "." or "..")
            throw new ArgumentException("A Context path segment cannot be a literal dot segment", parameter);
    }

    private string BuildCtxOpPath(string opPath) => _ctxVersionSegment is null
        ? $"v1/ctx/{Uri.EscapeDataString(_contextId!)}/{opPath}"
        : $"v1/ctx/{Uri.EscapeDataString(_contextId!)}/{Uri.EscapeDataString(_ctxVersionSegment)}/{opPath}";

    // Single transport shared by discovery, health, and context-bound
    // operations: JSON body, response disposal, cancellation, the request
    // deadline, and error mapping. One budget covers sending, the response
    // headers and the whole body, so no stage gets a fresh timeout. A cached or
    // held read passes its scope, which records the generation the request is
    // sent in and whether its answer reported a composition move.
    private async Task<string> SendCoreAsync(
        HttpMethod method,
        string relativePath,
        object? body,
        CancellationToken cancellationToken,
        RequestScope? scope = null)
    {
        using var budget = new RequestBudget(relativePath, _requestTimeout, cancellationToken);
        using var request = new HttpRequestMessage(method, relativePath);
        _credentials.Apply(
            request,
            relativePath.Equals("v1/ctx", StringComparison.Ordinal)
                || relativePath.StartsWith("v1/ctx/", StringComparison.Ordinal));
        if (body is not null)
        {
            request.Content = new StringContent(
                body is SerializedJsonBody serialized ? serialized.Json : JsonSerializer.Serialize(body),
                Encoding.UTF8,
                "application/json");
        }

        if (scope is not null)
        {
            lock (_generation.Gate) scope.Generation = _generation.Current;
        }

        HttpResponseMessage response;
        try
        {
            response = await budget.RunAsync(token => _http.SendAsync(request, token)).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            throw new EzClassifyClientException($"Connection error: {ex.Message}", ex);
        }

        try
        {
            // HttpClient's default completion mode has already buffered the body
            // inside SendAsync, under this budget. The read still runs under it
            // so content that was not buffered, such as from an HttpClient
            // subclass, cannot outlast the deadline either.
            var responseBody = await budget.RunAsync(token => response.Content.ReadAsStringAsync(token))
                .ConfigureAwait(false);
            CaptureResolution(response, scope);
            if (!response.IsSuccessStatusCode)
            {
                // A held answer must not outlive the server refusing this caller.
                // A deployment running authentication refuses an unauthenticated
                // request with a 404 carrying exactly {"error":"not_found"}, so that
                // body counts as a refusal too. Credentials can come from a caller's
                // own HttpClient or handler, which this client cannot see, so the
                // check does not depend on RestClientCredentials. A not-found that
                // names the missing thing carries more fields and keeps the cache.
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized
                    || (response.StatusCode == System.Net.HttpStatusCode.NotFound && IsDenialShapedBody(responseBody)))
                {
                    _responseCache.Clear();
                }
                throw EzClassifyClientException.FromResponse(
                    (int)response.StatusCode, responseBody, response.Headers.RetryAfter);
            }
            return responseBody;
        }
        finally
        {
            // A caller-supplied content implementation can block in Dispose.
            // Always start cleanup, including after a body timeout, but wait
            // only within the same request budget. Observe a later failure
            // even when the budget was already spent before this stage began.
            var disposal = Task.Run(() => { response.Dispose(); return true; });
            _ = disposal.ContinueWith(
                static failed => { _ = failed.Exception; },
                CancellationToken.None,
                TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously,
                TaskScheduler.Default);
            await budget.RunAsync(_ => disposal).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Whether <paramref name="body"/> is exactly the runtime's constant denial
    /// body: one member, <c>error</c>, whose value is <c>not_found</c>.
    /// </summary>
    private static bool IsDenialShapedBody(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return false;
            var members = 0;
            var denial = false;
            foreach (var member in root.EnumerateObject())
            {
                members++;
                denial = member.NameEquals("error")
                    && member.Value.ValueKind == JsonValueKind.String
                    && member.Value.ValueEquals("not_found");
            }
            return members == 1 && denial;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    // Reads both resolution headers from every response, success or error.
    // The composition is the only invalidation signal: an answer naming any
    // composition other than the recorded one, an earlier one included, moves
    // the binding. The move records the new composition, starts a new
    // generation and drops every response entry and all connection state at
    // once, before this response is delivered. The answer that reported the
    // move belongs to the new generation, so a success is filed there. A
    // response without the header, such as a refusal sent before the Context
    // resolved, says nothing about the composition and changes nothing. The
    // resolved version is reported, never compared.
    private void CaptureResolution(HttpResponseMessage response, RequestScope? scope)
    {
        var version = FirstHeader(response, "X-EzClassify-Resolved-Version");
        if (version is not null) Volatile.Write(ref _resolvedVersion, version);
        if (_contextId is null) return;
        var composition = FirstHeader(response, "X-EzClassify-Resolved-Composition");
        if (composition is null) return;
        lock (_generation.Gate)
        {
            var previous = _composition;
            _composition = composition;
            if (previous is null || string.Equals(previous, composition, StringComparison.Ordinal)) return;
            _generation.Current++;
            _responseCache.Clear();
            _connectionState.Clear();
            if (scope is null) return;
            scope.Generation = _generation.Current;
            scope.ReportedMove = true;
        }
    }

    private static string? FirstHeader(HttpResponseMessage response, string name)
    {
        if (!response.Headers.TryGetValues(name, out var values)) return null;
        foreach (var value in values)
            if (!string.IsNullOrEmpty(value)) return value;
        return null;
    }

}

/// <summary>
/// The refusals a caller is expected to branch on, read from the HTTP status
/// and the stable <see cref="EzClassifyClientException.Code"/> of an error
/// answer. Anything else is <see cref="Other"/>; the status and code are still
/// on the exception.
/// </summary>
public enum EzClassifyClientErrorKind
{
    /// <summary>A refusal with no kind of its own, a transport failure, or the client's own timeout.</summary>
    Other = 0,

    /// <summary>
    /// 400 with code <c>INVALID_INPUT</c>: the engine refused the input, the
    /// request carried something the operation does not declare, or the body
    /// names a key twice. <see cref="EzClassifyClientException.Detail"/> names
    /// what, when the server can.
    /// </summary>
    InvalidInput,

    /// <summary>413 with code <c>BODY_LIMIT</c>: the request body is larger than the deployment accepts. Send less.</summary>
    BodyLimit,

    /// <summary>
    /// 413 with code <c>WORK_LIMIT</c>: the call reached the deployment's work
    /// ceiling, so it was refused rather than answered with a partial result.
    /// <see cref="EzClassifyClientException.WorkLimit"/> names the limit when
    /// the server does. The same request gets the same answer; send less.
    /// </summary>
    WorkLimit,

    /// <summary>
    /// 503: the server is handling as many requests as the deployment allows,
    /// or a source the Context resolves from is briefly unavailable. The same
    /// request may succeed later; <see cref="EzClassifyClientException.RetryAfter"/>
    /// says when, if the server named a wait.
    /// </summary>
    Unavailable,

    /// <summary>
    /// 504: the request ran past the deployment's own time limit for one
    /// request. This is the server's limit, not the client's timeout, which
    /// raises <see cref="Other"/> with a <see cref="TimeoutException"/> inside.
    /// </summary>
    Deadline,

    /// <summary>
    /// 404 with code <c>guide_not_found</c>: the Context holds no guide with the
    /// <c>guideId</c> the request named, a blank one included. It is not an
    /// unknown Context or scheme, and it leaves every cached answer in place.
    /// </summary>
    GuideNotFound,
}

/// <summary>Thrown when the EzClassify REST API returns an error or cannot be reached.</summary>
public sealed class EzClassifyClientException : Exception
{
    /// <summary>
    /// The HTTP status code returned by the REST API, or <c>null</c> when no HTTP
    /// status applies (e.g. a connection failure before any response was received).
    /// </summary>
    public int? StatusCode { get; }

    /// <summary>Stable engine error code from the response body, when supplied.</summary>
    public string? Code { get; }

    /// <summary>Stable operation-specific error detail from the response body, when supplied.</summary>
    public string? Detail { get; }

    /// <summary>Which refusal this is, for a caller that branches on it. <see cref="EzClassifyClientErrorKind.Other"/> for anything without a kind of its own.</summary>
    public EzClassifyClientErrorKind Kind { get; }

    /// <summary>
    /// The work limit a <see cref="EzClassifyClientErrorKind.WorkLimit"/> refusal
    /// reached, read from <see cref="Detail"/>, which names it as
    /// <c>workLimit: &lt;limit&gt;</c>. Null on every other refusal, and when the
    /// server did not name the limit. A limit this SDK does not declare is kept
    /// as its token; see <see cref="RecognitionLimit.IsKnown"/>.
    /// </summary>
    public RecognitionLimit? WorkLimit { get; }

    /// <summary>
    /// How long the server asks the caller to wait before sending another
    /// request, or <c>null</c> when it named no wait. It is read on two
    /// statuses only. A 429, which every operation can answer when the rate
    /// limit is spent, takes the <c>Retry-After</c> header and, when the header
    /// is absent or unusable, the body's <c>retryAfter</c>. A 503 takes the
    /// header alone. Every other status leaves it <c>null</c>. The header's
    /// HTTP-date form reads as the time left until that date. The client never
    /// waits or retries by itself; honoring this value, and for how long, is
    /// the caller's decision.
    /// </summary>
    public TimeSpan? RetryAfter { get; }

    /// <summary>
    /// Exact response body returned by the REST API, when available. The message
    /// carries the status code plus the server's error code and detail when it
    /// sends them, and a short body excerpt otherwise, so read this property when
    /// the full body is wanted; it can echo request content and belongs in a log
    /// only by deliberate choice.
    /// </summary>
    public string? ResponseBody { get; }

    /// <summary>Create an exception with <paramref name="message"/>.</summary>
    public EzClassifyClientException(string message) : base(message) { }

    /// <summary>Create an exception with <paramref name="message"/> and the HTTP <paramref name="statusCode"/> that caused it.</summary>
    public EzClassifyClientException(string message, int? statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    /// <summary>Create an exception wrapping an inner <see cref="Exception"/>.</summary>
    public EzClassifyClientException(string message, Exception inner) : base(message, inner) { }

    /// <summary>Create an exception with the HTTP <paramref name="statusCode"/> that caused it, wrapping an inner <see cref="Exception"/>.</summary>
    public EzClassifyClientException(string message, int? statusCode, Exception inner) : base(message, inner)
    {
        StatusCode = statusCode;
    }

    internal EzClassifyClientException(
        string message, int statusCode, string responseBody, string? code, string? detail, TimeSpan? retryAfter)
        : base(message)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
        Code = code;
        Detail = detail;
        RetryAfter = retryAfter;
        Kind = KindOf(statusCode, code);
        if (Kind == EzClassifyClientErrorKind.WorkLimit) WorkLimit = WorkLimitOf(detail);
    }

    private static EzClassifyClientErrorKind KindOf(int statusCode, string? code) => (statusCode, code) switch
    {
        (400, "INVALID_INPUT") => EzClassifyClientErrorKind.InvalidInput,
        (413, "BODY_LIMIT") => EzClassifyClientErrorKind.BodyLimit,
        (413, "WORK_LIMIT") => EzClassifyClientErrorKind.WorkLimit,
        (503, _) => EzClassifyClientErrorKind.Unavailable,
        (504, _) => EzClassifyClientErrorKind.Deadline,
        (404, "guide_not_found") => EzClassifyClientErrorKind.GuideNotFound,
        _ => EzClassifyClientErrorKind.Other,
    };

    private const string WorkLimitPrefix = "workLimit: ";

    // The contract writes the limit as "workLimit: <limit>" and leaves detail
    // out when the limit is not known; anything else names no limit.
    private static RecognitionLimit? WorkLimitOf(string? detail)
    {
        if (detail is null || !detail.StartsWith(WorkLimitPrefix, StringComparison.Ordinal)) return null;
        var token = detail.Substring(WorkLimitPrefix.Length).Trim();
        return token.Length == 0 ? null : new RecognitionLimit(token);
    }

    internal static EzClassifyClientException FromResponse(
        int statusCode, string responseBody, System.Net.Http.Headers.RetryConditionHeaderValue? retryHeader = null)
    {
        string? code = null;
        string? detail = null;
        TimeSpan? bodyRetryAfter = null;
        try
        {
            using var doc = JsonDocument.Parse(responseBody);
            var root = doc.RootElement;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.String) code = c.GetString();
                if (root.TryGetProperty("detail", out var d) && d.ValueKind == JsonValueKind.String) detail = d.GetString();
                if (root.TryGetProperty("retryAfter", out var r) && r.ValueKind == JsonValueKind.Number
                    && r.TryGetDouble(out var seconds))
                    bodyRetryAfter = FromSeconds(seconds);
            }
        }
        catch (JsonException) { }
        var retryAfter = statusCode switch
        {
            429 => FromHeader(retryHeader) ?? bodyRetryAfter,
            503 => FromHeader(retryHeader),
            _ => null,
        };
        // Prefer the server's own error vocabulary for the message and fall back
        // to a short body excerpt when the server sends neither field. The full
        // body always stays on ResponseBody so a caller logging Message keeps at
        // most an excerpt of whatever the server echoed back.
        var summary = (code, detail) switch
        {
            _ when statusCode >= 300 && statusCode < 400 =>
                "the runtime answered with a redirect, which the client does not follow; use its final address as the base URL",
            (not null, not null) => $"{code}: {detail}",
            (not null, null) => code,
            (null, not null) => detail,
            _ => Truncate(responseBody),
        };
        return new EzClassifyClientException(
            $"REST API error {statusCode}: {summary}", statusCode, responseBody, code, detail, retryAfter);
    }

    // The header is a delta in seconds or an HTTP-date; a date already past
    // reads as no wait left. A negative delta, like a body value that is
    // negative or too large for a TimeSpan, names no usable wait.
    private static TimeSpan? FromHeader(System.Net.Http.Headers.RetryConditionHeaderValue? header)
    {
        if (header is null) return null;
        if (header.Delta is { } delta) return delta < TimeSpan.Zero ? null : delta;
        if (header.Date is { } date)
        {
            var left = date - DateTimeOffset.UtcNow;
            return left > TimeSpan.Zero ? left : TimeSpan.Zero;
        }
        return null;
    }

    private static TimeSpan? FromSeconds(double seconds) =>
        double.IsNaN(seconds) || seconds < 0 || seconds >= TimeSpan.MaxValue.TotalSeconds
            ? null
            : TimeSpan.FromSeconds(seconds);

    private const int BodyExcerptLength = 200;

    private static string Truncate(string body)
    {
        var text = body.Trim();
        if (text.Length == 0) return "(no response body)";
        return text.Length <= BodyExcerptLength
            ? text
            : text.Substring(0, BodyExcerptLength) + "... (truncated, see ResponseBody)";
    }
}
