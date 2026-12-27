using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using System.Threading;
using System.Reflection;
using System.Net.Http.Headers;
using Xunit;

namespace EzClassify.Tests;

/// <summary>
/// Every recorded exchange in the vendored wire corpus that this client's
/// surface can reach, driven through the public client against a transport
/// that answers nothing else.
///
/// The transport is the request assertion: a call that sends a different path,
/// method or body finds no recording and fails beside the one it missed. The
/// drivers are the response assertion: each parses the recorded answer through
/// the same public call an integrator makes, and checks what it read against
/// what was recorded. Nothing here restates the contract, so the corpus and the
/// client cannot agree with each other by sharing a mistake.
///
/// A request no public call can form goes through the private transport, and
/// each such driver names the reviewed reason. Every recording is driven, with
/// no skips.
/// </summary>
public class WireCorpusReplayTests
{
    private const string Version = "1.0.0";
    private const string Clearance = """{"clearance":"OPEN"}""";
    private const string Releasable = "OPEN\nThis document is releasable.";
    private const string RecordText = "LOW\nThe launch date is in the handbook.";
    private const string SensitiveParagraph = "OPEN\nThis paragraph is sensitive.";

    private static string RecordedFindingId(string id) => WireCorpus.Vendored.ById[id].RequestBody!["determination"]!["findingId"]!.GetValue<string>();

    private static string RecordedText(string id) => WireCorpus.Vendored.ById[id].RequestBody!["text"]!.GetValue<string>();

    private const string LoosePair = "Loose paragraph.\n\nAnother loose paragraph.";
    private const string MarkedThenLoose = "OPEN\n\n(OPEN) Marked paragraph.\n\nLoose paragraph.";

    // Which spans no part marking governs is the scan's whole answer for a
    // document that requires part markings, so the spans are compared exactly.
    private static Action<object?, JsonNode?> SameUnmarked() =>
        Check<ContextSchemeScanResult>((r, body) =>
        {
            Assert.Equal(
                body["result"]!["unmarked"]!.AsArray().Select(span => (span!["start"]!.GetValue<int>(), span["end"]!.GetValue<int>())),
                r.Result.Unmarked.Select(span => (span.Start, span.End)));
            Assert.Equal(body["result"]!["limits"]!["status"]!.GetValue<string>(), r.Result.Limits.Status.ToString());
        });

    // The errors are the judgment these recordings exist to pin down.
    private static Action<object?, JsonNode?> SameJudgment() =>
        Check<ContextSchemeProcessResult>((r, body) =>
        {
            SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count);
            Assert.Equal(
                body["result"]!["errors"]!.AsArray().Select(e => e!["kind"]!.GetValue<string>()),
                r.Result.Errors.Select(e => e.Kind));
        });

    private static string? RecordedEnvironment(string id) => WireCorpus.Vendored.ById[id].RequestBody?["environment"]?.ToJsonString();

    // Fixed fixture credentials make missing, wrong, or extra headers fail.
    private static readonly RestClientCredentials Carrier = new(null, "fixture-context-carrier");
    private static readonly RestClientCredentials Bearer = new("fixture-refused-bearer", "fixture-context-carrier");
    private static readonly RestClientCredentials Anonymous = RestClientCredentials.None;

    private static readonly Assertion Open = new(categoryId: "level", conceptId: "OPEN", confidence: AssertionConfidence.Certain, source: "explicit");
    private static readonly Assertion Sensitive = new(categoryId: "level", conceptId: "SENSITIVE", confidence: AssertionConfidence.Certain, source: "explicit");

    /// <summary>
    /// One replay: the Context to bind (null for the root client), the cases it
    /// must emit, each exactly once, the call that emits them, and what to check
    /// on a successful answer against the recorded body of the first case. A
    /// driver that sends through the private transport names the reason no
    /// public call can send its case.
    /// </summary>
    private sealed record Driver(
        string? Context,
        IReadOnlyList<string> Cases,
        RestClientCredentials Credentials,
        Func<EzClassifyClient, Task<object?>> Run,
        Action<object?, JsonNode?>? Verify,
        string? Seam = null,
        int Requests = 1)
    {
        public bool Private => Seam is not null;
    }

    private static Driver Root(
        string caseId,
        Func<EzClassifyClient, Task<object?>> run,
        Action<object?, JsonNode?>? verify = null,
        RestClientCredentials? credentials = null) =>
        new(null, new[] { caseId }, credentials ?? Carrier, run, verify);

    private static Driver Ctx(
        string context,
        string caseId,
        Func<EzClassifyClient, Task<object?>> run,
        Action<object?, JsonNode?>? verify = null,
        RestClientCredentials? credentials = null) =>
        new(context, new[] { caseId }, credentials ?? Carrier, run, verify);

    // Connecting reads the Context description and holds it, so a later
    // describe is answered from that one recorded exchange without a trip.
    private static Driver Described(
        string context,
        string caseId,
        Func<EzClassifyClient, Task<object?>> run,
        Action<object?, JsonNode?> verify) =>
        new(context, new[] { caseId }, Carrier, run, verify);

    private static Action<object?, JsonNode?> Check<T>(Action<T, JsonNode> check) =>
        (value, recorded) =>
        {
            Assert.NotNull(recorded);
            check(Assert.IsAssignableFrom<T>(value), recorded!);
        };

    // A marking result is read through to the verdicts and the marking itself,
    // which is what every reader of it acts on.
    private static void SameMarking(JsonNode recorded, bool valid, bool inputWasValid, string rendered, int assertions)
    {
        Assert.Equal(recorded["valid"]!.GetValue<bool>(), valid);
        Assert.Equal(recorded["inputWasValid"]!.GetValue<bool>(), inputWasValid);
        Assert.Equal(recorded["rendered"]!.GetValue<string>(), rendered);
        Assert.Equal(recorded["assertions"]!.AsArray().Count, assertions);
    }

    private static void SameCount<T>(IReadOnlyCollection<T> parsed, JsonNode recorded) =>
        Assert.Equal(recorded.AsArray().Count, parsed.Count);

    private static readonly IReadOnlyDictionary<string, Driver> Drivers = new Dictionary<string, Driver>(StringComparer.Ordinal)
    {
        // -- the root client -------------------------------------------------
        ["health.ok"] = Root("health.ok",
            async c => await c.PingAsync(),
            Check<Health>((ping, body) => Assert.Equal(body["engineVersion"]!.GetValue<string>(), ping.EngineVersion)),
            Anonymous),
        ["denial.authenticated-health-still-open"] = Root("denial.authenticated-health-still-open",
            async c => await c.PingAsync(),
            Check<Health>((ping, body) => Assert.Equal(body["engineVersion"]!.GetValue<string>(), ping.EngineVersion)),
            Anonymous),
        ["ctx-list.ok"] = Root("ctx-list.ok",
            async c => await c.ListContextsAsync(),
            Check<IReadOnlyList<string>>((ids, body) =>
                Assert.Equal(body["contexts"]!.AsArray().Select(id => id!.GetValue<string>()), ids))),
        ["ctx-versions.ok"] = Root("ctx-versions.ok",
            async c => await c.ListContextVersionsAsync("ez-full"),
            Check<IReadOnlyList<string>>((versions, body) =>
                Assert.Equal(body["versions"]!.AsArray().Select(v => v!.GetValue<string>()), versions))),

        // -- binding: ConnectAsync reads the description of the Context it binds to --
        ["ctx-describe.ok"] = Ctx("ez-full", "ctx-describe.ok",
            c => Task.FromResult<object?>(c.ResolvedVersion),
            (version, _) => Assert.Equal(WireCorpus.Vendored.ById["ctx-describe.ok"].ResponseHeaders["x-ezclassify-resolved-version"], version)),
        ["ctx-describe.pinned"] = Described("ez-exact", "ctx-describe.pinned",
            async c => await c.DescribeContextAsync(),
            Check<ContextDescription>((description, body) =>
            {
                Assert.Equal(body["id"]!.GetValue<string>(), description.Id);
                Assert.Equal(body["scheme"]!["version"]!.GetValue<string>(), description.Scheme.Version);
            })),
        ["ctx-describe.presets"] = Ctx("ez-presets", "ctx-describe.presets",
            c => Task.FromResult<object?>(c.ResolvedVersion),
            (version, _) => Assert.Equal(WireCorpus.Vendored.ById["ctx-describe.presets"].ResponseHeaders["x-ezclassify-resolved-version"], version)),

        ["ctx-describe.crosswalks"] = Described("ez-crosswalk", "ctx-describe.crosswalks",
            async c => await c.DescribeContextAsync(),
            Check<ContextDescription>((description, body) =>
            {
                Assert.Equal(body["id"]!.GetValue<string>(), description.Id);
                Assert.Equal(body["version"]!.GetValue<string>(), description.Version);
                Assert.Equal(body["scheme"]!["resolvedVersion"]!.GetValue<string>(), description.Scheme.ResolvedVersion);
                // The crosswalk is named as declared (latest) and as resolved.
                var crosswalk = Assert.Single(description.Crosswalks!);
                Assert.Equal(body["crosswalks"]![0]!["id"]!.GetValue<string>(), crosswalk.Id);
                Assert.Equal("latest", crosswalk.Version);
                Assert.Equal("1.0.0", crosswalk.ResolvedVersion);
                Assert.Null(crosswalk.Layers);
                Assert.Null(description.Guides);
                Assert.Null(description.Access);
                Assert.Equal(
                    body["schemes"]!.AsArray().Select(s => s!["selector"]!.GetValue<string>()),
                    description.Schemes.Select(s => s.Selector));
                Assert.Equal(
                    new[] { ContextSchemeRole.Primary, ContextSchemeRole.CrosswalkSource },
                    description.Schemes[0].Roles);
                Assert.Equal(new[] { ContextSchemeRole.CrosswalkTarget }, description.Schemes[1].Roles);
            })),
        ["ctx-describe.marked"] = Described("ez-marked", "ctx-describe.marked",
            async c => await c.DescribeContextAsync(),
            Check<ContextDescription>((description, body) =>
            {
                Assert.Equal(body["id"]!.GetValue<string>(), description.Id);
                Assert.Equal(body["guides"]![0]!["id"]!.GetValue<string>(), Assert.Single(description.Guides!).Id);
                Assert.Equal(body["access"]!["id"]!.GetValue<string>(), description.Access!.Id);
            })),

        // -- documents --------------------------------------------------------
        ["ctx-document-audit.ok"] = Ctx("ez-full", "ctx-document-audit.ok",
            async c => await c.Document!.AuditAsync(Releasable, null, DocumentResponseProfile.Summary),
            Check<ContextDocumentAuditResult>((audit, body) => SameCount(audit.Result.Parts, body["result"]!["parts"]!))),
        ["ctx-document-audit.empty-text"] = Ctx("ez-full", "ctx-document-audit.empty-text",
            async c => await c.Document!.AuditAsync("")),
        ["ctx-document-audit.guide-finding"] = Ctx("ez-full", "ctx-document-audit.guide-finding",
            async c => await c.Document!.AuditAsync(SensitiveParagraph, null, documentDate: "2026-12-05"),
            Check<ContextDocumentAuditResult>((audit, body) =>
            {
                var assessment = Assert.IsType<DocumentGuideAssessment>(audit.Result.GuideAssessment);
                var nomination = Assert.Single(assessment.Evaluation!.Nominations);
                var recorded = body["result"]!["guideAssessment"]!["evaluation"]!["nominations"]![0]!;
                Assert.Equal(recorded["findingId"]!.GetValue<string>(), nomination.FindingId);
                Assert.Equal(recorded["ruleName"]!.GetValue<string>(), nomination.RuleName);
                Assert.Equal(recorded["proposedRendered"]!.GetValue<string>(), nomination.ProposedRendered);
                Assert.Equal(recorded["passage"]!["start"]!.GetValue<int>(), nomination.Passage.Start);
                Assert.Equal(body["result"]!["guideAssessment"]!["guides"]!.AsArray().Count, assessment.Guides.Count);
                Assert.Equal(body["result"]!["guideAssessment"]!["guides"]![0]!["name"]!.GetValue<string>(), assessment.Guides[0].Name);
            })),
        ["ctx-document-audit.guide-finding-provenance"] = Ctx("ez-record", "ctx-document-audit.guide-finding-provenance",
            async c => await c.Document!.AuditAsync(RecordText, null, documentDate: "2026-12-05"),
            Check<ContextDocumentAuditResult>((audit, body) =>
            {
                var recorded = body["result"]!["guideAssessment"]!["determinedRequiredWhole"] ?? body["result"]!["guideAssessment"]!["projectedRequiredWhole"];
                var compiled = audit.Result.GuideAssessment!.DeterminedRequiredWhole ?? audit.Result.GuideAssessment.ProjectedRequiredWhole;
                Assert.NotNull(compiled);
                var surface = Assert.Single(compiled!.Surfaces);
                Assert.Equal(recorded!["surfaces"]![0]!["scope"]!.GetValue<string>(), surface.Scope);
                Assert.Equal(recorded["surfaces"]![0]!["rendered"]!.GetValue<string>(), surface.Rendered);
                Assert.Equal(recorded["basis"]![0]!["citation"]!.GetValue<string>(), Assert.Single(compiled.Basis).Citation);
            })),
        ["ctx-describe.record"] = Described("ez-record", "ctx-describe.record",
            async c => await c.DescribeContextAsync(),
            Check<ContextDescription>((description, body) =>
            {
                Assert.Equal(body["id"]!.GetValue<string>(), description.Id);
                Assert.Equal(body["guides"]![0]!["id"]!.GetValue<string>(), Assert.Single(description.Guides!).Id);
            })),
        ["ctx-document-decision.accepted"] = Ctx("ez-record", "ctx-document-decision.accepted",
            async c => await c.Document!.DecideAsync(
                RecordText,
                new GuideFindingDetermination(RecordedFindingId("ctx-document-decision.accepted"), GuideFindingDecision.Accepted) { Reason = "The handbook item covers this passage." },
                new GuideActor("reviewer-1", "A. Reviewer"),
                documentDate: "2026-12-05"),
            Check<ContextDocumentDecisionResult>((decision, body) =>
            {
                var recorded = body["result"]!;
                Assert.Equal(recorded["recorded"]!.GetValue<bool>(), decision.Result.Recorded);
                var record = decision.Result.Record;
                Assert.Equal(recorded["record"]!["decisionDigest"]!.GetValue<string>(), record.DecisionDigest);
                Assert.Equal(recorded["record"]!["decidedAt"]!.GetValue<string>(), record.DecidedAt);
                Assert.Equal("reviewer-1", record.Actor.Id);
                Assert.Equal(GuideFindingDecision.Accepted, record.Decision);
                Assert.Equal(recorded["record"]!["guide"]!["name"]!.GetValue<string>(), record.Guide.Name);
                Assert.Equal(recorded["record"]!["passageText"]!.GetValue<string>(), record.PassageText);
                Assert.Equal(recorded["record"]!["result"]!["rendered"]!.GetValue<string>(), record.Result!.Rendered);
                var surface = Assert.Single(record.Result.Surfaces);
                Assert.Equal(recorded["record"]!["result"]!["surfaces"]![0]!["scope"]!.GetValue<string>(), surface.Scope);
                Assert.Equal(recorded["record"]!["result"]!["surfaces"]![0]!["rendered"]!.GetValue<string>(), surface.Rendered);
                Assert.Equal(recorded["record"]!["result"]!["basis"]![0]!["citation"]!.GetValue<string>(), Assert.Single(record.Result.Basis).Citation);
                Assert.Equal(recorded["report"]!["parts"]!.AsArray().Count, decision.Result.Report.Parts.Count);
            })),
        ["ctx-document-decision.unknown-finding"] = Ctx("ez-full", "ctx-document-decision.unknown-finding",
            async c => await c.Document!.DecideAsync(
                SensitiveParagraph,
                new GuideFindingDetermination(RecordedFindingId("ctx-document-decision.unknown-finding"), GuideFindingDecision.Accepted),
                new GuideActor("reviewer-1", "A. Reviewer"))),

        // -- scheme resources -------------------------------------------------
        ["ctx-scheme-summary.ok"] = Ctx("ez-presets", "ctx-scheme-summary.ok",
            async c => await c.Scheme!.SummaryAsync(),
            Check<SchemeSummary>((summary, body) =>
            {
                Assert.Equal(body["id"]!.GetValue<string>(), summary.Id);
                Assert.Equal(body["defaultOutputFormat"]?.GetValue<string>(), summary.DefaultOutputFormat);
            })),
        ["ctx-scheme-concepts.ok"] = Ctx("ez-presets", "ctx-scheme-concepts.ok",
            async c => await c.Scheme!.ConceptsAsync(),
            Check<IReadOnlyList<ConceptView>>((concepts, body) => SameCount(concepts, body))),
        ["ctx-scheme-categories.ok"] = Ctx("ez-presets", "ctx-scheme-categories.ok",
            async c => await c.Scheme!.CategoriesAsync(),
            Check<IReadOnlyList<CategoryView>>((categories, body) => SameCount(categories, body))),
        ["ctx-scheme-formats.ok"] = Ctx("ez-presets", "ctx-scheme-formats.ok",
            async c => await c.Scheme!.FormatsAsync(),
            Check<IReadOnlyList<FormatView>>((formats, body) =>
                Assert.Equal(body.AsArray().Select(f => f!["id"]!.GetValue<string>()), formats.Select(f => f.Id)))),
        ["ctx-scheme-scopes.ok"] = Ctx("ez-presets", "ctx-scheme-scopes.ok",
            async c => await c.Scheme!.ScopesAsync(),
            Check<IReadOnlyList<SchemeScope>>((scopes, body) =>
                Assert.Equal(body.AsArray().Select(s => s!["id"]!.GetValue<string>()), scopes.Select(s => s.Id)))),
        ["ctx-scheme-label-presets.ok"] = Ctx("ez-presets", "ctx-scheme-label-presets.ok",
            async c => await c.Scheme!.LabelPresetsAsync(),
            Check<IReadOnlyList<LabelPresetView>>((presets, body) => SameCount(presets, body))),
        ["ctx-scheme-summary.layered"] = Ctx("ez-layered", "ctx-scheme-summary.layered",
            async c => await c.Scheme!.SummaryAsync(),
            Check<SchemeSummary>((summary, body) => Assert.Equal(body["id"]!.GetValue<string>(), summary.Id))),
        ["ctx-scheme-concepts.layered"] = Ctx("ez-layered", "ctx-scheme-concepts.layered",
            async c => await c.Scheme!.ConceptsAsync(),
            Check<IReadOnlyList<ConceptView>>((concepts, body) => SameCount(concepts, body))),
        ["ctx-scheme-categories.layered"] = Ctx("ez-layered", "ctx-scheme-categories.layered",
            async c => await c.Scheme!.CategoriesAsync(),
            Check<IReadOnlyList<CategoryView>>((categories, body) => SameCount(categories, body))),
        ["ctx-scheme-scopes.none"] = Ctx("ez-minimal", "ctx-scheme-scopes.none",
            async c => await c.Scheme!.ScopesAsync(),
            Check<IReadOnlyList<SchemeScope>>((scopes, body) =>
            {
                Assert.Empty(body.AsArray());
                Assert.Empty(scopes);
            })),
        ["ctx-scheme-summary.full"] = Ctx("ez-full", "ctx-scheme-summary.full",
            async c => await c.Scheme!.SummaryAsync(),
            Check<SchemeSummary>((summary, body) =>
            {
                Assert.Equal(body["id"]!.GetValue<string>(), summary.Id);
                Assert.Equal(body["defaultOutputFormat"]?.GetValue<string>(), summary.DefaultOutputFormat);
            })),
        ["ctx-scheme-concepts.full"] = Ctx("ez-full", "ctx-scheme-concepts.full",
            async c => await c.Scheme!.ConceptsAsync(),
            Check<IReadOnlyList<ConceptView>>((concepts, body) => SameCount(concepts, body))),
        ["ctx-scheme-categories.full"] = Ctx("ez-full", "ctx-scheme-categories.full",
            async c => await c.Scheme!.CategoriesAsync(),
            Check<IReadOnlyList<CategoryView>>((categories, body) => SameCount(categories, body))),
        ["ctx-scheme-formats.full"] = Ctx("ez-full", "ctx-scheme-formats.full",
            async c => await c.Scheme!.FormatsAsync(),
            Check<IReadOnlyList<FormatView>>((formats, body) =>
                Assert.Equal(body.AsArray().Select(f => f!["id"]!.GetValue<string>()), formats.Select(f => f.Id)))),
        ["ctx-scheme-scopes.full"] = Ctx("ez-full", "ctx-scheme-scopes.full",
            async c => await c.Scheme!.ScopesAsync(),
            Check<IReadOnlyList<SchemeScope>>((scopes, body) =>
                Assert.Equal(body.AsArray().Select(s => s!["id"]!.GetValue<string>()), scopes.Select(s => s.Id)))),
        ["ctx-scheme-label-presets.full"] = Ctx("ez-full", "ctx-scheme-label-presets.full",
            async c => await c.Scheme!.LabelPresetsAsync(),
            Check<IReadOnlyList<LabelPresetView>>((presets, body) => SameCount(presets, body))),
        ["ctx-scheme-describe-concept.ok"] = Ctx("ez-full", "ctx-scheme-describe-concept.ok",
            async c => await c.Scheme!.DescribeConceptAsync("OPEN", "level")),

        // -- reading and writing a marking -------------------------------------
        ["ctx-scheme-process.ok"] = Ctx("ez-full", "ctx-scheme-process.ok",
            async c => await c.Scheme!.ProcessAsync("OPEN"),
            Check<ContextSchemeProcessResult>((r, body) =>
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count))),
        ["ctx-scheme-process.empty"] = Ctx("ez-full", "ctx-scheme-process.empty",
            async c => await c.Scheme!.ProcessAsync("", outputFormat: "default"),
            Check<ContextSchemeProcessResult>((r, body) =>
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count))),
        ["ctx-scheme-process.outputs-and-options"] = Ctx("ez-full", "ctx-scheme-process.outputs-and-options",
            async c => await c.Scheme!.ProcessAsync("OPEN", outputs: new[] { "default" }, suggestFor: new[] { "level" }),
            Check<ContextSchemeProcessResult>((r, body) =>
            {
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count);
                Assert.Equal(body["result"]!["renders"]!["default"]!["rendered"]!.GetValue<string>(), r.Result.Renders["default"].Rendered);
                Assert.Equal(
                    body["result"]!["suggestionsFor"]!["level"]!["suggestions"]!.AsArray().Select(s => s!["conceptId"]!.GetValue<string>()),
                    r.Result.SuggestionsFor!["level"].Suggestions.Cast<ConceptSuggestion>().Select(s => s.ConceptId));
            })),
        ["ctx-scheme-process.whole-with-parts-judges-the-document"] = Ctx("ez-parts-scoped", "ctx-scheme-process.whole-with-parts-judges-the-document",
            async c => await c.Scheme!.ProcessAsync("SENSITIVE", document: new MarkingDocument { Parts = new[] { "SENSITIVE" } }), SameJudgment()),
        ["ctx-scheme-process.surface-states-its-own-scope"] = Ctx("ez-parts-scoped", "ctx-scheme-process.surface-states-its-own-scope",
            async c => await c.Scheme!.ProcessAsync("OPEN", scope: "banner", document: new MarkingDocument { Parts = new[] { "SENSITIVE" } }), SameJudgment()),
        ["ctx-scheme-process.surface-with-facts-of-another-scope"] = Ctx("ez-parts-scoped", "ctx-scheme-process.surface-with-facts-of-another-scope",
            async c => await c.Scheme!.ProcessAsync("SENSITIVE", scope: "banner", document: new MarkingDocument { Parts = new[] { "SENSITIVE" } },
                assertions: new[] { new Assertion(categoryId: "source", conceptId: "SOURCE_A", confidence: AssertionConfidence.Certain, source: "user") }),
            SameJudgment()),
        ["ctx-scheme-validate.assertions"] = Ctx("ez-full", "ctx-scheme-validate.assertions",
            async c => await c.Scheme!.ValidateAsync(new[] { Open }),
            Check<ContextSchemeValidateResult>((r, body) =>
            {
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count);
                Assert.Equal(body["result"]!["recognition"] is null, r.Result.Recognition is null);
            })),
        ["ctx-scheme-validate.refused"] = Ctx("ez-full", "ctx-scheme-validate.refused",
            async c => await c.Scheme!.ValidateAsync("OPEN / UNREADABLE"),
            Check<ContextSchemeValidateResult>((r, body) =>
            {
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count);
                Assert.All(r.Result.Assertions, fact => Assert.True(fact.Refused));
            })),
        ["ctx-scheme-explain.ok"] = Ctx("ez-full", "ctx-scheme-explain.ok",
            async c => await c.Scheme!.ExplainAsync("OPEN"),
            Check<ContextSchemeExplainResult>((r, body) =>
            {
                Assert.Equal(body["result"]!["rendered"]!.GetValue<string>(), r.Result.Rendered);
                Assert.Equal(body["result"]!["entries"]!.AsArray().Count, r.Result.Entries.Count);
            })),
        ["ctx-scheme-suggest-for-categories.ok"] = Ctx("ez-full", "ctx-scheme-suggest-for-categories.ok",
            async c => await c.Scheme!.SuggestForCategoriesAsync(new[] { Open }, new[] { "level" }),
            Check<ContextSchemeSuggestForCategoriesResult>((r, body) =>
                Assert.Equal(
                    body["result"]!["level"]!["suggestions"]!.AsArray().Select(s => s!["conceptId"]!.GetValue<string>()),
                    r.Result["level"].Suggestions.Cast<ConceptSuggestion>().Select(s => s.ConceptId)))),
        ["ctx-scheme-suggest-for-categories.empty-baseline"] = Ctx("ez-full", "ctx-scheme-suggest-for-categories.empty-baseline",
            async c => await c.Scheme!.SuggestForCategoriesAsync(Array.Empty<Assertion>(), new[] { "level" })),
        ["ctx-scheme-validate.ok"] = Ctx("ez-full", "ctx-scheme-validate.ok",
            async c => await c.Scheme!.ValidateAsync("OPEN"),
            Check<ContextSchemeValidateResult>((r, body) =>
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count))),
        ["ctx-scheme-validate.part-role-without-parts"] = Ctx("ez-full", "ctx-scheme-validate.part-role-without-parts",
            async c => await c.Scheme!.ValidateAsync("OPEN", role: ProcessingRole.Part)),
        ["ctx-scheme-validate.part-of-without-parts"] = Ctx("ez-full", "ctx-scheme-validate.part-of-without-parts",
            async c => await c.Scheme!.ValidateAsync("OPEN", document: new MarkingDocument { Whole = new MarkingInput { Marking = "OPEN" } })),
        ["ctx-scheme-apply-preset.ok"] = Ctx("ez-presets", "ctx-scheme-apply-preset.ok",
            async c => await c.Scheme!.ApplyPresetAsync("sensitive-preset"),
            Check<ContextSchemeValidateResult>((r, body) =>
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count))),
        ["ctx-scheme-apply-preset.unknown"] = Ctx("ez-presets", "ctx-scheme-apply-preset.unknown",
            async c => await c.Scheme!.ApplyPresetAsync("no-such-preset")),
        ["ctx-scheme-scan.ok"] = Ctx("ez-full", "ctx-scheme-scan.ok",
            async c => await c.Scheme!.ScanAsync("OPEN document for review"),
            Check<ContextSchemeScanResult>((r, body) =>
            {
                SameCount(r.Result.Results, body["result"]!["results"]!);
                Assert.Equal(body["result"]!["limits"]!["status"]!.GetValue<string>(), r.Result.Limits.Status.ToString());
            })),
        ["ctx-scheme-scan.unmarked-no-parts"] = Ctx("ez-full", "ctx-scheme-scan.unmarked-no-parts",
            async c => await c.Scheme!.ScanAsync(LoosePair, document: new ScanDocumentMarkings { Whole = new MarkingInput { Marking = "OPEN" }, Parts = new[] { "(OPEN)" } }), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-always"] = Ctx("ez-parts-always", "ctx-scheme-scan.unmarked-always",
            async c => await c.Scheme!.ScanAsync(MarkedThenLoose), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-never"] = Ctx("ez-parts-never", "ctx-scheme-scan.unmarked-never",
            async c => await c.Scheme!.ScanAsync(MarkedThenLoose, document: new ScanDocumentMarkings { Whole = new MarkingInput { Marking = "OPEN" } }), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-whole-absent"] = Ctx("ez-parts-whole", "ctx-scheme-scan.unmarked-whole-absent",
            async c => await c.Scheme!.ScanAsync(LoosePair), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-whole-outside"] = Ctx("ez-parts-whole", "ctx-scheme-scan.unmarked-whole-outside",
            async c => await c.Scheme!.ScanAsync(LoosePair, document: new ScanDocumentMarkings { Whole = new MarkingInput { Marking = "OPEN" } }), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-whole-unreadable"] = Ctx("ez-parts-whole", "ctx-scheme-scan.unmarked-whole-unreadable",
            async c => await c.Scheme!.ScanAsync(LoosePair, document: new ScanDocumentMarkings { Whole = new MarkingInput { Marking = "NOT A MARKING" } }), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-part-absent"] = Ctx("ez-parts-part", "ctx-scheme-scan.unmarked-part-absent",
            async c => await c.Scheme!.ScanAsync(LoosePair), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-part-outside"] = Ctx("ez-parts-part", "ctx-scheme-scan.unmarked-part-outside",
            async c => await c.Scheme!.ScanAsync(LoosePair, document: new ScanDocumentMarkings { Parts = new[] { "(OPEN)" } }), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-condition-holds"] = Ctx("ez-parts-ranked", "ctx-scheme-scan.unmarked-condition-holds",
            async c => await c.Scheme!.ScanAsync(LoosePair, document: new ScanDocumentMarkings { Whole = new MarkingInput { Marking = "SENSITIVE" } }), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-condition-fails"] = Ctx("ez-parts-ranked", "ctx-scheme-scan.unmarked-condition-fails",
            async c => await c.Scheme!.ScanAsync(LoosePair, document: new ScanDocumentMarkings { Whole = new MarkingInput { Marking = "OPEN" } }), SameUnmarked()),
        ["ctx-scheme-scan.unmarked-limit"] = Ctx("ez-parts-always", "ctx-scheme-scan.unmarked-limit",
            async c => await c.Scheme!.ScanAsync(RecordedText("ctx-scheme-scan.unmarked-limit")), SameUnmarked()),
        ["ctx-scheme-aggregate.ok"] = Ctx("ez-full", "ctx-scheme-aggregate.ok",
            async c => await c.Scheme!.AggregateAsync(new[] { "OPEN", "SENSITIVE" }),
            Check<ContextSchemeAggregateResult>((r, body) =>
            {
                Assert.Equal(body["result"]!["valid"]!.GetValue<bool>(), r.Result.Valid);
                Assert.Equal(body["result"]!["rendered"]!.GetValue<string>(), r.Result.Rendered);
            })),
        ["ctx-scheme-aggregate.assertion-sets"] = Ctx("ez-full", "ctx-scheme-aggregate.assertion-sets",
            async c => await c.Scheme!.AggregateAssertionsAsync(new[] { new[] { Open }, new[] { Sensitive } }),
            Check<ContextSchemeAggregateResult>((r, body) =>
            {
                Assert.Equal(body["result"]!["rendered"]!.GetValue<string>(), r.Result.Rendered);
                Assert.Equal(body["result"]!["assertions"]![0]!["conceptId"]!.GetValue<string>(), Assert.Single(r.Result.Assertions).ConceptId);
            })),

        // -- marking in a scheme the Context holds beside its primary ---------
        ["ctx-scheme-process.selected-scheme"] = Ctx("ez-crosswalk", "ctx-scheme-process.selected-scheme",
            async c => await c.Schemes!.Get("ez-gated").ProcessAsync("SENSITIVE / EXPORT"),
            Check<ContextSchemeProcessResult>((r, body) =>
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count))),
        ["ctx-scheme-validate.selected-scheme"] = Ctx("ez-crosswalk", "ctx-scheme-validate.selected-scheme",
            async c => await c.Schemes!.Get("ez-gated").ValidateAsync("SENSITIVE / EXPORT"),
            Check<ContextSchemeValidateResult>((r, body) =>
                SameMarking(body["result"]!, r.Result.Valid, r.Result.InputWasValid, r.Result.Rendered, r.Result.Assertions.Count))),
        ["ctx-scheme-aggregate.selected-scheme"] = Ctx("ez-crosswalk", "ctx-scheme-aggregate.selected-scheme",
            async c => await c.Schemes!.Get("ez-gated").AggregateAsync(new[] { "OPEN / EXPORT", "SENSITIVE" }),
            Check<ContextSchemeAggregateResult>((r, body) =>
            {
                Assert.Equal(body["result"]!["valid"]!.GetValue<bool>(), r.Result.Valid);
                Assert.Equal(body["result"]!["rendered"]!.GetValue<string>(), r.Result.Rendered);
                Assert.Equal(
                    body["result"]!["assertions"]!.AsArray().Select(a => a!["conceptId"]!.GetValue<string>()),
                    r.Result.Assertions.Select(a => a.ConceptId));
            })),
        ["ctx-scheme-process.unknown-scheme"] = Ctx("ez-crosswalk", "ctx-scheme-process.unknown-scheme",
            async c => await c.Schemes!.Get("no-such-scheme").ProcessAsync("OPEN")),
        ["ctx-scheme-render.ok"] = Ctx("ez-full", "ctx-scheme-render.ok",
            async c => await c.Scheme!.RenderAsync(new[] { Open })),
        ["ctx-scheme-render.empty"] = Ctx("ez-full", "ctx-scheme-render.empty",
            async c => await c.Scheme!.RenderAsync(Array.Empty<Assertion>(), outputFormat: "default")),
        ["ctx-scheme-diff.ok"] = Ctx("ez-full", "ctx-scheme-diff.ok",
            async c => await c.Scheme!.DiffAsync("OPEN", "SENSITIVE")),
        ["ctx-scheme-view.ok"] = Ctx("ez-full", "ctx-scheme-view.ok",
            async c => await c.Scheme!.ViewAsync(),
            Check<ContextSchemeViewResult>((view, body) => Assert.Equal(
                body["result"]!["categories"]![0]!["items"]!.AsArray().Select(item => item!["id"]!.GetValue<string>()),
                view.Result.Categories[0].Items.Select(item => item.Id)))),
        ["ctx-scheme-view.marked"] = Ctx("ez-marked", "ctx-scheme-view.marked",
            async c => await c.Scheme!.ViewAsync(),
            Check<ContextSchemeViewResult>((view, body) =>
                Assert.Equal(body["result"]!["marking"]!.GetValue<string>(), view.Result.Marking))),
        ["ctx-scheme-notices.ok"] = Ctx("ez-full", "ctx-scheme-notices.ok",
            async c => await c.Scheme!.NoticesAsync(new[] { Open })),
        ["ctx-scheme-suggest.ok"] = Ctx("ez-full", "ctx-scheme-suggest.ok",
            async c => await c.Scheme!.SuggestAsync(""),
            Check<ContextSchemeSuggestResult>((r, body) =>
                Assert.Equal(
                    body["result"]!["suggestions"]!.AsArray().Select(s => s!["conceptId"]!.GetValue<string>()),
                    r.Result.Suggestions.Cast<ConceptSuggestion>().Select(s => s.ConceptId)))),
        ["ctx-scheme-suggest.requirement-hint"] = Ctx("ez-gated", "ctx-scheme-suggest.requirement-hint",
            async c => await c.Scheme!.SuggestAsync("", filter: "export"),
            Check<ContextSchemeSuggestResult>((r, body) =>
            {
                var option = Assert.IsType<ConceptSuggestion>(Assert.Single(r.Result.Suggestions));
                var expected = body["result"]!["suggestions"]![0]!["requires"]![0]!;
                Assert.Equal(new SuggestionRequirement(expected["conceptId"]!.GetValue<string>(),
                    expected["display"]!.GetValue<string>()), Assert.Single(option.Requires!));
            })),
        ["ctx-scheme-suggest.gated-hidden"] = Ctx("ez-gated", "ctx-scheme-suggest.gated-hidden",
            async c => await c.Scheme!.SuggestAsync("OPEN", filter: "export")),
        ["ctx-scheme-suggest.gated-included"] = Ctx("ez-gated", "ctx-scheme-suggest.gated-included",
            async c => await c.Scheme!.SuggestAsync("OPEN", filter: "export", includeGated: true)),
        ["ctx-scheme-check-coverage.ok"] = Ctx("ez-full", "ctx-scheme-check-coverage.ok",
            async c => await c.Scheme!.CheckCoverageAsync("SENSITIVE", new[] { "OPEN" })),
        ["ctx-scheme-check-coverage.excess"] = Ctx("ez-share", "ctx-scheme-check-coverage.excess",
            async c => await c.Scheme!.CheckCoverageAsync("OPEN//ALPHA/BRAVO/CHARLIE", new[] { "OPEN//ALPHA/BRAVO", "OPEN//BRAVO/CHARLIE" })),
        ["ctx-scheme-check-coverage.pipeline"] = Ctx("ez-release", "ctx-scheme-check-coverage.pipeline",
            async c => await c.Scheme!.CheckCoverageAsync("OPEN//SHARED ALPHA, CHARLIE", new[] { "OPEN//SHARED ALPHA, BRAVO" })),
        ["ctx-scheme-check-coverage.pipeline-narrowed"] = Ctx("ez-controls", "ctx-scheme-check-coverage.pipeline-narrowed",
            async c => await c.Scheme!.CheckCoverageAsync("OPEN//SHARED ALPHA, BRAVO//VIEW ALPHA, BRAVO", new[] { "OPEN//VIEW ALPHA, BRAVO" })),

        // -- access -------------------------------------------------------------
        ["ctx-access-check.marking"] = Ctx("ez-full", "ctx-access-check.marking",
            async c => await c.Access!.CheckAsync("OPEN", Clearance, RecordedEnvironment("ctx-access-check.marking")),
            Check<ContextAccessDecisionResult>((r, body) => Assert.Equal(body["result"]!["granted"]!.GetValue<bool>(), r.Result.Granted))),
        ["ctx-access-check.assertions"] = Ctx("ez-full", "ctx-access-check.assertions",
            async c => await c.Access!.CheckAsync(new[] { Open }, Clearance, RecordedEnvironment("ctx-access-check.assertions")),
            Check<ContextAccessDecisionResult>((r, body) => Assert.Equal(body["result"]!["granted"]!.GetValue<bool>(), r.Result.Granted))),
        ["ctx-access-check.refused-assertions"] = Ctx("ez-full", "ctx-access-check.refused-assertions",
            async c => await c.Access!.CheckAsync(
                new[] { new Assertion(categoryId: "level", conceptId: "OPEN", confidence: AssertionConfidence.Certain, source: "parse") { Refused = true } },
                Clearance, RecordedEnvironment("ctx-access-check.refused-assertions"))),
        ["ctx-access-check.two-attributes"] = Ctx("ez-full", "ctx-access-check.two-attributes",
            async c => await c.Access!.CheckAsync("OPEN", """{"clearance":"OPEN","organization":"records"}""", RecordedEnvironment("ctx-access-check.two-attributes")),
            Check<ContextAccessDecisionResult>((r, body) => Assert.Equal(body["result"]!["granted"]!.GetValue<bool>(), r.Result.Granted))),
        ["ctx-access-describe-requirements.ok"] = Ctx("ez-full", "ctx-access-describe-requirements.ok",
            async c => await c.Access!.DescribeRequirementsAsync("OPEN")),
        ["ctx-access-rules.ok"] = Ctx("ez-full", "ctx-access-rules.ok",
            async c => await c.Access!.RulesAsync()),
        ["ctx-access-rules.marked"] = Ctx("ez-marked", "ctx-access-rules.marked",
            async c => await c.Access!.MarkingAsync(),
            Check<string?>((marking, body) => Assert.Equal(body["marking"]!.GetValue<string>(), marking))),
        ["ctx-access-rules.no-policy"] = Ctx("ez-minimal", "ctx-access-rules.no-policy",
            async c => await c.Access!.RulesAsync()),

        // -- guides -------------------------------------------------------------
        ["ctx-guide-scan.ok"] = Ctx("ez-full", "ctx-guide-scan.ok",
            async c => await c.Guide!.ScanAsync("This paragraph is confidential.")),
        ["ctx-guide-evaluate.ok"] = Ctx("ez-full", "ctx-guide-evaluate.ok",
            async c => await c.Guide!.EvaluateAsync(new[] { new GuideSelection("ez-test", new[] { "rule-sensitive" }) })),
        ["ctx-guide-evaluate.selections"] = Ctx("ez-full", "ctx-guide-evaluate.selections",
            async c => await c.Guide!.EvaluateAsync(new[] { new GuideSelection("ez-test", Array.Empty<string>()) })),
        ["ctx-guide-view.by-id"] = Ctx("ez-full", "ctx-guide-view.by-id",
            async c => await c.Guide!.ViewAsync("ez-test")),
        ["ctx-guide-view.unknown-guide"] = Ctx("ez-full", "ctx-guide-view.unknown-guide",
            async c => await c.Guide!.ViewAsync("no-such-guide")),
        ["ctx-guide-view.blank-guide"] = Ctx("ez-full", "ctx-guide-view.blank-guide",
            async c => await c.Guide!.ViewAsync("")),
        ["ctx-guide-view.ok"] = Ctx("ez-full", "ctx-guide-view.ok",
            async c => await c.Guide!.ViewAsync(),
            Check<ContextGuideViewResult>((view, body) =>
            {
                var recorded = body["result"]!["uncategorized"]![0]!;
                var rule = Assert.Single(view.Result.Uncategorized);
                Assert.Equal((recorded["rule"]!["ruleId"]!.GetValue<string>(), recorded["outcomeText"]!.GetValue<string>()), (rule.Rule.RuleId, rule.OutcomeText));
            })),
        ["ctx-guide-view.marked"] = Ctx("ez-marked", "ctx-guide-view.marked",
            async c => await c.Guide!.ViewAsync(),
            Check<ContextGuideViewResult>((view, body) =>
                Assert.Equal(body["result"]!["marking"]!.GetValue<string>(), view.Result.Marking))),

        // -- crosswalks ---------------------------------------------------------
        ["ctx-crosswalk-translate.marking"] = Ctx("ez-full", "ctx-crosswalk-translate.marking",
            async c => await c.Crosswalk!.TranslateAsync("ez-test-to-ez-gated", "OPEN")),
        ["ctx-crosswalk-describe.ok"] = Ctx("ez-crosswalk", "ctx-crosswalk-describe.ok",
            async c => await c.Crosswalk!.DescribeAsync()),
        ["ctx-crosswalk-describe.marked"] = Ctx("ez-marked", "ctx-crosswalk-describe.marked",
            async c => await c.Crosswalk!.DescribeAsync(),
            Check<IReadOnlyList<ContextCrosswalkDescriptor>>((crosswalks, body) =>
                Assert.Equal(body["crosswalks"]![0]!["marking"]!.GetValue<string>(), Assert.Single(crosswalks).Marking))),
        ["ctx-crosswalk-translate.not-selected"] = Ctx("ez-marked", "ctx-crosswalk-translate.not-selected",
            async c => await c.Crosswalk!.TranslateAsync("ez-gated-to-ez-test", "SENSITIVE / EXPORT"),
            Check<ContextCrosswalkTranslationResult>((r, body) =>
            {
                var outcomes = Assert.IsType<CrosswalkCompletedTranslationResult>(r.Result).Outcomes;
                var lost = Assert.Single(outcomes, o => o.Disposition == "not-selected");
                Assert.Equal("handling:open-export", lost.MappingId);
                Assert.Empty(lost.Targets);
                Assert.DoesNotContain(outcomes, o => o.Disposition == "omit");
            })),
        ["ctx-crosswalk-translate.translated"] = Ctx("ez-crosswalk", "ctx-crosswalk-translate.translated",
            async c => await c.Crosswalk!.TranslateAsync("ez-test-to-ez-gated", "OPEN"),
            Check<ContextCrosswalkTranslationResult>((r, body) =>
            {
                var complete = Assert.IsType<CrosswalkCompletedTranslationResult>(r.Result);
                Assert.Equal(CrosswalkCompletedTranslationStatus.Complete, complete.Status);
                Assert.Equal(body["result"]!["target"]!["rendered"]!.GetValue<string>(), complete.Target.Rendered);
            })),
        ["ctx-crosswalk-translate.forbidden"] = Ctx("ez-crosswalk", "ctx-crosswalk-translate.forbidden",
            async c => await c.Crosswalk!.TranslateAsync("ez-test-to-ez-gated", "SENSITIVE"),
            Check<ContextCrosswalkTranslationResult>((r, body) =>
            {
                var forbidden = Assert.IsType<CrosswalkForbiddenTranslationResult>(r.Result);
                Assert.Equal("forbidden", forbidden.Status);
                Assert.Equal(body["result"]!["forbiddenBy"]![0]!["mappingId"]!.GetValue<string>(), Assert.IsType<CrosswalkMappingForbidMatch>(forbidden.ForbiddenBy[0]).MappingId);
            })),
        ["ctx-crosswalk-translate.assertions"] = Ctx("ez-full", "ctx-crosswalk-translate.assertions",
            async c => await c.Crosswalk!.TranslateAsync("ez-test-to-ez-gated", new[] { Open })),

        ["ctx-scheme-process.undeclared-format"] = Ctx("ez-full", "ctx-scheme-process.undeclared-format",
            async c => await c.Scheme!.ProcessAsync("OPEN", outputFormat: "nope")),
        ["ctx-scheme-suggest.facts"] = Ctx("ez-full", "ctx-scheme-suggest.facts",
            async c => await c.Scheme!.SuggestAsync(new[] { Open })),
        ["ctx-scheme-describe-concept.unknown-concept"] = Ctx("ez-full", "ctx-scheme-describe-concept.unknown-concept",
            async c => await c.Scheme!.DescribeConceptAsync("NOPE", "level")),
        ["ctx-scheme-describe-concept.work-limit"] = Ctx("ez-full", "ctx-scheme-describe-concept.work-limit",
            async c => await c.Scheme!.DescribeConceptAsync(new string('A', 16385), "level")),

        // -- refusals -------------------------------------------------------------
        ["denial.authenticated-no-credential"] = Ctx("ez-full", "denial.authenticated-no-credential",
            async c => await c.Scheme!.ProcessAsync("OPEN"), credentials: Anonymous),
        ["denial.authenticated-bad-credential"] = Ctx("ez-full", "denial.authenticated-bad-credential",
            async c => await c.Scheme!.ProcessAsync("OPEN"), credentials: Bearer),
        ["denial.context-without-carrier"] = Ctx("ez-full", "denial.context-without-carrier",
            async c => await c.Scheme!.ProcessAsync("OPEN"), credentials: Anonymous),
        ["denial.ctx-scheme-without-carrier"] = Ctx("ez-full", "denial.ctx-scheme-without-carrier",
            async c => await c.Scheme!.ConceptsAsync(), credentials: Anonymous),
    };

    // The reviewed reasons a recorded case is sent through the private transport.
    private const string NoReadyCall = "getReady has no public call; SpecOperationCoverageTests records why.";
    private const string UnformableRequest = "The public request types cannot form this body: both or neither source, an input format beside structured facts, an undeclared field, or a missing input.";
    private const string UndeclaredQuery = "The public calls never send a query parameter their operation does not declare.";
    private const string NoSuchRoute = "The route or method is one the contract does not serve, so no public call sends it.";
    private const string TransportRevalidation = "The client never sends If-None-Match and never sees a 304; revalidation belongs to an HTTP cache beneath it, so the request goes out on the transport.";

    // The finite malformed-request and absent-route seams, each with its reason.
    private static readonly IReadOnlyDictionary<string, Driver> PrivateDrivers = new Dictionary<string, Driver>(StringComparer.Ordinal)
    {
        ["ready.ok"] = Raw("ready.ok", NoReadyCall, Anonymous),
        ["ctx-scheme-validate.both-sources"] = Raw("ctx-scheme-validate.both-sources", UnformableRequest),
        ["ctx-scheme-validate.no-source"] = Raw("ctx-scheme-validate.no-source", UnformableRequest),
        ["ctx-crosswalk-translate.both-sources"] = Raw("ctx-crosswalk-translate.both-sources", UnformableRequest),
        ["ctx-crosswalk-translate.no-source"] = Raw("ctx-crosswalk-translate.no-source", UnformableRequest),
        ["route-miss.route-not-found"] = Raw("route-miss.route-not-found", NoSuchRoute, Anonymous),
        ["route-miss.ctx-operation-not-found"] = Raw("route-miss.ctx-operation-not-found", NoSuchRoute),
        ["method-guard.allow-header"] = Raw("method-guard.allow-header", NoSuchRoute),
        ["ctx-scheme-aggregate.input-format-with-sets"] = Raw("ctx-scheme-aggregate.input-format-with-sets", UnformableRequest),
        ["ctx-scheme-suggest.both-sources"] = Raw("ctx-scheme-suggest.both-sources", UnformableRequest),
        ["ctx-scheme-suggest.no-source"] = Raw("ctx-scheme-suggest.no-source", UnformableRequest),
        ["ctx-scheme-suggest.input-format-with-facts"] = Raw("ctx-scheme-suggest.input-format-with-facts", UnformableRequest),
        ["ctx-scheme-process.undeclared-request-field-unknownField"] = Raw("ctx-scheme-process.undeclared-request-field-unknownField", UnformableRequest),
        ["ctx-scheme-validate.undeclared-field"] = Raw("ctx-scheme-validate.undeclared-field", UnformableRequest),
        ["ctx-scheme-explain.undeclared-field"] = Raw("ctx-scheme-explain.undeclared-field", UnformableRequest),
        ["ctx-scheme-aggregate.undeclared-field"] = Raw("ctx-scheme-aggregate.undeclared-field", UnformableRequest),
        ["ctx-scheme-suggest.undeclared-field"] = Raw("ctx-scheme-suggest.undeclared-field", UnformableRequest),
        ["ctx-scheme-suggest-for-categories.undeclared-field"] = Raw("ctx-scheme-suggest-for-categories.undeclared-field", UnformableRequest),
        ["ctx-scheme-render.undeclared-field"] = Raw("ctx-scheme-render.undeclared-field", UnformableRequest),
        ["ctx-scheme-scan.undeclared-field"] = Raw("ctx-scheme-scan.undeclared-field", UnformableRequest),
        ["ctx-document-audit.undeclared-guide-field"] = Raw("ctx-document-audit.undeclared-guide-field", UnformableRequest),
        ["ctx-scheme-process.missing-input"] = Raw("ctx-scheme-process.missing-input", UnformableRequest),
        ["ctx-scheme-label-presets.undeclared-query-parameter"] = Raw("ctx-scheme-label-presets.undeclared-query-parameter", UndeclaredQuery),
        ["ctx-scheme-process.undeclared-query-parameter"] = Raw("ctx-scheme-process.undeclared-query-parameter", UndeclaredQuery),
        ["health.undeclared-query-parameter"] = Raw("health.undeclared-query-parameter", UndeclaredQuery, Anonymous),
        ["ctx-scheme-summary.not-modified"] = Transport("ctx-scheme-summary.not-modified", TransportRevalidation),
    };

    // Sends the recorded request, its headers included, on the HttpClient the
    // client was built over, which is where an HTTP cache would sit.
    private static Driver Transport(string id, string seam) =>
        new(null, new[] { id }, Carrier, async client =>
        {
            var recorded = WireCorpus.Vendored.ById[id];
            var field = typeof(EzClassifyClient).GetField("_http", BindingFlags.Instance | BindingFlags.NonPublic);
            var http = Assert.IsType<HttpClient>(field?.GetValue(client));
            using var request = new HttpRequestMessage(new HttpMethod(recorded.Method), recorded.Target.TrimStart('/'));
            request.Headers.TryAddWithoutValidation("x-ezclassify-context-token", "fixture-context-carrier");
            foreach (var (name, value) in recorded.RequestHeaders) request.Headers.TryAddWithoutValidation(name, value);
            using var response = await http.SendAsync(request);
            return (int)response.StatusCode;
        }, (status, _) => Assert.Equal(WireCorpus.Vendored.ById[id].Status, status), Seam: seam);

    private static Driver Raw(string id, string seam, RestClientCredentials? credentials = null) =>
        new(null, new[] { id }, credentials ?? Carrier, async client =>
        {
            var recorded = WireCorpus.Vendored.ById[id];
            var send = typeof(EzClassifyClient).GetMethod("SendCoreAsync", BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.NotNull(send);
            object? body = recorded.HasRequestBody ? recorded.RequestBody : null;
            if (recorded.HasRequestBody && recorded.RequestBody is null) body = JsonSerializer.SerializeToElement<object?>(null);
            var response = await Assert.IsAssignableFrom<Task<string>>(send.Invoke(client, new object?[]
            {
                new HttpMethod(recorded.Method), recorded.Target.TrimStart('/'), body, CancellationToken.None, null,
            }));
            return JsonNode.Parse(response);
        }, null, Seam: seam);

    private static IReadOnlyDictionary<string, Driver> AllDrivers => Drivers.Concat(PrivateDrivers).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal);

    /// <summary>Every driver, by name.</summary>
    public static TheoryData<string> DriverNames()
    {
        var names = new TheoryData<string>();
        foreach (var name in AllDrivers.Keys) names.Add(name);
        return names;
    }

    [Fact]
    public void EveryRecordedCaseIsDrivenOrSkipped()
    {
        var claimed = new HashSet<string>(AllDrivers.Values.SelectMany(d => d.Cases), StringComparer.Ordinal);
        var unaccounted = WireCorpus.Vendored.Cases.Select(c => c.Id).Where(id => !claimed.Contains(id)).ToList();
        Assert.True(unaccounted.Count == 0,
            "These recorded exchanges have no maintained driver: " + string.Join(", ", unaccounted));
    }

    [Fact]
    public void DriversAndSkipsNameOnlyRecordedCases()
    {
        var unknown = AllDrivers.Values.SelectMany(d => d.Cases)
            .Where(id => !WireCorpus.Vendored.ById.ContainsKey(id)).ToList();
        Assert.True(unknown.Count == 0, "No recorded case has these ids: " + string.Join(", ", unknown));
    }

    [Fact]
    public void EachCaseIsClaimedOnce()
    {
        var duplicated = AllDrivers.Values.SelectMany(d => d.Cases)
            .GroupBy(id => id, StringComparer.Ordinal).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
        Assert.True(duplicated.Count == 0, "Claimed more than once: " + string.Join(", ", duplicated));
    }

    [Theory]
    [MemberData(nameof(DriverNames))]
    public async Task RecordedExchangeReplaysThroughThePublicClient(string name)
    {
        await ReplayAsync(name, socket: false);
    }

    [Theory]
    [MemberData(nameof(DriverNames))]
    public async Task RecordedExchangeReplaysOverActualHTTP(string name)
    {
        await ReplayAsync(name, socket: true);
    }

    private static async Task<(WireReplayHandler Handler, WireObservationHandler Observer, object? Value, Exception? Error)> ExecuteAsync(
        Driver driver, WireCorpus corpus, bool socket)
    {
        var handler = new WireReplayHandler(
            corpus, driver.Cases, driver.Context is null ? null : (driver.Context, Version), driver.Requests);
        await using var server = socket ? WireLoopbackServer.Start(handler) : null;
        var observer = new WireObservationHandler(socket ? new HttpClientHandler() : handler);
        using var http = new HttpClient(observer) { BaseAddress = new Uri(server?.Url ?? "http://replay.invalid/") };
        http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        // Raw root requests use an explicitly configured carrier only when the recording requires it.
        if (driver.Private && driver.Credentials.ContextToken is null && corpus.ById[driver.Cases[0]].Credential == "context-token")
            http.DefaultRequestHeaders.Add("x-ezclassify-context-token", "fixture-context-carrier");

        object? value = null;
        Exception? error = null;
        try
        {
            using var client = driver.Context is null
                ? new EzClassifyClient(http, driver.Credentials)
                : await EzClassifyClient.ConnectAsync(http, driver.Context, Version, driver.Credentials);
            value = await driver.Run(client);
        }
        catch (Exception caught)
        {
            error = caught;
        }
        return (handler, observer, value, error);
    }

    /// <summary>The drivers whose recorded answer is a success the public call decodes, by name.</summary>
    internal static IReadOnlyList<string> SuccessDriverNames() =>
        Drivers.Where(d => !d.Value.Private && WireCorpus.Vendored.ById[d.Value.Cases[0]].Status is >= 200 and < 300)
            .Select(d => d.Key).ToList();

    /// <summary>Every recorded case a public call sends, as the replays here prove.</summary>
    internal static IEnumerable<WireCase> PublicCases() =>
        Drivers.Values.Where(d => !d.Private).SelectMany(d => d.Cases).Select(id => WireCorpus.Vendored.ById[id]);

    /// <summary>The recorded case a driver replays.</summary>
    internal static WireCase CaseOf(string name) => WireCorpus.Vendored.ById[Drivers[name].Cases[0]];

    /// <summary>Run the named driver's public call against <paramref name="corpus"/> and return what it threw.</summary>
    internal static async Task<Exception?> RunAgainstAsync(string name, WireCorpus corpus)
    {
        var (_, observer, _, error) = await ExecuteAsync(Drivers[name], corpus, socket: false);
        observer.Dispose();
        return error;
    }

    private static async Task ReplayAsync(string name, bool socket)
    {
        var driver = AllDrivers[name];
        var (handler, observer, value, error) = await ExecuteAsync(driver, WireCorpus.Vendored, socket);
        using var _ = observer;

        Assert.True(handler.Misses.Count == 0,
            $"{name}: the client sent a request no expected case recorded:\n{string.Join("\n", handler.Misses)}");
        Assert.True(handler.HeaderProblems.Count == 0, $"{name}: {string.Join("\n", handler.HeaderProblems)}");
        Assert.True(handler.Unemitted.Count == 0,
            $"{name}: the client never sent the request recorded by {string.Join(", ", handler.Unemitted)}");

        var recorded = WireCorpus.Vendored.ById[driver.Cases[0]];
        var received = observer.Responses.Last();
        VerifyReceived(recorded, received);

        if (recorded.Status >= 400)
        {
            var refusal = Assert.IsType<EzClassifyClientException>(error);
            Assert.Equal(recorded.Status, refusal.StatusCode);
            if (recorded.ResponseBody?["code"] is JsonValue code)
                Assert.Equal(code.GetValue<string>(), refusal.Code);
            Assert.Equal(recorded.ResponseBody?["detail"]?["reason"]?.GetValue<string>(), refusal.Detail?.Reason);
            Assert.Equal(recorded.ResponseBody?["detail"]?["field"]?.GetValue<string>(), refusal.Detail?.Field);
            Assert.Equal(recorded.ResponseBody?["detail"]?["resource"]?["id"]?.GetValue<string>(), refusal.Detail?.Resource?.Id);
            if (refusal.Code == "NOT_FOUND")
                Assert.Equal(EzClassifyClientErrorKind.NotFound, refusal.Kind);
            if (refusal.Code == "WORK_LIMIT")
            {
                Assert.Equal(EzClassifyClientErrorKind.WorkLimit, refusal.Kind);
                Assert.Equal(refusal.WorkLimit?.ToWire(), refusal.Detail?.Limit);
            }
            Assert.Equal(Replayer.StableJson(recorded.ResponseBody), Replayer.StableJson(JsonNode.Parse(Assert.IsType<string>(refusal.ResponseBody))));
            return;
        }

        Assert.True(error is null, $"{name}: the client could not read the recorded answer: {error}");
        if (value?.GetType().GetProperty("Resolution")?.GetValue(value) is ContextResolution resolution)
            Assert.Equal(recorded.ResponseBody!["resolution"]!["contextId"]!.GetValue<string>(), resolution.ContextId);
        driver.Verify?.Invoke(value, recorded.ResponseBody);
        if (!driver.Private) AssertNothingSharedIsMutable(name, value);
    }

    // A result may be handed to several callers, so a caller changing its copy
    // must not be able to change anyone else's. Mutating every reachable
    // collection through the interfaces it is typed as must leave the result
    // exactly as it was decoded.
    private static void AssertNothingSharedIsMutable(string name, object? value)
    {
        if (value is null or string || value.GetType().IsPrimitive) return;
        var before = CachePlanMutator.Snapshot(value);
        CachePlanMutator.Mutate(value);
        Assert.True(before == CachePlanMutator.Snapshot(value), $"{name}: a collection in the decoded result accepted a change");
    }
    internal static void VerifyReceived(WireCase recorded, WireObservedResponse received)
    {
        Assert.Equal(recorded.Status, received.Status);
        if (recorded.ResponseText.Length == 0) Assert.Equal("", received.Body);
        else Assert.Equal(Replayer.StableJson(recorded.ResponseBody), Replayer.StableJson(JsonNode.Parse(received.Body)));
        foreach (var (header, expected) in recorded.ResponseHeaders)
            Assert.Equal(expected, received.Headers[header]);
    }

}
