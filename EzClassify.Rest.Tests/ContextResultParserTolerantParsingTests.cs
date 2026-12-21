using System.Linq;
using System.Text.Json;
using Xunit;

namespace EzClassify.Tests;

public class ContextResultParserTolerantParsingTests
{
    [Fact]
    public void SchemeView_ReadsItsVocabularyOverrides()
    {
        var view = ResultParser.Parse(WireReader.ReadSchemeStructuralView, """
          {"id":"acme","name":"Acme","description":"d","categories":[],"uncategorized":[],
           "vocabulary":{"whole":{"singular":"banner","plural":"banners"}}}
          """);
        var bare = ResultParser.Parse(WireReader.ReadSchemeStructuralView, """
          {"id":"acme","name":"Acme","description":"d","categories":[],"uncategorized":[]}
          """);

        Assert.Equal("banners", view.Vocabulary!["whole"].Plural);
        Assert.Null(bare.Vocabulary);
    }

    [Fact]
    public void SchemeView_RefusesAConceptWhosePositionIsNotANumber()
    {
        var refusal = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadSchemeStructuralView, """
          {"id":"acme","name":"Acme","description":"d","categories":[],
           "uncategorized":[{"id":"H","name":"High","views":{"default":"H"},"aliases":[],"categories":[],"parents":[],"position":"first"}]}
          """));
        Assert.Contains("position", refusal.Message);
    }

    [Fact]
    public void SchemeView_ReportsTheDocumentsOverallMarking()
    {
        var marked = ResultParser.Parse(WireReader.ReadSchemeStructuralView, """
          {"id":"acme","name":"Acme","description":"d","marking":"UNCLASSIFIED","categories":[],"uncategorized":[]}
          """);
        var unmarked = ResultParser.Parse(WireReader.ReadSchemeStructuralView, """
          {"id":"acme","name":"Acme","description":"d","categories":[],"uncategorized":[]}
          """);

        Assert.Equal("UNCLASSIFIED", marked.Marking);
        Assert.Null(unmarked.Marking);
    }

    [Fact]
    public void GuideView_ReportsTheDocumentsOverallMarking()
    {
        var marked = ResultParser.Parse(WireReader.ReadGuideStructuralView, """
          {"id":"g","name":"Guide","description":"","marking":"UNCLASSIFIED","categories":[],"uncategorized":[]}
          """);
        var unmarked = ResultParser.Parse(WireReader.ReadGuideStructuralView, """
          {"id":"g","name":"Guide","description":"","categories":[],"uncategorized":[]}
          """);

        Assert.Equal("UNCLASSIFIED", marked.Marking);
        Assert.Null(unmarked.Marking);
    }

    [Fact]
    public void GuideView_ReadsEachRuleRow()
    {
        var view = ResultParser.Parse(WireReader.ReadGuideStructuralView, """
          {"id":"g","name":"Guide","description":"","uncategorized":[],
           "categories":[{"id":"net","label":"Network","items":[{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r2","ruleDigest":"sha256:r2"},"name":"Topology","outcomeText":"SENSITIVE","isComputed":true,
             "description":"Network address ranges","matcherLabels":["CIDR block"],"dependsOn":[{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Addresses"}],
             "overrides":[]}]}]}
          """);

        var rule = Assert.Single(Assert.Single(view.Categories).Items);
        Assert.Equal(("r2", "SENSITIVE", true, "Network address ranges"), (rule.Rule.RuleId, rule.OutcomeText, rule.IsComputed, rule.Description));
        Assert.Equal(new[] { "Addresses" }, rule.DependsOn.Select(link => link.Name));
        Assert.Equal(new[] { "CIDR block" }, rule.MatcherLabels);
    }

    [Fact]
    public void TraceAndNoticeRecords_CarryTheirOptionalContractFields()
    {
        using var entry = JsonDocument.Parse("""
          {"stage":"infer","action":"added","detail":"d","conceptId":"B","conceptName":"Bravo","categoryId":"share","ruleId":"r1"}
          """);
        using var inference = JsonDocument.Parse("""{"ruleId":"r1","conceptId":"B","conceptName":"Bravo","explanation":"e"}""");
        var notices = ResultParser.ParseList(WireReader.ReadNotice, """
          [{"conceptId":"B","conceptName":"Bravo","type":"handling","text":"t","required":true,"views":{"ism":"BR"}}]
          """);

        var parsedEntry = ResultParser.Parse(WireReader.ReadTraceEntry, entry.RootElement);
        Assert.Equal("Bravo", parsedEntry.ConceptName);
        Assert.Equal("share", parsedEntry.CategoryId);
        Assert.Equal("Bravo", ResultParser.Parse(WireReader.ReadTraceInference, inference.RootElement).ConceptName);
        Assert.Equal("BR", Assert.Single(notices).Views!["ism"]);
    }

    [Fact]
    public void CoverageReport_ReadsExcessAndRefusalsBesideMissing()
    {
        var report = ResultParser.Parse(WireReader.ReadCheckCoverageResult, """
          {"covered":false,
           "missing":[],"missingLabels":[],
           "excess":[{"conceptId":"ALPHA","categoryId":"share","confidence":"certain","source":"parse"},
                     {"conceptId":"CHARLIE","categoryId":"share","confidence":"certain","source":"parse"}],
           "excessLabels":["ALPHA","CHARLIE"],
           "refusals":[{"id":"e1","kind":"rollup-refused:share","message":"Share cannot be combined."}],
           "rendered":"LOW//BRAVO",
           "fieldTheServerAddedLater":{"any":"shape"}}
          """);

        Assert.False(report.Covered);
        Assert.Empty(report.Missing);
        Assert.Equal(new[] { "ALPHA", "CHARLIE" }, report.Excess.Select(a => a.ConceptId));
        Assert.All(report.Excess, a => Assert.Equal("share", a.CategoryId));
        Assert.Equal(new[] { "ALPHA", "CHARLIE" }, report.ExcessLabels);
        var refusal = Assert.Single(report.Refusals!);
        Assert.Equal("rollup-refused:share", refusal.Kind);
    }

    [Fact]
    public void CoverageReport_AbsentRefusalsStayNull()
    {
        var report = ResultParser.Parse(WireReader.ReadCheckCoverageResult, """
          {"covered":true,"missing":[],"missingLabels":[],"excess":[],"excessLabels":[],"rendered":"LOW"}
          """);

        Assert.True(report.Covered);
        Assert.Empty(report.Excess);
        Assert.Empty(report.ExcessLabels);
        Assert.Null(report.Refusals);
    }

    [Fact]
    public void DocumentEnvelope_MissingResponseProjectionThrows()
    {
        var audit = """
          {"resolution":{"contextId":"ctx","resolvedVersion":"1.0.0","artifacts":[]},
           "result":{"whole":null,"wholes":[],"wholeValidation":null,"parts":[],"wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"overallVerdict":"pass","vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,"markingRequirements":{"whole":false,"part":false},"limitations":[]}}
          """;

        Assert.ThrowsAny<JsonException>(() => ResultParser.Parse(WireReader.ReadContextDocumentAuditResult, audit));
    }

    [Fact]
    public void StandardProfile_OmittedPartTextRemainsNull()
    {
        var json = """
          {"whole":null,"wholes":[],"wholeValidation":null,
           "parts":[{"marking":"LOW","start":0,"end":3,"unitId":"part-1","validation":{"assertions":[],"recognition":{"status":"complete","unmatched":[]},"valid":true,"inputWasValid":true,"errors":[],"proposedFixes":[],"appliedFixes":[],"rendered":"LOW"}}],
           "wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"overallVerdict":"pass","vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,"markingRequirements":{"whole":false,"part":false},"limitations":[]}
          """;

        var result = ResultParser.Parse(WireReader.ReadDocumentAuditReport, json);

        Assert.Null(result.Parts[0].Text);
    }

    [Fact]
    public void WholeValidation_AppliedFixesCarriesAReorderChange_AbsentIsRefused()
    {
        var withAppliedFixes = """
          {"whole":"LOW","wholes":[],
           "wholeValidation":{"assertions":[],"recognition":{"status":"complete","unmatched":[]},"valid":true,"inputWasValid":false,"errors":[],"proposedFixes":[],"rendered":"LOW",
             "appliedFixes":[{"kind":"rule","ruleId":"reorder-1","action":"reorder","message":"non-canonical token order"}]},
           "parts":[],"wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"overallVerdict":"pass",
           "vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,
           "markingRequirements":{"whole":false,"part":false},"limitations":[]}
          """;
        var withoutAppliedFixes = """
          {"whole":"LOW","wholes":[],
           "wholeValidation":{"assertions":[],"recognition":{"status":"complete","unmatched":[]},"valid":true,"inputWasValid":true,"errors":[],"proposedFixes":[],"rendered":"LOW"},
           "parts":[],"wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"overallVerdict":"pass",
           "vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,
           "markingRequirements":{"whole":false,"part":false},"limitations":[]}
          """;

        var withFixes = ResultParser.Parse(WireReader.ReadDocumentAuditReport, withAppliedFixes).WholeValidation;
        Assert.NotNull(withFixes);
        Assert.False(withFixes!.InputWasValid);
        var change = Assert.Single(withFixes.AppliedFixes);
        Assert.Equal("reorder-1", change.RuleId);
        Assert.Equal(ChangeAction.Reorder, change.Action);
        Assert.Equal("non-canonical token order", change.Message);
        Assert.Null(change.Adds);
        Assert.Null(change.Removes);

        // Required on the wire, and sent empty when the engine changed nothing: an
        // absent list is a malformed answer, not an empty one.
        var refusal = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadDocumentAuditReport, withoutAppliedFixes));
        Assert.Equal("$.wholeValidation.appliedFixes", refusal.Path);
    }

    [Fact]
    public void MarkingValidation_MissingRecognition_Throws()
    {
        // The facts and the recognition account are what a caller rolls up or
        // checks access from, so an audit entry without them is malformed.
        var json = """
          {"whole":"LOW","wholes":[],
           "wholeValidation":{"assertions":[],"valid":true,"inputWasValid":true,"errors":[],"proposedFixes":[],"appliedFixes":[],"rendered":"LOW"},
           "parts":[],"wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"overallVerdict":"pass",
           "vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,
           "markingRequirements":{"whole":false,"part":false},"limitations":[]}
          """;
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadDocumentAuditReport, json));
    }

    [Fact]
    public void MarkingValidation_MissingAssertions_Throws()
    {
        var json = """
          {"whole":"LOW","wholes":[],
           "wholeValidation":{"recognition":{"status":"complete","unmatched":[]},"valid":true,"inputWasValid":true,"errors":[],"proposedFixes":[],"appliedFixes":[],"rendered":"LOW"},
           "parts":[],"wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"overallVerdict":"pass",
           "vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,
           "markingRequirements":{"whole":false,"part":false},"limitations":[]}
          """;
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadDocumentAuditReport, json));
    }

    [Fact]
    public void RequiredCorrectnessField_MissingThrows()
    {
        Assert.ThrowsAny<JsonException>(() => ResultParser.Parse(WireReader.ReadAccessDecision, """{"granted":true,"rules":[{"name":"r"}]}"""));
    }

}

// ---------------------------------------------------------------------------
// Required-field failures are reported as JsonException, the documented parse
// failure for this layer, rather than whatever System.Text.Json raises when a
// key is absent or carries the wrong kind.
// ---------------------------------------------------------------------------

public class ContextResultParserRequiredFieldTests
{
    private const string Resolution =
        """{"contextId":"ctx","resolvedVersion":"1.0.0","artifacts":[]}""";

    [Fact]
    public void Envelope_MissingResult_ThrowsJsonException()
    {
        var json = $$"""{"resolution":{{Resolution}}}""";

        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadContextSchemeProcessResult, json));
    }

    [Fact]
    public void Envelope_MissingResolution_ThrowsJsonException()
    {
        var json = """{"result":{"rendered":"LOW","valid":true}}""";

        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadContextSchemeProcessResult, json));
    }

    [Fact]
    public void AuditReport_PartMissingItsOffsets_ThrowsJsonException()
    {
        var json = """
          {"whole":null,"wholes":[],"wholeValidation":null,
           "parts":[{"marking":"LOW","unitId":"part-1","validation":{"assertions":[],"recognition":{"status":"complete","unmatched":[]},"valid":true,"inputWasValid":true,"errors":[],"proposedFixes":[],"appliedFixes":[],"rendered":"LOW"}}],
           "wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"overallVerdict":"pass","vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,"markingRequirements":{"whole":false,"part":false},"limitations":[]}
          """;

        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadDocumentAuditReport, json));
    }

    [Fact]
    public void AuditReport_WrongTypedOffset_ThrowsJsonException()
    {
        var json = """
          {"whole":null,"wholes":[],"wholeValidation":null,
           "parts":[{"marking":"LOW","start":"0","end":3,"unitId":"part-1","validation":{"assertions":[],"recognition":{"status":"complete","unmatched":[]},"valid":true,"inputWasValid":true,"errors":[],"proposedFixes":[],"appliedFixes":[],"rendered":"LOW"}}],
           "wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"overallVerdict":"pass","vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,"markingRequirements":{"whole":false,"part":false},"limitations":[]}
          """;

        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadDocumentAuditReport, json));
    }

    [Fact]
    public void AuditReport_MissingOverallVerdict_ThrowsJsonException()
    {
        var json = """
          {"whole":null,"wholes":[],"wholeValidation":null,"parts":[],
           "wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],"vocabulary":null,"documentDigest":"sha256:d","guideAssessment":null,"markingRequirements":{"whole":false,"part":false},"limitations":[]}
          """;

        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadDocumentAuditReport, json));
    }
}
