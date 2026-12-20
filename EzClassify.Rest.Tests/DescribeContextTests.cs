using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EzClassify.Tests;

/// <summary>
/// The Context description an integrator reads to record which component
/// versions a decision was made against. It is connection state: read when the
/// client connects and held, shared by racing callers, untouched by ClearCache,
/// and dropped only when the composition moves.
/// </summary>
public class DescribeContextTests
{
    private const string Description = """
        {"id":"c","version":"1.0.0","description":"Demo","scheme":{"id":"s","version":"latest","resolvedVersion":"1.0.0","layers":[{"id":"l","version":"2.0.0","resolvedVersion":"2.0.0"}]},
         "schemes":[{"selector":"main","id":"s","version":"1.0.0","roles":["primary","crosswalk-source"]},{"selector":"t","id":"t","version":"3.1.0","roles":["crosswalk-target"]}],
         "guides":[{"id":"g","version":"latest","resolvedVersion":"1.4.0"}],
         "access":{"id":"a","version":"1.0.0","resolvedVersion":"1.0.0"},
         "crosswalks":[{"id":"x","version":"latest","resolvedVersion":"1.1.0","layers":[{"id":"xl","version":"1.0.0","resolvedVersion":"1.0.0"}]}]}
        """;

    private sealed class DescribeHandler : HttpMessageHandler
    {
        private readonly Func<int, HttpResponseMessage> _reply;
        private TaskCompletionSource<bool>? _hold;
        private int _holdAfter;
        internal int Requests;
        internal readonly List<(string Path, string? ContextToken)> Seen = new();

        internal DescribeHandler(Func<int, HttpResponseMessage> reply) => _reply = reply;

        // Holds every request after the ones already sent.
        internal TaskCompletionSource<bool> Hold()
        {
            _holdAfter = Volatile.Read(ref Requests);
            return _hold = new(TaskCreationOptions.RunContinuationsAsynchronously);
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var count = Interlocked.Increment(ref Requests);
            lock (Seen)
                Seen.Add((request.RequestUri!.AbsolutePath,
                    request.Headers.TryGetValues("x-ezclassify-context-token", out var tokens) ? tokens.Single() : null));
            if (count > _holdAfter && _hold is { } hold) await hold.Task.WaitAsync(cancellationToken);
            return _reply(count);
        }
    }

    private const string FirstComposition = "c1";
    private const string MovedComposition = "c2";

    private static HttpResponseMessage Reply(string body, string version = "1.0.0", string composition = FirstComposition)
    {
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        response.Headers.TryAddWithoutValidation("X-EzClassify-Resolved-Version", version);
        response.Headers.TryAddWithoutValidation("X-EzClassify-Resolved-Composition", composition);
        return response;
    }

    // The connect read names the first composition and every later answer the
    // moved one, so the first answer after connecting drops what connecting held.
    private static HttpResponseMessage MovesAfterConnect(int count, string body) =>
        Reply(body, composition: count == 1 ? FirstComposition : MovedComposition);

    // Any answer naming the moved composition drops the held description; this
    // one is the wrong shape for process, which does not matter here.
    private static Task MoveTheCompositionAsync(EzClassifyClient client) =>
        Assert.ThrowsAsync<JsonException>(() => client.Scheme!.ProcessAsync("H"));

    private static async Task<(EzClassifyClient Client, HttpClient Http)> ConnectAsync(DescribeHandler handler, string? version = "1.0.0")
    {
        var http = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080") };
        return (await EzClassifyClient.ConnectAsync(http, "c", version), http);
    }

    [Fact]
    public async Task ReadsTheCompositionWithDeclaredAndResolvedVersions()
    {
        var handler = new DescribeHandler(_ => Reply(Description));
        var (client, http) = await ConnectAsync(handler);
        using var _ = http;
        using var __ = client;

        var description = await client.DescribeContextAsync();

        Assert.Equal("c", description.Id);
        Assert.Equal("1.0.0", description.Version);
        Assert.Equal("Demo", description.Description);
        Assert.Equal("latest", description.Scheme.Version);
        Assert.Equal("1.0.0", description.Scheme.ResolvedVersion);
        Assert.Equal("l", Assert.Single(description.Scheme.Layers!).Id);
        var guide = Assert.Single(description.Guides!);
        Assert.Equal(("latest", "1.4.0"), (guide.Version, guide.ResolvedVersion));
        Assert.Equal("a", description.Access!.Id);
        var crosswalk = Assert.Single(description.Crosswalks!);
        Assert.Equal("1.1.0", crosswalk.ResolvedVersion);
        Assert.Equal("xl", Assert.Single(crosswalk.Layers!).Id);
        Assert.Equal(new[] { "main", "t" }, description.Schemes.Select(s => s.Selector));
        Assert.Equal(new[] { ContextSchemeRole.Primary, ContextSchemeRole.CrosswalkSource }, description.Schemes[0].Roles);
    }

    [Fact]
    public async Task OmittedCollectionsReadAsEmptyAndNoAccessPolicyReadsAsNull()
    {
        var handler = new DescribeHandler(_ => Reply("""{"id":"c","version":"1.0.0","scheme":{"id":"s","version":"1.0.0","resolvedVersion":"1.0.0"},"schemes":[{"selector":"s","id":"s","version":"1.0.0","roles":["primary"]}]}"""));
        var (client, http) = await ConnectAsync(handler);
        using var _ = http;
        using var __ = client;

        var description = await client.DescribeContextAsync();

        Assert.Null(description.Guides);
        Assert.Null(description.Crosswalks);
        Assert.Null(description.Scheme.Layers);
        Assert.Null(description.Access);
        Assert.Null(description.Description);
    }

    [Fact]
    public async Task ARoleANewerServerAddsKeepsItsToken()
    {
        var handler = new DescribeHandler(_ => Reply("""{"id":"c","version":"1.0.0","scheme":{"id":"s","version":"1.0.0","resolvedVersion":"1.0.0"},"schemes":[{"selector":"s","id":"s","version":"1.0.0","roles":["primary","mirror"]}]}"""));
        var (client, http) = await ConnectAsync(handler);
        using var _ = http;
        using var __ = client;

        var roles = (await client.DescribeContextAsync()).Schemes[0].Roles;

        Assert.False(roles[1].IsKnown);
        Assert.Equal("mirror", roles[1].ToWire());
    }

    [Theory]
    [InlineData("""{"version":"1.0.0","scheme":{"id":"s","version":"1.0.0","resolvedVersion":"1.0.0"},"schemes":[]}""")]
    [InlineData("""{"id":"c","version":"1.0.0","schemes":[]}""")]
    [InlineData("""{"id":"c","version":"1.0.0","scheme":{"id":"s","version":"1.0.0","resolvedVersion":"1.0.0"}}""")]
    [InlineData("""{"id":"c","version":"1.0.0","scheme":{"id":"s","version":"1.0.0"},"schemes":[]}""")]
    [InlineData("""{"id":"c","version":"1.0.0","scheme":{"id":"s","version":"1.0.0","resolvedVersion":"1.0.0"},"schemes":[{"selector":"s","id":"s","version":"1.0.0","roles":[]}]}""")]
    [InlineData("""{"id":"c","version":"1.0.0","scheme":{"id":"s","version":"1.0.0","resolvedVersion":"1.0.0"},"schemes":[{"id":"s","version":"1.0.0","roles":["primary"]}]}""")]
    public void AnIncompleteDescriptionIsRefusedNotPatchedUp(string json) =>
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadContextDescription, json));

    [Fact]
    public async Task IsReadOnceAndHeldAcrossCallsAndClearCache()
    {
        var handler = new DescribeHandler(_ => Reply(Description));
        var (client, http) = await ConnectAsync(handler);
        using var _ = http;
        using var __ = client;

        var first = await client.DescribeContextAsync();
        client.ClearCache();
        var second = await client.DescribeContextAsync();

        Assert.Same(first, second);
        // Connecting read it; nothing after that reached the server.
        Assert.Equal(1, handler.Requests);
    }

    [Fact]
    public async Task RacingCallersShareOneRequestAndOneCancelsAlone()
    {
        var handler = new DescribeHandler(count => MovesAfterConnect(count, Description));
        var (client, http) = await ConnectAsync(handler);
        using var _ = http;
        using var __ = client;
        await MoveTheCompositionAsync(client);
        var hold = handler.Hold();
        using var cancel = new CancellationTokenSource();

        var leaving = client.DescribeContextAsync(cancel.Token);
        var staying = client.DescribeContextAsync();
        cancel.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => leaving);
        hold.SetResult(true);

        Assert.Equal("c", (await staying).Id);
        // Connect, the answer that moved the composition, and one shared read.
        Assert.Equal(3, handler.Requests);
    }

    [Fact]
    public async Task AFailedOrMalformedReadIsNotHeld()
    {
        var handler = new DescribeHandler(count => count == 3 ? MovesAfterConnect(count, "{}") : MovesAfterConnect(count, Description));
        var (client, http) = await ConnectAsync(handler);
        using var _ = http;
        using var __ = client;
        await MoveTheCompositionAsync(client);

        await Assert.ThrowsAsync<JsonException>(() => client.DescribeContextAsync());
        Assert.Equal("c", (await client.DescribeContextAsync()).Id);
        Assert.Equal(4, handler.Requests);
    }

    [Theory]
    [InlineData("1.0.0")]
    [InlineData("latest")]
    public async Task TheDescriptionIsDroppedWhenTheCompositionMoves(string version)
    {
        string resolved = "1.0.0";
        var handler = new DescribeHandler(count => Reply(
            Description.Replace("\"version\":\"1.0.0\",\"description\"", $"\"version\":\"{resolved}\",\"description\""),
            resolved,
            count == 1 ? FirstComposition : MovedComposition));
        var (client, http) = await ConnectAsync(handler, version);
        using var _ = http;
        using var __ = client;

        resolved = "1.0.1";
        await MoveTheCompositionAsync(client);
        var after = await client.DescribeContextAsync();

        Assert.Equal("1.0.1", after.Version);
        Assert.Equal(3, handler.Requests);
    }

    [Fact]
    public async Task AnAnswerWithoutACompositionChangesNothing()
    {
        var handler = new DescribeHandler(count => count == 1
            ? Reply(Description)
            : new HttpResponseMessage(HttpStatusCode.NotFound) { Content = new StringContent("""{"code":"NOT_FOUND","message":"Not found."}""") });
        var (client, http) = await ConnectAsync(handler);
        using var _ = http;
        using var __ = client;

        await Assert.ThrowsAsync<EzClassifyClientException>(() => client.Scheme!.ProcessAsync("H"));
        await client.DescribeContextAsync();

        Assert.Equal(2, handler.Requests);
    }

    // An omitted version lets the server choose: the Context token's default
    // version, or the newest published. The bare Context URL lists versions, so
    // the description is read at latest; operations carry no version segment,
    // and a scheme resource is read at the concrete version the description names.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task AnOmittedVersionUnderAContextTokenDescribesTheVersionTheServerChose(string? version)
    {
        var handler = new DescribeHandler(count => count == 3 ? Reply("[]") : Reply(Description));
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080") };
        using var client = await EzClassifyClient.ConnectAsync(
            http, "c", version, new RestClientCredentials(accessToken: null, contextToken: "ctx-token"));

        var description = await client.DescribeContextAsync();
        await Assert.ThrowsAsync<JsonException>(() => client.Scheme!.ProcessAsync("H"));
        Assert.Empty(await client.Scheme!.ScopesAsync());

        Assert.Equal(("c", "1.0.0"), (description.Id, client.ResolvedVersion));
        Assert.Equal(
            new[]
            {
                ("/v1/ctx/c/latest", (string?)"ctx-token"),
                ("/v1/ctx/c/scheme/process", "ctx-token"),
                ("/v1/ctx/c/1.0.0/scheme/scopes", "ctx-token"),
            },
            handler.Seen);
    }

    [Fact]
    public async Task TheRootDiscoveryClientHasNoContextToDescribe()
    {
        using var http = new HttpClient(new DescribeHandler(_ => Reply("{}"))) { BaseAddress = new Uri("http://localhost:8080") };
        using var root = new EzClassifyClient(http);

        await Assert.ThrowsAsync<InvalidOperationException>(() => root.DescribeContextAsync());
    }
}
