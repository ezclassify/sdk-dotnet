using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;

namespace EzClassify.Tests;

/// <summary>
/// Live-server smoke test: boots nothing itself, but when EZC_SMOKE_URL points at
/// a running EzClassify REST runtime (the ghcr.io/ezclassify/rest-api image with its
/// license and bundles mounted, or the ezclassify-rest-api binary) this drives one real round-trip through the
/// published <see cref="EzClassifyClient"/> wire path (a GET /v1/health ping, a
/// Context-bound process request, and a guide decision on a nominated finding) and asserts the SDK speaks the server's actual
/// prefix and version.
///
/// The conformance and replayer-contract suites replay recorded fixtures and are
/// self-consistent by construction, so a prefix or version regression can pass
/// them while 404-ing against a real server.
/// This test closes that gap: it is the one case that fails loudly if the client
/// and the live wire contract disagree.
///
/// It carries the <c>Live</c> category, which the default offline <c>make test</c>
/// excludes. Run it with <c>make smoke URL=&lt;server-url&gt;</c> against a running
/// REST API that serves the Context it names; it fails when EZC_SMOKE_URL is
/// unset rather than passing without having run.
/// </summary>
public class LiveServerSmokeTests
{
    private static string ContextId =>
        Environment.GetEnvironmentVariable("EZC_SMOKE_CONTEXT_ID") ?? "cedar-valley-protection";
    private static string ProcessInput =>
        Environment.GetEnvironmentVariable("EZC_SMOKE_INPUT") ?? "confidential";
    private static string ProcessExpected =>
        Environment.GetEnvironmentVariable("EZC_SMOKE_EXPECTED") ?? "CONFIDENTIAL";

    // Outputs process is asked to write into `renders`, which holds only the ones named.
    private static string[] ProcessOutputs =>
        (Environment.GetEnvironmentVariable("EZC_SMOKE_OUTPUTS") ?? "default,short").Split(',');

    // A Context whose guide nominates a finding in GuideText.
    private static string GuideContextId =>
        Environment.GetEnvironmentVariable("EZC_SMOKE_GUIDE_CONTEXT_ID") ?? "capco-demo";
    private static string GuideText =>
        Environment.GetEnvironmentVariable("EZC_SMOKE_GUIDE_TEXT") ?? "A test is scheduled for 12 March.";

    private readonly ITestOutputHelper _output;

    public LiveServerSmokeTests(ITestOutputHelper output) => _output = output;

    private static string? SmokeUrl =>
        Environment.GetEnvironmentVariable("EZC_SMOKE_URL")?.TrimEnd('/');

    private static (string Url, RestClientCredentials Credentials) SmokeTarget()
    {
        var url = SmokeUrl;
        if (string.IsNullOrEmpty(url))
        {
            Assert.Fail(
                "EZC_SMOKE_URL is not set. Run `make smoke URL=<server-url>` against a " +
                "running REST API.");
        }

        return (
            url,
            new RestClientCredentials(
                Environment.GetEnvironmentVariable("EZC_SMOKE_ACCESS_TOKEN"),
                Environment.GetEnvironmentVariable("EZC_SMOKE_CONTEXT_TOKEN")));
    }

    [Fact]
    [Trait("Category", "Live")]
    public async Task LiveServer_PingAndProcess_SpeakV1()
    {
        var (url, credentials) = SmokeTarget();
        using var client = new EzClassifyClient(url, credentials);

        // GET /v1/health via the client.
        var ping = await client.PingAsync();
        Assert.False(string.IsNullOrEmpty(ping.EngineVersion));
        Assert.Equal(
            client.EngineSpecVersion.Split('.')[0],
            ping.EngineVersion.Split('.')[0]);
        _output.WriteLine($"live server wire version: {ping.EngineVersion}");

        // Context-bound round-trip: GET /v1/ctx/{id}/latest resolves a version,
        // then process and access calls use only Context routes.
        using var ctx = await EzClassifyClient.ConnectAsync(url, ContextId, null, credentials);
        Assert.False(string.IsNullOrEmpty(ctx.ResolvedVersion));
        var result = await ctx.Scheme!.ProcessAsync(ProcessInput, outputs: ProcessOutputs);
        Assert.True(result.Result.Valid);
        Assert.Equal(ProcessExpected, result.Result.Rendered);
        // process answers with the form that carries corrections.
        var recognition = Assert.IsType<RecognitionWithCorrections>(result.Result.Recognition);
        Assert.Equal(RecognitionStatus.Complete, recognition.Status);
        Assert.Equal(
            ProcessOutputs.OrderBy(name => name),
            result.Result.Renders.Keys.OrderBy(name => name));
        Assert.All(result.Result.Renders.Values, render => Assert.NotNull(render.Assessment));
        var refusal = await Assert.ThrowsAsync<EzClassifyClientException>(() =>
            ctx.Scheme.RenderAsync(
                result.Result.Assertions,
                "authority_block",
                RenderPreservation.Full));
        Assert.Equal(400, refusal.StatusCode);
        Assert.Equal("INVALID_INPUT", refusal.Code);
        _output.WriteLine(
            $"process('{ProcessInput}') -> {result.Result.Rendered} (valid={result.Result.Valid})");
    }

    [Fact]
    [Trait("Category", "Live")]
    public async Task LiveServer_DecisionOnANominatedFinding()
    {
        var (url, credentials) = SmokeTarget();
        using var ctx = await EzClassifyClient.ConnectAsync(url, GuideContextId, null, credentials);
        var actor = new GuideActor("smoke-reviewer", "Smoke Reviewer");

        var audit = await ctx.Document!.AuditAsync(GuideText);
        var nominations = audit.Result.GuideAssessment!.Evaluation!.Nominations;
        Assert.NotEmpty(nominations);
        var findingId = nominations[0].FindingId;

        var decided = await ctx.Document.DecideAsync(
            GuideText,
            new GuideFindingDetermination(findingId, GuideFindingDecision.Accepted),
            actor);
        var record = decided.Result.Record;
        Assert.Equal(findingId, record.FindingId);
        Assert.Equal(actor.Id, record.Actor.Id);
        Assert.Equal(actor.Name, record.Actor.Name);
        Assert.Equal(GuideFindingDecision.Accepted, record.Decision);
        var determined = decided.Result.Report.GuideAssessment!.DeterminedRequiredWhole;
        Assert.NotNull(determined);
        Assert.False(string.IsNullOrEmpty(determined.Rendered));
        Assert.NotNull(determined.Surfaces);
        _output.WriteLine($"decision recorded={decided.Result.Recorded} -> {determined.Rendered}");

        var refusal = await Assert.ThrowsAsync<EzClassifyClientException>(() =>
            ctx.Document.DecideAsync(
                GuideText,
                new GuideFindingDetermination("sha256:" + new string('a', 64), GuideFindingDecision.Accepted),
                actor));
        Assert.Equal(400, refusal.StatusCode);
        Assert.Equal("INVALID_INPUT", refusal.Code);
        Assert.Equal("unknown-finding", refusal.Detail?.Reason);
    }
}
