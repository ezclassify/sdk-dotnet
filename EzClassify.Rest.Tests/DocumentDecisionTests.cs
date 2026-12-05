using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace EzClassify.Tests;

/// <summary>
/// Recording a guide decision: the request it sends, what it reads back, and
/// the guarantee that it is sent exactly once.
/// </summary>
public class DocumentDecisionTests
{
    private static readonly GuideActor Reviewer = new("jrivera@agency.example", "J. Rivera, Program Analyst");

    private const string Rule = """{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:rule"}""";

    private static string DecisionBody(bool recorded, string result) => $$"""
        { "recorded": {{(recorded ? "true" : "false")}},
          "record": { "recordId": "sha256:record", "decidedAt": "2026-12-05T16:02:11.402Z",
                      "actor": { "id": "jrivera@agency.example", "name": "J. Rivera, Program Analyst" },
                      "findingId": "sha256:finding", "decision": "accepted",
                      "guide": { "guide": {"kind":"guide","id":"g1","version":"1.0.0"}, "name": "Notional Guide", "issuer": "Notional Office", "issued": "2026-06-02" },
                      "rule": {{Rule}}, "ruleName": "Sensitive content", "reference": "4.2",
                      "passageText": "This paragraph is sensitive.", "passageTruncated": false,
                      "evidence": [ { "start": 23, "end": 32, "offsetEncoding": "utf-8-bytes", "rule": {{Rule}}, "matched": "sensitive" } ],
                      "documentDate": "2026-12-05", "documentDigest": "sha256:doc", "result": {{result}} },
          "report": { "whole": null, "wholes": [], "wholeValidation": null, "parts": [], "wholeCoversParts": null,
                      "unmarkedSpans": [], "proceduralFlags": [], "overallVerdict": "mixed", "vocabulary": null,
                      "documentDigest": "sha256:doc", "guideAssessment": null,
                      "markingRequirements": { "whole": false, "part": false }, "limitations": [] } }
        """;

    private const string Projection = """{"profile":"standard","detailsComplete":false,"omittedFields":[],"counts":{"nominations":0,"evidenceSpans":0,"guideUnits":0}}""";

    private const string Result = """
        { "rendered": "SENSITIVE", "assertions": [ { "categoryId": "level", "conceptId": "SENSITIVE" } ],
          "surfaces": [ { "surface": "authority", "label": "Authority Block", "rendered": "Authority: J. Rivera", "valid": true, "errors": [] } ],
          "basis": [ { "citation": "Notional Guide, item 4.2", "rule": { "artifact": {"kind":"guide","id":"g1","version":"1.0.0"}, "ruleId": "r1", "ruleDigest": "sha256:rule" } } ] }
        """;

    private static string Envelope(string result) =>
        $$"""{"resolution":{"contextId":"acme-marking","requestedVersion":"1.0.0","resolvedVersion":"1.0.0","artifacts":[]},"responseProjection":{{Projection}},"result":{{result}}}""";

    private static Dictionary<string, (HttpStatusCode, string)> Route(string body) => new()
    {
        ["/document/decision"] = (HttpStatusCode.OK, Envelope(body)),
    };

    [Fact]
    public async Task Decide_SendsTheDecisionAndTheActorToTheDecisionRoute()
    {
        var (client, handler) = await CtxClientFactory.ConnectAsync(Route(DecisionBody(true, Result)));
        using (client)
        {
            await client.Document!.DecideAsync(
                "OPEN\nThis paragraph is sensitive.",
                new GuideFindingDetermination("sha256:finding", GuideFindingDecision.Accepted) { Reason = "Confirmed." },
                Reviewer,
                documentDate: "2026-12-05");

            var (method, path, body) = handler.Requests[^1];
            Assert.Equal("POST", method);
            Assert.Equal("/v1/ctx/acme-marking/1.0.0/document/decision", path);
            var sent = JsonNode.Parse(body!)!;
            Assert.Equal("OPEN\nThis paragraph is sensitive.", sent["text"]!.GetValue<string>());
            Assert.Equal("2026-12-05", sent["documentDate"]!.GetValue<string>());
            Assert.Equal("jrivera@agency.example", sent["actor"]!["id"]!.GetValue<string>());
            Assert.Equal("J. Rivera, Program Analyst", sent["actor"]!["name"]!.GetValue<string>());
            Assert.Equal("sha256:finding", sent["decision"]!["findingId"]!.GetValue<string>());
            Assert.Equal("accepted", sent["decision"]!["decision"]!.GetValue<string>());
            Assert.Equal("Confirmed.", sent["decision"]!["reason"]!.GetValue<string>());
            Assert.Null(sent["guideDeterminations"]);
        }
    }

    [Fact]
    public async Task Decide_LeavesTheReasonOffTheWireWhenThereIsNone()
    {
        var (client, handler) = await CtxClientFactory.ConnectAsync(Route(DecisionBody(true, Result)));
        using (client)
        {
            await client.Document!.DecideAsync("text", new GuideFindingDetermination("f", GuideFindingDecision.Rejected), Reviewer);
            var decision = JsonNode.Parse(handler.Requests[^1].Body!)!["decision"]!.AsObject();
            Assert.False(decision.ContainsKey("reason"));
        }
    }

    [Fact]
    public async Task Decide_ReadsTheRecordTheResultAndTheAudit()
    {
        var (client, _) = await CtxClientFactory.ConnectAsync(Route(DecisionBody(true, Result)));
        using (client)
        {
            var envelope = await client.Document!.DecideAsync(
                "text", new GuideFindingDetermination("sha256:finding", GuideFindingDecision.Accepted), Reviewer);

            Assert.True(envelope.Result.Recorded);
            var record = envelope.Result.Record;
            Assert.Equal("sha256:record", record.RecordId);
            Assert.Equal("2026-12-05T16:02:11.402Z", record.DecidedAt);
            Assert.Equal("J. Rivera, Program Analyst", record.Actor.Name);
            Assert.Equal(GuideFindingDecision.Accepted, record.Decision);
            Assert.Equal("Notional Guide", record.Guide.Name);
            Assert.Equal("Notional Office", record.Guide.Issuer);
            Assert.Equal("4.2", record.Reference);
            Assert.Equal("This paragraph is sensitive.", record.PassageText);
            Assert.False(record.PassageTruncated);
            Assert.Equal("sensitive", Assert.Single(record.Evidence).Matched);
            Assert.Equal("2026-12-05", record.DocumentDate);
            Assert.Null(record.Reason);
            Assert.Equal("SENSITIVE", record.Result!.Rendered);
            Assert.Equal("Authority: J. Rivera", Assert.Single(record.Result.Surfaces).Rendered);
            Assert.Equal("Notional Guide, item 4.2", Assert.Single(record.Result.Basis).Citation);
            Assert.Equal(AuditVerdict.Mixed, envelope.Result.Report.OverallVerdict);
        }
    }

    [Fact]
    public async Task Decide_ReadsAnUnrecordedDecisionWithNoMarking()
    {
        var (client, _) = await CtxClientFactory.ConnectAsync(Route(DecisionBody(false, "null")));
        using (client)
        {
            var envelope = await client.Document!.DecideAsync(
                "text", new GuideFindingDetermination("f", GuideFindingDecision.Rejected), Reviewer);
            Assert.False(envelope.Result.Recorded);
            Assert.Null(envelope.Result.Record.Result);
        }
    }

    [Fact]
    public async Task Decide_RefusesAResponseMissingTheRecord()
    {
        var (client, _) = await CtxClientFactory.ConnectAsync(Route("""{ "recorded": true, "report": {} }"""));
        using (client)
        {
            await Assert.ThrowsAnyAsync<Exception>(() => client.Document!.DecideAsync(
                "text", new GuideFindingDetermination("f", GuideFindingDecision.Accepted), Reviewer));
        }
    }

    [Fact]
    public async Task Decide_ReportsAFindingTheDocumentDoesNotHold()
    {
        var routes = new Dictionary<string, (HttpStatusCode, string)>
        {
            ["/document/decision"] = (HttpStatusCode.BadRequest, """{"error":"invalid_input","code":"INVALID_INPUT","detail":"unknown-finding"}"""),
        };
        var (client, _) = await CtxClientFactory.ConnectAsync(routes);
        using (client)
        {
            var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.Document!.DecideAsync(
                "text", new GuideFindingDetermination("sha256:gone", GuideFindingDecision.Accepted), Reviewer));
            Assert.Equal(400, error.StatusCode);
            Assert.Equal("INVALID_INPUT", error.Code);
            Assert.Equal("unknown-finding", error.Detail);
        }
    }

    [Fact]
    public async Task Decide_IsNeverAnsweredFromTheCache()
    {
        var (client, handler) = await CtxClientFactory.ConnectAsync(Route(DecisionBody(true, Result)));
        using (client)
        {
            var decision = new GuideFindingDetermination("sha256:finding", GuideFindingDecision.Accepted);
            await client.Document!.DecideAsync("text", decision, Reviewer);
            await client.Document.DecideAsync("text", decision, Reviewer);
            Assert.Equal(2, handler.Requests.FindAll(request => request.Path.EndsWith("/document/decision", StringComparison.Ordinal)).Count);
        }
    }

    [Fact]
    public async Task Decide_IsNotRepeatedAfterATransportFailure()
    {
        var handler = new DecisionFailureHandler();
        using var http = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:8080") };
        using var client = await EzClassifyClient.ConnectAsync(http, "acme-marking", "1.0.0");

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.Document!.DecideAsync(
            "text", new GuideFindingDetermination("f", GuideFindingDecision.Accepted), Reviewer));

        Assert.Null(error.StatusCode);
        Assert.Equal(1, handler.DecisionAttempts);
    }

    [Fact]
    public async Task Decide_StopsWhenTheCallerCancels()
    {
        using var http = new HttpClient(new NeverRespondingDecisionHandler()) { BaseAddress = new Uri("http://localhost:8080") };
        using var client = await EzClassifyClient.ConnectAsync(http, "acme-marking", "1.0.0");
        using var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromMilliseconds(50));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => client.Document!.DecideAsync(
            "text", new GuideFindingDetermination("f", GuideFindingDecision.Accepted), Reviewer, cancellationToken: cts.Token));
    }

    [Theory]
    [InlineData("2026-02-30")]
    [InlineData("2026-1-05")]
    [InlineData("05/12/2026")]
    [InlineData("")]
    public async Task ADocumentDateThatIsNotARealCalendarDateIsRefusedBeforeAnythingIsSent(string date)
    {
        var (client, handler) = await CtxClientFactory.ConnectAsync(Route(DecisionBody(true, Result)));
        using (client)
        {
            await Assert.ThrowsAsync<ArgumentException>(() => client.Document!.AuditAsync("text", null, documentDate: date));
            await Assert.ThrowsAsync<ArgumentException>(() => client.Document!.DecideAsync(
                "text", new GuideFindingDetermination("f", GuideFindingDecision.Accepted), Reviewer, documentDate: date));
            Assert.Empty(handler.Requests.FindAll(request => request.Path.Contains("/document/", StringComparison.Ordinal)));
        }
    }

    [Theory]
    [InlineData("", "J. Rivera")]
    [InlineData("jrivera", "")]
    public async Task AnActorWithNothingInItIsRefusedBeforeAnythingIsSent(string id, string name)
    {
        var (client, handler) = await CtxClientFactory.ConnectAsync(Route(DecisionBody(true, Result)));
        using (client)
        {
            var actor = new GuideActor(id, name);
            await Assert.ThrowsAsync<ArgumentException>(() => client.Document!.AuditAsync("text", null, actor: actor));
            await Assert.ThrowsAsync<ArgumentException>(() => client.Document!.DecideAsync(
                "text", new GuideFindingDetermination("f", GuideFindingDecision.Accepted), actor));
            Assert.Empty(handler.Requests.FindAll(request => request.Path.Contains("/document/", StringComparison.Ordinal)));
        }
    }

    [Fact]
    public async Task Audit_SendsTheDocumentDateAndTheActor()
    {
        var (client, handler) = await CtxClientFactory.ConnectAsync(new Dictionary<string, (HttpStatusCode, string)>
        {
            ["/document/audit"] = (HttpStatusCode.OK, Envelope(JsonNode.Parse(DecisionBody(true, "null"))!["report"]!.ToJsonString())),
        });
        using (client)
        {
            await client.Document!.AuditAsync("text", null, documentDate: "2026-12-05", actor: Reviewer);
            var sent = JsonNode.Parse(handler.Requests[^1].Body!)!;
            Assert.Equal("2026-12-05", sent["documentDate"]!.GetValue<string>());
            Assert.Equal("jrivera@agency.example", sent["actor"]!["id"]!.GetValue<string>());
        }
    }

    // Answers the connect-time description, then drops every decision before a response.
    private sealed class DecisionFailureHandler : HttpMessageHandler
    {
        public int DecisionAttempts { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if ((request.RequestUri?.PathAndQuery ?? "").EndsWith("/document/decision", StringComparison.Ordinal))
            {
                DecisionAttempts++;
                throw new HttpRequestException("Connection reset");
            }
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(ContextProbe.Body, System.Text.Encoding.UTF8, "application/json"),
            });
        }
    }

    private sealed class NeverRespondingDecisionHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (!(request.RequestUri?.PathAndQuery ?? "").EndsWith("/document/decision", StringComparison.Ordinal))
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(ContextProbe.Body, System.Text.Encoding.UTF8, "application/json"),
                };
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(false);
            throw new InvalidOperationException("unreachable");
        }
    }
}
