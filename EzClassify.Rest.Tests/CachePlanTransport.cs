using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace EzClassify.Tests;

/// <summary>
/// The clock a plan's client reads for entry lifetimes. It starts at a fixed
/// instant and moves only when a plan advances it, so a thirty-day lifetime is
/// measured without waiting and a real-time pause can never age an entry.
/// </summary>
internal sealed class CachePlanClock
{
    private long _elapsedMilliseconds;

    public DateTimeOffset Now() =>
        new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).AddMilliseconds(Interlocked.Read(ref _elapsedMilliseconds));

    public void Advance(long milliseconds) => Interlocked.Add(ref _elapsedMilliseconds, milliseconds);
}

/// <summary>
/// The counting replay transport the cache plans run against. It answers each
/// request with the recorded response of the corpus case the request matches and
/// counts requests per case.
///
/// <para>Matching takes the method, the path, the query as a set and the
/// canonical body as recorded, with the allowances CACHE-SEMANTICS.md gives for
/// the Context version path segment. An operation or description request may
/// carry the binding's version or the resolved one. A scheme resource read
/// matches only at the resolved version, which is the recorded one until a
/// scripted move names another. Under a token-defaulted binding an operation
/// request carries no version segment and the description is read at
/// <c>latest</c>. Anything else is a miss, answered 404 and kept in
/// <see cref="Misses"/> so a plan fails with the request that went out.</para>
///
/// <para>It also holds a matching request in flight until a plan releases it,
/// replays scripted responses derived from recorded bytes, and reports whether a
/// held request was canceled at the transport.</para>
/// </summary>
internal sealed class CachePlanTransport : HttpMessageHandler
{
    private const string VersionHeader = "x-ezclassify-resolved-version";
    private const string CompositionHeader = "x-ezclassify-resolved-composition";
    private static readonly Regex VersionSegment = new(@"^(/v1/ctx/[^/?]+/)([^/?]+)(?=/|\?|$)", RegexOptions.Compiled);
    private static readonly Regex ContextTarget = new(@"^/v1/ctx/([^/?]+)(?:/([^?]*))?(\?.*)?$", RegexOptions.Compiled);
    // The first path segment of every operation route under a Context binding.
    private static readonly IReadOnlySet<string> OperationRoots =
        new HashSet<string>(StringComparer.Ordinal) { "scheme", "access", "guide", "crosswalk", "document" };

    private sealed class Held
    {
        public readonly TaskCompletionSource<HttpResponseMessage> Answer = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public bool Aborted;
    }

    private readonly WireCorpus _corpus;
    private readonly string _binding;
    private readonly string? _bindingVersion;
    private readonly IReadOnlySet<string> _resourceRoutes;
    private readonly Dictionary<string, WireCase> _byKey = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> _counts = new(StringComparer.Ordinal);
    private readonly HashSet<string> _gated = new(StringComparer.Ordinal);
    private readonly Dictionary<string, List<Held>> _held = new(StringComparer.Ordinal);
    private readonly Dictionary<string, Queue<Func<WireCase, (int Status, string Body, IReadOnlyDictionary<string, string> Headers)>>> _scripted = new(StringComparer.Ordinal);
    private readonly object _gate = new();
    private string _resolvedVersion = "";
    private string? _movedVersion;
    private string? _movedComposition;

    /// <param name="corpus">The wire corpus every case id refers to.</param>
    /// <param name="binding">The plan's binding: <c>pinned</c>, <c>unpinned</c> or <c>token-defaulted</c>.</param>
    /// <param name="bindingVersion">The version segment the client puts in its paths; null for a token-defaulted binding.</param>
    /// <param name="resourceRoutes">The routes of the scheme resource reads, which match only at the resolved version.</param>
    public CachePlanTransport(WireCorpus corpus, string binding, string? bindingVersion, IReadOnlySet<string> resourceRoutes)
    {
        _corpus = corpus;
        _binding = binding;
        _bindingVersion = bindingVersion;
        _resourceRoutes = resourceRoutes;
        foreach (var recordedCase in corpus.Cases)
        {
            var key = KeyOf(recordedCase);
            if (!_byKey.ContainsKey(key)) _byKey[key] = recordedCase;
            if (recordedCase.ResponseHeaders.TryGetValue(VersionHeader, out var resolved) && _resolvedVersion.Length == 0)
                _resolvedVersion = resolved;
        }
    }

    /// <summary>Requests that matched no recorded case.</summary>
    public List<string> Misses { get; } = new();

    /// <summary>Every request received since the last <see cref="ResetCounts"/>, matched or not.</summary>
    public int Total
    {
        get { lock (_gate) return _counts.Values.Sum() + Misses.Count; }
    }

    /// <summary>Start counting again. A plan counts from the connect only when its client block sets <c>countConnect</c>.</summary>
    public void ResetCounts()
    {
        lock (_gate)
        {
            _counts.Clear();
            Misses.Clear();
        }
    }

    /// <summary>Requests received for the exchange <paramref name="caseId"/> records.</summary>
    public int Count(string caseId)
    {
        var key = KeyOf(_corpus.ById[caseId]);
        lock (_gate) return _counts.TryGetValue(key, out var count) ? count : 0;
    }

    /// <summary>Hold every later request matching the case in flight until <see cref="Release"/>.</summary>
    public void Gate(string caseId)
    {
        lock (_gate) _gated.Add(KeyOf(_corpus.ById[caseId]));
    }

    /// <summary>Requests for the case currently held in flight.</summary>
    public int HeldCount(string caseId)
    {
        var key = KeyOf(_corpus.ById[caseId]);
        lock (_gate) return _held.TryGetValue(key, out var held) ? held.Count(h => !h.Aborted && !h.Answer.Task.IsCompleted) : 0;
    }

    /// <summary>Whether any request held for the case has been canceled at the transport.</summary>
    public bool Aborted(string caseId)
    {
        var key = KeyOf(_corpus.ById[caseId]);
        lock (_gate) return _held.TryGetValue(key, out var held) && held.Any(h => h.Aborted);
    }

    /// <summary>
    /// Answer the held requests for the case with its recorded response and stop
    /// holding. A request already canceled is not answered.
    /// </summary>
    public void Release(string caseId)
    {
        var recorded = _corpus.ById[caseId];
        var key = KeyOf(recorded);
        List<Held> release;
        lock (_gate)
        {
            _gated.Remove(key);
            release = _held.TryGetValue(key, out var held) ? held.Where(h => !h.Aborted).ToList() : new List<Held>();
        }
        foreach (var held in release) held.Answer.TrySetResult(Replay(recorded));
    }

    /// <summary>Answer the next request matching the case with its recorded response minus the JSON pointers named.</summary>
    public void ScriptMalformedSuccess(string caseId, IReadOnlyList<string> removeMembers) =>
        Script(caseId, recorded =>
        {
            var body = JsonNode.Parse(recorded.ResponseText) ?? throw new InvalidOperationException($"{caseId} records no body");
            foreach (var pointer in removeMembers) Remove(body, pointer);
            return (recorded.Status, body.ToJsonString(), recorded.ResponseHeaders);
        });

    /// <summary>Answer the next request matching the case with the denial-shaped 404 the corpus records.</summary>
    public void ScriptDenial(string caseId, string denialCaseId)
    {
        var denial = _corpus.ById[denialCaseId];
        Script(caseId, _ => (denial.Status, denial.ResponseText, denial.ResponseHeaders));
    }

    /// <summary>
    /// Make every later response that carries the resolved-version header name
    /// <paramref name="composition"/> in the resolved-composition header. With
    /// a <paramref name="version"/>, also carry it wherever the recorded bytes
    /// name the resolved Context version: the header, the resolution's resolved
    /// version and the version of a Context description; scheme resource reads
    /// then match only at it.
    /// </summary>
    public void MoveComposition(string composition, string? version)
    {
        lock (_gate)
        {
            _movedComposition = composition;
            if (version is null) return;
            _movedVersion = version;
            _resolvedVersion = version;
        }
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var target = request.RequestUri!.PathAndQuery;
        var bodyText = request.Content is null ? null : await request.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        string? normalized;
        lock (_gate) normalized = Normalize(target);
        var key = normalized is null
            ? null
            : WireCorpus.MatchKey(request.Method.Method, normalized, bodyText is null ? null : JsonNode.Parse(bodyText), request.Content is not null);

        WireCase? recorded;
        Held? held = null;
        Func<WireCase, (int Status, string Body, IReadOnlyDictionary<string, string> Headers)>? script = null;
        lock (_gate)
        {
            if (key is null || !_byKey.TryGetValue(key, out recorded))
            {
                Misses.Add($"{request.Method} {target} {bodyText ?? "(no body)"}");
                return WireReplayHandler.Respond(404, """{"error":"no_recording"}""", new Dictionary<string, string>());
            }
            _counts[key] = _counts.GetValueOrDefault(key) + 1;
            if (_scripted.TryGetValue(key, out var queue) && queue.Count > 0) script = queue.Dequeue();
            if (_gated.Contains(key))
            {
                held = new Held();
                if (!_held.TryGetValue(key, out var list)) _held[key] = list = new List<Held>();
                list.Add(held);
            }
        }

        if (held is not null)
        {
            // Registered outside the lock: Cancel runs the callback inline.
            using var registration = cancellationToken.Register(() =>
            {
                lock (_gate) held.Aborted = true;
                held.Answer.TrySetCanceled(cancellationToken);
            });
            return await held.Answer.Task.ConfigureAwait(false);
        }
        return script is null ? Replay(recorded) : Build(script(recorded));
    }

    private HttpResponseMessage Replay(WireCase recorded) =>
        Build((recorded.Status, recorded.ResponseText, recorded.ResponseHeaders));

    private HttpResponseMessage Build((int Status, string Body, IReadOnlyDictionary<string, string> Headers) answer)
    {
        string? moved, composition;
        lock (_gate)
        {
            moved = _movedVersion;
            composition = _movedComposition;
        }
        if (composition is null || !answer.Headers.ContainsKey(VersionHeader))
            return WireReplayHandler.Respond(answer.Status, answer.Body, answer.Headers);

        var headers = new Dictionary<string, string>(answer.Headers, StringComparer.OrdinalIgnoreCase)
        {
            [CompositionHeader] = composition,
        };
        if (moved is null) return WireReplayHandler.Respond(answer.Status, answer.Body, headers);
        headers[VersionHeader] = moved;
        var body = answer.Body;
        if (JsonNode.Parse(body) is JsonObject root)
        {
            if (root["resolution"] is JsonObject resolution && resolution.ContainsKey("resolvedVersion"))
                resolution["resolvedVersion"] = moved;
            if (root.ContainsKey("scheme") && root.ContainsKey("schemes") && root.ContainsKey("version"))
                root["version"] = moved;
            body = root.ToJsonString();
        }
        return WireReplayHandler.Respond(answer.Status, body, headers);
    }

    private void Script(string caseId, Func<WireCase, (int Status, string Body, IReadOnlyDictionary<string, string> Headers)> answer)
    {
        var key = KeyOf(_corpus.ById[caseId]);
        lock (_gate)
        {
            if (!_scripted.TryGetValue(key, out var queue)) _scripted[key] = queue = new();
            queue.Enqueue(answer);
        }
    }

    private static void Remove(JsonNode root, string pointer)
    {
        var steps = pointer.TrimStart('/').Split('/');
        var node = root;
        foreach (var step in steps.Take(steps.Length - 1))
            node = node?[step] ?? throw new InvalidOperationException($"{pointer} names a member the recording does not carry");
        if (node is not JsonObject parent || !parent.Remove(steps[^1]))
            throw new InvalidOperationException($"{pointer} names a member the recording does not carry");
    }

    private static string KeyOf(WireCase recorded) =>
        WireCorpus.MatchKey(
            recorded.Method, VersionSegment.Replace(recorded.Target, "$1{version}"), recorded.RequestBody, recorded.HasRequestBody);

    // Puts the placeholder where the recordings carry the Context version, so
    // a request the contract allows shares a key with its recording. Returns
    // null for a request whose version segment the contract does not allow
    // under this binding, which then matches no case. Called under the gate.
    private string? Normalize(string target)
    {
        var match = ContextTarget.Match(target);
        if (!match.Success) return target;
        var context = match.Groups[1].Value;
        var rest = match.Groups[2].Success ? match.Groups[2].Value : null;
        var query = match.Groups[3].Value;
        if (rest is null) return target;
        var slash = rest.IndexOf('/');
        var first = slash < 0 ? rest : rest.Substring(0, slash);
        var tokenDefaulted = _binding == "token-defaulted";

        if (tokenDefaulted && OperationRoots.Contains(first))
        {
            // No version segment: allowed for operations, never for a resource read.
            return _resourceRoutes.Contains(rest) ? null : $"/v1/ctx/{context}/{{version}}/{rest}{query}";
        }

        var version = first;
        var route = slash < 0 ? "" : rest.Substring(slash + 1);
        bool allowed;
        if (_resourceRoutes.Contains(route)) allowed = version == _resolvedVersion;
        else if (route.Length == 0) allowed = tokenDefaulted ? version == "latest" : version == _bindingVersion || version == _resolvedVersion;
        else allowed = !tokenDefaulted && (version == _bindingVersion || version == _resolvedVersion);
        if (!allowed) return null;
        return $"/v1/ctx/{context}/{{version}}" + (route.Length == 0 ? "" : "/" + route) + query;
    }
}
