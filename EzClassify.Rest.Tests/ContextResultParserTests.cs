using System;
using System.Linq;
using System.Text.Json;
using Xunit;

namespace EzClassify.Tests;

public class ContextResultParserTests
{
    // Two entries of the formats body the runtime serves for the public ISM demo
    // Context. The first is a sequence format; the second writes XML attributes
    // and has no global separator, which the contract makes optional.
    private const string DemoFormatsBody = """
        [
          {
            "id": "portion",
            "surface": "classification",
            "mode": "inline",
            "view": "portion",
            "separator": "//",
            "categoryOrder": [
              "classification",
              "sci_controls",
              "aem",
              "dissemination",
              "rel_to_countries",
              "display_only_countries"
            ],
            "categorySeparators": {
              "sci_controls": "/",
              "aem": "/",
              "dissemination": "/",
              "rel_to_countries": ", ",
              "display_only_countries": ", "
            },
            "separatorBefore": {
              "sci_controls": "//",
              "aem": "//",
              "dissemination": "//",
              "rel_to_countries": " ",
              "display_only_countries": " "
            },
            "categoryTiers": {
              "sci_controls": [
                {
                  "tier": "compartment",
                  "attachedBy": "-",
                  "view": "default"
                },
                {
                  "tier": "subcompartment",
                  "attachedBy": " ",
                  "view": "default"
                }
              ],
              "aem": [
                {
                  "tier": "compartment",
                  "attachedBy": "-",
                  "view": "default"
                },
                {
                  "tier": "subcompartment",
                  "attachedBy": " ",
                  "view": "default"
                }
              ]
            },
            "headers": [
              {
                "concept": "REL-TO",
                "headerCategory": "dissemination",
                "category": "rel_to_countries",
                "position": "prefix"
              },
              {
                "concept": "DISPLAY-ONLY",
                "headerCategory": "dissemination",
                "category": "display_only_countries",
                "position": "prefix"
              }
            ]
          },
          {
            "id": "ism",
            "surface": "classification",
            "mode": "block",
            "view": "ism",
            "categoryOrder": [
              "classification",
              "sci_controls",
              "aem",
              "dissemination",
              "rel_to_countries",
              "display_only_countries",
              "classified_by",
              "reason_code",
              "derivative_source_type",
              "declass_exempt_code",
              "declass_type",
              "declass_exempt_limit",
              "declass_event_date"
            ],
            "categorySeparators": {
              "sci_controls": " ",
              "aem": " ",
              "dissemination": " ",
              "rel_to_countries": " ",
              "display_only_countries": " ",
              "reason_code": " ",
              "declass_exempt_code": " "
            },
            "syntax": {
              "type": "xml-attributes"
            }
          }
        ]
        """;

    [Fact]
    public void ParseSchemeSummary_ReadsASchemeThatNamesNoDefaultFormat()
    {
        // The contract omits defaultRenderFormat when the scheme names no default.
        var summary = ContextResultParser.ParseSchemeSummary("""
            {"id":"acme","version":"1.0.0","name":"Acme","description":"d",
             "hasParts":true,"referenceSurfaceLabel":{"singular":"Handbook","plural":"Handbooks"}}
            """);

        Assert.Equal("acme", summary.Id);
        Assert.Null(summary.DefaultRenderFormat);
    }

    [Fact]
    public void ParseSchemeSummary_ReadsASchemeWithNoParts()
    {
        var summary = ContextResultParser.ParseSchemeSummary("""
            {"id":"acme","version":"1.0.0","name":"Acme","hasParts":false,
             "referenceSurfaceLabel":{"singular":"Handbook","plural":"Handbooks"}}
            """);

        Assert.False(summary.HasParts);
    }

    [Fact]
    public void ParseSchemeSummary_RefusesASummaryThatDoesNotStateWhetherThereAreParts()
    {
        var refusal = Assert.Throws<JsonException>(() => ContextResultParser.ParseSchemeSummary("""
            {"id":"acme","version":"1.0.0","name":"Acme",
             "referenceSurfaceLabel":{"singular":"Handbook","plural":"Handbooks"}}
            """));
        Assert.Contains("hasParts", refusal.Message);
    }

    [Fact]
    public void ParseSchemeSummary_ReadsASchemeWithoutADescription()
    {
        // A scheme document may have no description; the runtime omits the
        // member rather than answering with blank prose.
        var bare = ContextResultParser.ParseSchemeSummary("""
            {"id":"acme","version":"1.0.0","name":"Acme",
             "hasParts":true,"referenceSurfaceLabel":{"singular":"Handbook","plural":"Handbooks"}}
            """);
        var described = ContextResultParser.ParseSchemeSummary("""
            {"id":"acme","version":"1.0.0","name":"Acme","description":"d",
             "hasParts":true,"referenceSurfaceLabel":{"singular":"Handbook","plural":"Handbooks"}}
            """);

        Assert.Null(bare.Description);
        Assert.Equal("d", described.Description);
    }

    [Fact]
    public void ParseSchemeSummary_ReadsTheSchemeDocumentsOwnWholeMarking()
    {
        // A scheme document may carry its own whole marking; the summary
        // reports it as written, and omits it when the document declares none.
        var marked = ContextResultParser.ParseSchemeSummary("""
            {"id":"acme","version":"1.0.0","name":"Acme","description":"d","marking":"HIGH",
             "hasParts":true,"referenceSurfaceLabel":{"singular":"Handbook","plural":"Handbooks"}}
            """);
        var plain = ContextResultParser.ParseSchemeSummary("""
            {"id":"acme","version":"1.0.0","name":"Acme","description":"d",
             "hasParts":true,"referenceSurfaceLabel":{"singular":"Handbook","plural":"Handbooks"}}
            """);

        Assert.Equal("HIGH", marked.Marking);
        Assert.Null(plain.Marking);
    }

    [Fact]
    public void ParseSchemeFormats_ReadsAFormatWithoutAGlobalSeparator()
    {
        var formats = ContextResultParser.ParseSchemeFormats(DemoFormatsBody);

        Assert.Equal(new[] { "portion", "ism" }, formats.Select(f => f.Id));
        Assert.Equal("//", formats[0].Separator);
        Assert.Null(formats[1].Separator);

        var sequence = formats[0];
        Assert.Equal("classification", sequence.Surface);
        Assert.Equal(RenderFormatMode.Inline, sequence.Mode);
        Assert.Equal("/", sequence.CategorySeparators!["sci_controls"]);
        Assert.Equal("//", sequence.SeparatorBefore!["dissemination"]);
        var tiers = sequence.CategoryTiers!["sci_controls"];
        Assert.Equal(new[] { "compartment", "subcompartment" }, tiers.Select(t => t.Tier));
        Assert.Equal("-", tiers[0].AttachedBy);
        Assert.Null(tiers[0].HeadView);
        var header = sequence.Headers![0];
        Assert.Equal(("REL-TO", "dissemination", "rel_to_countries", FormatHeaderPosition.Prefix),
            (header.Concept, header.HeaderCategory, header.Category, header.Position));
        Assert.Null(sequence.Syntax);

        var attributes = formats[1];
        Assert.Equal(RenderFormatMode.Block, attributes.Mode);
        Assert.Equal(FormatSyntaxType.XmlAttributes, attributes.Syntax!.Type);
        Assert.Null(attributes.Headers);
        Assert.Null(attributes.CategoryTiers);
    }

    [Fact]
    public void ParseSchemeFormats_ReadsAffixesAndPerCategoryViews()
    {
        var format = Assert.Single(ContextResultParser.ParseSchemeFormats("""
            [{"id":"list","surface":"whole","mode":"inline","categoryOrder":["level","tag"],
              "prefix":"[","suffix":"]","categoryViews":{"tag":"short"},
              "categoryEach":{"tag":{"prefix":"#"}},"syntax":{"type":"text"}}]
            """));

        Assert.Equal(("[", "]"), (format.Prefix, format.Suffix));
        Assert.Equal("short", format.CategoryViews!["tag"]);
        Assert.Equal("#", format.CategoryEach!["tag"].Prefix);
        Assert.Null(format.CategoryEach!["tag"].Suffix);
        Assert.Equal(FormatSyntaxType.Text, format.Syntax!.Type);
    }

    [Fact]
    public void ParseSchemeFormats_RefusesAFormatMissingARequiredField()
    {
        Assert.ThrowsAny<JsonException>(() => ContextResultParser.ParseSchemeFormats("""
            [{"id":"list","mode":"inline","categoryOrder":["level"]}]
            """));
    }

    private const string Artifact = """{"kind":"access","id":"access-1","version":"1.0.0","digest":"sha256:access"}""";
    private const string Rule = """{"artifact":{"kind":"access","id":"access-1","version":"1.0.0"},"ruleId":"rule-1","ruleDigest":"sha256:rule"}""";

    [Fact]
    public void ParseAccessDecision_PreservesNestedOperandsQualifiedRuleAndModernization()
    {
        var json = $$"""
            {"granted":false,"rules":[{"ruleIndex":0,"name":"membership","granted":false,"skipped":false,
              "activation":{"matched":true,"assertions":[{"categoryId":"level","conceptId":"HIGH"}],"contextPaths":["distribution.team"]},
              "comparisons":[{"left":{"source":"subject","path":"membership"},"operator":"contains","right":{"source":"literal","value":"HIGH"},"matched":false,"missing":["HIGH"]}],
              "rule":{{Rule}},"reason":"membership required",
              "modernizedFrom":[{"conceptId":"HIGH","replacedConceptId":"OLD-HIGH","conceptDisplay":"HIGH","replacedConceptDisplay":"OLD HIGH"}]}],
             "warnings":[]}
            """;
        var result = ResultParser.ParseAccessDecision(json);

        Assert.False(result.Granted);
        Assert.Equal("rule-1", result.Rules[0].Rule.RuleId);
        var modernized = Assert.Single(result.Rules[0].ModernizedFrom!);
        Assert.Equal(("HIGH", "OLD-HIGH", "OLD HIGH"), (modernized.ConceptId, modernized.ReplacedConceptId, modernized.ReplacedConceptDisplay));
        Assert.Equal(AccessOperandSource.Subject, result.Rules[0].Comparisons[0].Left.Source);
        Assert.Equal("HIGH", result.Rules[0].Comparisons[0].Missing![0]!.Value.GetString());
    }

    [Fact]
    public void ParseDocumentAuditEnvelope_PreservesProjectionAndOmittedText()
    {
        var result = ContextResultParser.ParseContextDocumentAuditResult("""
          {"resolution":{"contextId":"ctx","requestedVersion":"latest","resolvedVersion":"1.0.0","artifacts":[]},
           "responseProjection":{"profile":"standard","detailsComplete":false,"omittedFields":["/result/unmarkedSpans/0/text"],"counts":{"nominations":1,"evidenceSpans":1,"guideUnits":1,"accessRuleResults":0,"contentRequirements":0,"contextRequirements":0}},
           "result":{"whole":null,"wholes":[],"wholeValidation":null,"parts":[],"wholeCoversParts":null,
             "unmarkedSpans":[{"scopeId":"unmarked-1","start":0,"end":4,"offsetEncoding":"utf-8-bytes"}],"proceduralFlags":["missing-whole"],
             "overallVerdict":"procedural-gap","vocabulary":{"whole":{"singular":"banner","plural":"banners"},"part":{"singular":"portion","plural":"portions"}},"documentDigest":"sha256:doc","guideAssessment":null,"markingRequirements":{"whole":true,"part":false},"limitations":[]}}
          """);

        Assert.Equal("ctx", result.Resolution.ContextId);
        Assert.Equal(DocumentResponseProfile.Standard, result.ResponseProjection!.Profile);
        Assert.Null(result.Result.UnmarkedSpans[0].Text);
        Assert.Equal("unmarked-1", result.Result.UnmarkedSpans[0].ScopeId);
        Assert.Equal("banner", result.Result.Vocabulary!["whole"].Singular);
        Assert.Equal("portions", result.Result.Vocabulary["part"].Plural);
        Assert.Contains("/result/unmarkedSpans/0/text", result.ResponseProjection.OmittedFields);
        Assert.Equal(new DocumentMarkingRequirements(whole: true, part: false), result.Result.MarkingRequirements);
    }

    private const string AuditRule = """{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:rule"}""";

    private static string AuditWithWrites(string writes)
    {
        const string assertion = """{"categoryId":"source","conceptId":"derived_from","confidence":"certain","source":"parse"}""";
        const string surface = $$"""{"scopeId":"authority","label":"Record of authority","rendered":"Derived from: Guide, item 1","assertions":[{{assertion}}],"valid":true,"errors":[]}""";
        const string compiled = $$"""{"assertions":[],"rendered":"MID","valid":true,"errors":[],"warnings":[],"surfaces":[{{surface}}],"basis":[{"citation":"Guide, item 1","rule":{{AuditRule}},"statedOn":["authority"]}],"directRules":[],"computedRules":[],"overriddenRules":[],"supportIds":[]}""";
        return $$"""
          {"resolution":{"contextId":"ctx","requestedVersion":"latest","resolvedVersion":"1.0.0","artifacts":[]},
           "responseProjection":{"profile":"standard","detailsComplete":true,"omittedFields":[],"counts":{"nominations":1,"evidenceSpans":1,"guideUnits":1,"accessRuleResults":0,"contentRequirements":0,"contextRequirements":0} },
           "result":{"whole":null,"wholes":[],"wholeValidation":null,"parts":[],"wholeCoversParts":null,"unmarkedSpans":[],"proceduralFlags":[],
             "overallVerdict":"pass","vocabulary":null,"documentDigest":"sha256:doc","markingRequirements":{"whole":true,"part":true},"limitations":[],
             "guideAssessment":{"status":"determined-insufficient","guides":[],"nominationCount":1,"unresolvedCount":0,"acceptedCount":1,"rejectedCount":0,"evidenceSpanCount":1,
               "unitCoverage":[],"determinedRequiredWhole":null,"projectedRequiredWhole":null,"determinedWholeCoverage":null,"projectedWholeCoverage":null,
               "writes":{{writes}},
               "evaluation":{"documentDigest":"sha256:doc","determinations":[],"manualSelections":[],"supportCatalog":[],"limitations":[],
                 "unresolvedFindingIds":[],"acceptedFindingIds":["f1"],"rejectedFindingIds":[],
                 "nominations":[{"findingId":"f1","origin":"lexical","rule":{{AuditRule}},"ruleName":"Rule","passage":{"start":0,"end":4,"offsetEncoding":"utf-8-bytes"},
                   "evidence":[],"proposedAssertions":[],"proposedRendered":"MID","scopeId":"part-1","covered":false}],
                 "units":[{"scopeId":"part-1","start":0,"end":4,"offsetEncoding":"utf-8-bytes","determined":{{compiled}},"projected":null}] } } } }
          """;
    }

    [Fact]
    public void ParseDocumentAudit_ReadsAWritableSetWithItsEditsAndTheLinksBetweenGuidanceAndUnits()
    {
        var result = ContextResultParser.ParseContextDocumentAuditResult(AuditWithWrites("""
          {"writable":true,"refused":[],"edits":[
            {"scopeId":"part-1","target":{"start":3,"end":9},"replaces":"(C//XY)","text":"(S//XY)"},
            {"scopeId":"authority","target":null,"replaces":"","text":"Derived from: Guide, item 1"}]}
          """));

        var assessment = result.Result.GuideAssessment!;
        var writes = assessment.Writes!;
        Assert.True(writes.Writable);
        Assert.Empty(writes.Refused);
        Assert.Equal(2, writes.Edits.Count);
        var marked = writes.Edits[0];
        Assert.Equal("part-1", marked.ScopeId);
        Assert.Equal(new GuideEditRange(3, 9), marked.Target);
        Assert.Equal("(C//XY)", marked.Replaces);
        Assert.Equal("(S//XY)", marked.Text);
        var held = writes.Edits[1];
        Assert.Equal("authority", held.ScopeId);
        Assert.Null(held.Target);
        Assert.Equal("", held.Replaces);
        Assert.Equal("Derived from: Guide, item 1", held.Text);
        var nomination = Assert.Single(assessment.Evaluation!.Nominations);
        Assert.Equal("part-1", nomination.ScopeId);
        Assert.False(nomination.Covered);
        var unit = Assert.Single(assessment.Evaluation.Units);
        Assert.Equal("authority", Assert.Single(Assert.Single(unit.Determined!.Basis).StatedOn));
    }

    [Fact]
    public void ParseDocumentAudit_ReadsAnUnwritableSetWithEveryRefusedScope()
    {
        var result = ContextResultParser.ParseContextDocumentAuditResult(AuditWithWrites("""
          {"writable":false,"edits":[],"refused":[
            {"scopeId":"part-1","errors":[{"message":"The marking does not read in full.","constraintId":"unread"}]}]}
          """));

        var writes = result.Result.GuideAssessment!.Writes!;
        Assert.False(writes.Writable);
        Assert.Empty(writes.Edits);
        var refusal = Assert.Single(writes.Refused);
        Assert.Equal("part-1", refusal.ScopeId);
        Assert.Equal("The marking does not read in full.", Assert.Single(refusal.Errors).Message);
    }

    [Fact]
    public void ParseDocumentAudit_ReadsNoWriteSetWhenNoFindingIsAccepted()
    {
        var result = ContextResultParser.ParseContextDocumentAuditResult(AuditWithWrites("null"));

        Assert.Null(result.Result.GuideAssessment!.Writes);
    }

    [Fact]
    public void ParseAccessRequirements_UsesQualifiedReferences()
    {
        var json = $$"""
          {"marking":"H","assertions":[],"assertionDisplays":[],"access":{{Artifact}},"scheme":{"kind":"scheme","id":"scheme-1","version":"1.0.0"},
           "appliedRules":[{{Rule}}],"rules":[],"combinedRequirementText":"membership required","combinedAttributesNeeded":["membership"],"lines":[]}
          """;
        var result = ContextResultParser.ParseAccessRequirementsDescription(json);
        Assert.Equal("rule-1", result.AppliedRules[0].RuleId);
        Assert.Equal(ArtifactKind.Access, result.Access.Kind);
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("2", 1)]
    [InlineData("6", 3)]
    public void Utf8ByteOffset_ConvertsScalarBoundaries(string offsetText, int expected)
    {
        var offset = int.Parse(offsetText);
        Assert.Equal(expected, Utf8Offsets.ByteOffsetToStringIndex("é🙂x", offset));
    }

    [Fact]
    public void Utf8ByteOffset_RejectsMidScalarAndInvalidUtf16()
    {
        Assert.Throws<ArgumentException>(() => Utf8Offsets.ByteOffsetToStringIndex("é", 1));
        Assert.Throws<ArgumentException>(() => Utf8Offsets.ByteOffsetToStringIndex("\ud800", 0));
    }
}
