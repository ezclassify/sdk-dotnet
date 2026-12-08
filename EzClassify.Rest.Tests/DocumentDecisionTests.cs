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
          "record": { "decisionDigest": "sha256:record", "decidedAt": "2026-12-05T16:02:11.402Z",
                      "actor": { "id": "jrivera@agency.example", "name": "J. Rivera, Program Analyst" },
                      "findingId": "sha256:finding", "decision": "accepted",
                      "guide": { "kind":"guide","id":"g1","version":"1.0.0", "name": "Notional Guide", "issuer": "Notional Office", "issued": "2026-06-02" },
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
          "surfaces": [ { "scopeId": "authority", "label": "Authority Block", "rendered": "Authority: J. Rivera", "assertions": [ { "categoryId": "source", "conceptId": "derived_from", "confidence": "certain", "source": "parse" } ], "valid": true, "errors": [] } ],
          "basis": [ { "citation": "Notional Guide, item 4.2", "rule": { "artifact": {"kind":"guide","id":"g1","version":"1.0.0"}, "ruleId": "r1", "ruleDigest": "sha256:rule" }, "statedOn": [ "authority" ] } ] }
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
            Assert.Equal("sha256:finding", sent["determination"]!["findingId"]!.GetValue<string>());
            Assert.Equal("accepted", sent["determination"]!["decision"]!.GetValue<string>());
            Assert.Equal("Confirmed.", sent["determination"]!["reason"]!.GetValue<string>());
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
            var decision = JsonNode.Parse(handler.Requests[^1].Body!)!["determination"]!.AsObject();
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
            Assert.Equal("sha256:record", record.DecisionDigest);
            Assert.Equal("g1", record.Guide.Id);
            Assert.Equal("authority", Assert.Single(record.Result!.Surfaces).ScopeId);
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
            Assert.Equal("derived_from", Assert.Single(Assert.Single(record.Result.Surfaces).Assertions).ConceptId);
            Assert.Equal("authority", Assert.Single(Assert.Single(record.Result.Basis).StatedOn));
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
        var withoutRecord = JsonNode.Parse(DecisionBody(true, Result))!.AsObject();
        withoutRecord.Remove("record");
        var (client, _) = await CtxClientFactory.ConnectAsync(Route(withoutRecord.ToJsonString()));
        using (client)
        {
            var error = await Assert.ThrowsAsync<System.Text.Json.JsonException>(() => client.Document!.DecideAsync(
                "text", new GuideFindingDetermination("f", GuideFindingDecision.Accepted), Reviewer));
            Assert.Equal("$.result.record", error.Path);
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
            Assert.Equal(EzClassifyClientErrorKind.InvalidInput, error.Kind);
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
    public async Task Decide_ReachesAServerOnceWhenTheServerDropsTheConnectionAfterReadingIt()
    {
        // The server answers the connect-time description on a kept-alive
        // connection, then reads the decision off that same connection and
        // closes it without answering. That is the case a transport might be
        // tempted to resend, and it counts every decision that arrives.
        await using var server = DroppingServer.Start();
        using var client = await EzClassifyClient.ConnectAsync(server.Url, "acme-marking", "1.0.0");

        var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.Document!.DecideAsync(
            "text", new GuideFindingDetermination("f", GuideFindingDecision.Accepted), Reviewer));

        Assert.Null(error.StatusCode);
        await Task.Delay(300);
        Assert.Equal(1, server.DecisionsReceived);
        Assert.Equal(1, server.ConnectionsAccepted);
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
    [InlineData("invalid-document-date")]
    [InlineData("invalid-actor")]
    [InlineData("invalid-reason")]
    public async Task Decide_ReportsTheRuntimesRefusalOfItsInput(string detail)
    {
        var routes = new Dictionary<string, (HttpStatusCode, string)>
        {
            ["/document/decision"] = (HttpStatusCode.BadRequest, $$"""{"error":"invalid_input","code":"INVALID_INPUT","detail":"{{detail}}"}"""),
        };
        var (client, handler) = await CtxClientFactory.ConnectAsync(routes);
        using (client)
        {
            var actor = new GuideActor("jrivera", "J. Rivera,\nProgram Analyst");
            var error = await Assert.ThrowsAsync<EzClassifyClientException>(() => client.Document!.DecideAsync(
                "text", new GuideFindingDetermination("f", GuideFindingDecision.Accepted), actor, documentDate: "2026-02-30"));
            Assert.Equal(400, error.StatusCode);
            Assert.Equal(EzClassifyClientErrorKind.InvalidInput, error.Kind);
            Assert.Equal(detail, error.Detail);

            // The runtime is the one that judges the input, so it reaches the wire as given.
            var sent = JsonNode.Parse(handler.Requests[^1].Body!)!;
            Assert.Equal("2026-02-30", sent["documentDate"]!.GetValue<string>());
            Assert.Equal("J. Rivera,\nProgram Analyst", sent["actor"]!["name"]!.GetValue<string>());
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

    // A loopback HTTP server: it answers the context description on a kept-alive
    // connection, and closes the connection on reading a decision, with no answer.
    private sealed class DroppingServer : IAsyncDisposable
    {
        private readonly System.Net.Sockets.TcpListener _listener;
        private readonly Task _loop;
        private int _decisions;
        private int _connections;

        private DroppingServer(System.Net.Sockets.TcpListener listener)
        {
            _listener = listener;
            Url = $"http://127.0.0.1:{((System.Net.IPEndPoint)listener.LocalEndpoint).Port}/";
            _loop = AcceptAsync();
        }

        public string Url { get; }

        public int ConnectionsAccepted => Volatile.Read(ref _connections);

        public int DecisionsReceived => Volatile.Read(ref _decisions);

        public static DroppingServer Start()
        {
            var listener = new System.Net.Sockets.TcpListener(System.Net.IPAddress.Loopback, 0);
            listener.Start();
            return new DroppingServer(listener);
        }

        private async Task AcceptAsync()
        {
            while (true)
            {
                System.Net.Sockets.TcpClient socket;
                try { socket = await _listener.AcceptTcpClientAsync().ConfigureAwait(false); }
                catch (Exception) { return; }
                Interlocked.Increment(ref _connections);
                _ = Task.Run(() => ServeAsync(socket));
            }
        }

        private async Task ServeAsync(System.Net.Sockets.TcpClient socket)
        {
            using (socket)
            {
                var stream = socket.GetStream();
                var buffer = new List<byte>();
                var one = new byte[1];
                try
                {
                    while (true)
                    {
                        buffer.Clear();
                        while (!EndsWithBlankLine(buffer))
                        {
                            if (await stream.ReadAsync(one, 0, 1).ConfigureAwait(false) == 0) return;
                            buffer.Add(one[0]);
                        }
                        var head = System.Text.Encoding.ASCII.GetString(buffer.ToArray());
                        var length = 0;
                        foreach (var line in head.Split(new[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries))
                            if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                                length = int.Parse(line.Substring(15).Trim());
                        for (var read = 0; read < length; read++)
                            if (await stream.ReadAsync(one, 0, 1).ConfigureAwait(false) == 0) return;

                        if (head.Contains("/document/decision"))
                        {
                            Interlocked.Increment(ref _decisions);
                            return;
                        }
                        var body = System.Text.Encoding.UTF8.GetBytes(ContextProbe.Body);
                        var reply = System.Text.Encoding.ASCII.GetBytes(
                            "HTTP/1.1 200 OK\r\nContent-Type: application/json\r\nX-EzClassify-Resolved-Version: 1.0.0\r\n"
                            + $"Content-Length: {body.Length}\r\n\r\n");
                        await stream.WriteAsync(reply, 0, reply.Length).ConfigureAwait(false);
                        await stream.WriteAsync(body, 0, body.Length).ConfigureAwait(false);
                    }
                }
                catch (Exception) { }
            }
        }

        private static bool EndsWithBlankLine(List<byte> bytes) =>
            bytes.Count >= 4 && bytes[bytes.Count - 4] == 13 && bytes[bytes.Count - 3] == 10
            && bytes[bytes.Count - 2] == 13 && bytes[bytes.Count - 1] == 10;

        public async ValueTask DisposeAsync()
        {
            _listener.Stop();
            await _loop.ConfigureAwait(false);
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
