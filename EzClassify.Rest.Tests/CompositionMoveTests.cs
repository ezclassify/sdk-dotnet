using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EzClassify.Tests;

/// <summary>
/// What a composition move does to the answers around it, beyond what the
/// cache plans count: the answer that reports a move is kept under the new
/// composition, an answer sent before the move is not kept, and a pinned
/// binding reads its scheme resources without a description.
/// </summary>
public class CompositionMoveTests
{
    private const string Pinned = "1.0.0";

    private static string Recorded(string caseId) => WireCorpus.Vendored.ById[caseId].ResponseText;

    /// <summary>
    /// Answers each route from the recorded corpus with the composition the
    /// test names at that moment, counts requests per path, and can hold the
    /// requests for one path until the test releases them.
    /// </summary>
    private sealed class MovingServer : HttpMessageHandler
    {
        private readonly object _gate = new();
        private readonly Dictionary<string, int> _counts = new(StringComparer.Ordinal);
        private TaskCompletionSource<bool>? _hold;
        private string? _holdSuffix;

        public string Composition { get; set; } = "c1";

        public int Count(string suffix)
        {
            lock (_gate) return _counts.Where(pair => pair.Key.EndsWith(suffix, StringComparison.Ordinal)).Sum(pair => pair.Value);
        }

        public List<string> Paths { get; } = new();

        public void Hold(string suffix)
        {
            lock (_gate)
            {
                _holdSuffix = suffix;
                _hold = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            }
        }

        private readonly TaskCompletionSource<bool> _reached = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task Reached => _reached.Task;

        public void Release()
        {
            TaskCompletionSource<bool>? hold;
            lock (_gate)
            {
                hold = _hold;
                _hold = null;
                _holdSuffix = null;
            }
            hold?.SetResult(true);
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var path = request.RequestUri!.AbsolutePath;
            Task? wait = null;
            lock (_gate)
            {
                _counts[path] = _counts.GetValueOrDefault(path) + 1;
                Paths.Add(path);
                if (_holdSuffix is not null && path.EndsWith(_holdSuffix, StringComparison.Ordinal)) wait = _hold!.Task;
            }
            if (wait is not null)
            {
                _reached.TrySetResult(true);
                await wait.WaitAsync(cancellationToken);
            }
            // The composition is read as the answer leaves, so a held request
            // released after a move names the moved composition.
            var body = path switch
            {
                _ when path.EndsWith("/scheme/process", StringComparison.Ordinal) => Recorded("ctx-scheme-process.ok"),
                _ when path.EndsWith("/scheme/validate", StringComparison.Ordinal) => Recorded("ctx-scheme-validate.ok"),
                _ when path.EndsWith("/scheme", StringComparison.Ordinal) => Recorded("ctx-scheme-summary.full"),
                _ => Recorded("ctx-describe.ok"),
            };
            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
            response.Headers.TryAddWithoutValidation("X-EzClassify-Resolved-Version", Pinned);
            lock (_gate) response.Headers.TryAddWithoutValidation("X-EzClassify-Resolved-Composition", Composition);
            return response;
        }
    }

    private static async Task<(EzClassifyClient Client, MovingServer Server, HttpClient Http)> ConnectAsync(string version = Pinned)
    {
        var server = new MovingServer();
        var http = new HttpClient(server) { BaseAddress = new Uri("http://move.invalid/") };
        var client = await EzClassifyClient.ConnectAsync(http, "ez-full", version);
        return (client, server, http);
    }

    [Fact]
    public async Task TheAnswerThatReportsAMove_IsCachedUnderTheNewComposition()
    {
        var (client, server, http) = await ConnectAsync();
        using var _ = http;
        using var __ = client;
        await client.Scheme!.ProcessAsync("OPEN");

        server.Composition = "c2";
        await client.Scheme.ValidateAsync("OPEN");
        await client.Scheme.ValidateAsync("OPEN");

        Assert.Equal(1, server.Count("/scheme/validate"));
    }

    [Fact]
    public async Task TheResourceReadThatReportsAMove_IsHeldUnderTheNewComposition()
    {
        var (client, server, http) = await ConnectAsync();
        using var _ = http;
        using var __ = client;

        server.Composition = "c2";
        await client.Scheme!.SummaryAsync();
        await client.Scheme.SummaryAsync();

        Assert.Equal(1, server.Count("/scheme"));
    }

    [Fact]
    public async Task APinnedResourceRead_IsSentAtTheBindingVersionWithoutADescription()
    {
        var (client, server, http) = await ConnectAsync();
        using var _ = http;
        using var __ = client;
        // A move drops the held description, so a read that needed it would ask again.
        server.Composition = "c2";
        await client.Scheme!.ProcessAsync("OPEN");

        await client.Scheme.SummaryAsync();

        Assert.Equal(1, server.Count("/ez-full/" + Pinned));
        Assert.Contains("/v1/ctx/ez-full/" + Pinned + "/scheme", server.Paths);
    }

    [Fact]
    public async Task AnUnpinnedResourceRead_ReadsTheDescriptionFirstWhenNoneIsHeld()
    {
        var (client, server, http) = await ConnectAsync("latest");
        using var _ = http;
        using var __ = client;
        server.Composition = "c2";
        await client.Scheme!.ProcessAsync("OPEN");

        await client.Scheme.SummaryAsync();

        Assert.Equal(2, server.Count("/ez-full/latest"));
        Assert.Contains("/v1/ctx/ez-full/" + Pinned + "/scheme", server.Paths);
    }

    [Fact]
    public async Task AReadInFlightAcrossAMove_AnswersItsCallerAndIsNotHeld()
    {
        var (client, server, http) = await ConnectAsync();
        using var _ = http;
        using var __ = client;
        server.Hold("/scheme");
        var early = client.Scheme!.SummaryAsync();
        await server.Reached.WaitAsync(TimeSpan.FromSeconds(10));

        server.Composition = "c2";
        await client.Scheme.ProcessAsync("OPEN");
        server.Release();
        Assert.NotNull(await early.WaitAsync(TimeSpan.FromSeconds(10)));

        await client.Scheme.SummaryAsync();
        Assert.Equal(2, server.Count("/scheme"));
    }

    // An answer naming the composition held before the last move is still a
    // move: the binding never treats an earlier composition as current.
    [Fact]
    public async Task MovingBackToAnEarlierComposition_EmptiesTheCache()
    {
        var (client, server, http) = await ConnectAsync();
        using var _ = http;
        using var __ = client;
        await client.Scheme!.ProcessAsync("OPEN");

        server.Composition = "c2";
        await client.Scheme.ValidateAsync("OPEN");
        await client.Scheme.ProcessAsync("OPEN");
        server.Composition = "c1";
        await client.Scheme.ValidateAsync("SENSITIVE");
        await client.Scheme.ProcessAsync("OPEN");

        Assert.Equal(3, server.Count("/scheme/process"));
    }
}
