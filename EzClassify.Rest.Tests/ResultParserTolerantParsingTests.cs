using System.Linq;
using System.Text.Json;
using Xunit;

namespace EzClassify.Tests;

// ---------------------------------------------------------------------------
// ResultParser parsing contract.
//
// A member the contract requires must be present, at any depth, and a body that
// lacks one is refused with a JsonException that names it. A member the
// contract marks optional is tolerated: absent or an explicit JSON null reads
// as its default, and a member present with a real value is carried through
// verbatim. The spec-driven refusal coverage lives in RequiredMemberRefusalTests.
// ---------------------------------------------------------------------------

public class ResultParserAssertionDefaultsTests
{
    [Fact]
    public void ParseAssertion_FullPayload_CarriesEveryCurrentField()
    {
        using var doc = JsonDocument.Parse("""
            {
              "categoryId": "level",
              "conceptId": "U",
              "confidence": "inferred",
              "source": "rule",
              "sourceRule": "rule-1",
              "value": "U"
            }
            """);
        var a = ResultParser.Parse(WireReader.ReadAssertion, doc.RootElement);

        Assert.Equal("level", a.CategoryId);
        Assert.Equal("U", a.ConceptId);
        Assert.Equal(AssertionConfidence.Inferred, a.Confidence);
        Assert.Equal("rule", a.Source);
        Assert.Equal("rule-1", a.SourceRule);
        Assert.Equal("U", a.Value);
    }

    [Fact]
    public void ParseAssertion_OptionalFieldsAbsent_UsesDefaults()
    {
        using var doc = JsonDocument.Parse("""{"categoryId":"level","conceptId":"U","confidence":"certain","source":"parse"}""");
        var a = ResultParser.Parse(WireReader.ReadAssertion, doc.RootElement);

        Assert.Equal("level", a.CategoryId);
        Assert.Equal("U", a.ConceptId);
        Assert.Equal(AssertionConfidence.Certain, a.Confidence);
        Assert.Equal("parse", a.Source);
        Assert.Null(a.SourceRule);
        Assert.Null(a.Value);
    }

    [Theory]
    [InlineData("categoryId")]
    [InlineData("conceptId")]
    [InlineData("source")]
    public void ParseAssertion_RequiredFieldExplicitNull_IsRefusedNamingIt(string member)
    {
        var json = """{"categoryId":"level","conceptId":"U","confidence":"certain","source":"parse"}""";
        using var doc = JsonDocument.Parse(json.Replace($"\"{member}\":\"", $"\"{member}\":null,\"x\":\""));
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadAssertion, doc.RootElement));
        Assert.Equal($"$.{member}", ex.Path);
    }

    [Fact]
    public void ParseAssertion_OptionalStringFieldsExplicitNull_ReadAsAbsent()
    {
        using var doc = JsonDocument.Parse(
            """{"categoryId":"level","conceptId":"U","confidence":"certain","source":"parse","sourceRule":null,"value":null}""");
        var a = ResultParser.Parse(WireReader.ReadAssertion, doc.RootElement);

        Assert.Equal(AssertionConfidence.Certain, a.Confidence);
        Assert.Null(a.SourceRule);
        Assert.Null(a.Value);
    }

    [Theory]
    [InlineData("""{"categoryId":"level","conceptId":"U","source":"parse"}""")]
    [InlineData("""{"categoryId":"level","conceptId":"U","confidence":null,"source":"parse"}""")]
    public void ParseAssertion_MissingConfidence_IsRefused(string json)
    {
        // confidence is wire-required with no default. A missing value is malformed
        // input and must not be read as the trust-raising "certain".
        using var doc = JsonDocument.Parse(json);
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadAssertion, doc.RootElement));
        Assert.Equal("$.confidence", ex.Path);
    }

    [Theory]
    [InlineData("""{"categoryId":"level","conceptId":"U","confidence":3,"source":"parse"}""")]
    [InlineData("""{"categoryId":"level","conceptId":"U","confidence":true,"source":"parse"}""")]
    [InlineData("""{"categoryId":"level","conceptId":"U","confidence":{"v":"certain"},"source":"parse"}""")]
    public void ParseAssertion_NonStringConfidence_Throws(string json)
    {
        using var doc = JsonDocument.Parse(json);
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadAssertion, doc.RootElement));
        Assert.Equal("$.confidence", ex.Path);
        Assert.Contains("must be a string", ex.Message);
    }

    [Fact]
    public void ParseAssertion_UndeclaredConfidenceToken_StillKeptNotRefused()
    {
        // Negative control: a string token the spec does not list is an open-response
        // value and keeps decoding, only absence and wrong types are malformed.
        using var doc = JsonDocument.Parse("""{"categoryId":"level","conceptId":"U","confidence":"probable","source":"parse"}""");
        var a = ResultParser.Parse(WireReader.ReadAssertion, doc.RootElement);
        Assert.Equal("probable", a.Confidence.ToWire());
        Assert.False(a.Confidence.IsKnown);
    }
}

public class ResultParserValidationErrorDefaultsTests
{
    [Fact]
    public void ParseValidationError_FullPayload_CarriesEveryField()
    {
        using var doc = JsonDocument.Parse("""
            {
              "id":"e1","kind":"C1",
              "message": "too complex",
              "categoryId": "level",
              "affectedConcepts": [{"categoryId":"level","conceptId":"ALPHA"},{"categoryId":"level","conceptId":"CHARLIE"}],
              "didYouMean": [{"categoryId":"level","conceptId":"HIGH"},{"categoryId":"level","conceptId":"HOLD"}]
            }
            """);
        var e = ResultParser.Parse(WireReader.ReadValidationError, doc.RootElement);

        Assert.Equal(new[] { "ALPHA", "CHARLIE" }, e.AffectedConcepts!.Select(a => a.ConceptId));
        Assert.Equal(new[] { "HIGH", "HOLD" }, e.DidYouMean!.Select(a => a.ConceptId));
        Assert.Equal("C1", e.Kind);
        Assert.Equal("too complex", e.Message);
        Assert.Equal("level", e.CategoryId);
    }

    [Fact]
    public void ParseValidationError_RequiredMembersOnly_DefaultsOptionalFields()
    {
        using var doc = JsonDocument.Parse("""{"id":"e1","kind":"C1","message":"something wrong"}""");
        var e = ResultParser.Parse(WireReader.ReadValidationError, doc.RootElement);

        Assert.Equal("C1", e.Kind);
        Assert.Equal("something wrong", e.Message);
        Assert.Null(e.AffectedConcepts);
        Assert.Null(e.CategoryId);
        // Absent is no evidence the token was stray text, so it stays null.
        Assert.Null(e.DidYouMean);
    }

    [Fact]
    public void ParseValidationError_RequiredMembersExplicitNull_AreRefused()
    {
        using var doc = JsonDocument.Parse("""{"id":"e1","kind":null,"message":"m"}""");
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadValidationError, doc.RootElement));
        Assert.Equal("$.kind", ex.Path);
    }
}

public class ResultParserWarningDefaultsTests
{
    [Fact]
    public void ParseWarning_FullPayload_CarriesEveryField()
    {
        using var doc = JsonDocument.Parse("""
            {
              "kind": "deprecation",
              "message": "X is deprecated",
              "conceptId": "CTRL-A",
              "categoryId": "ctrl",
              "ruleId": "rule-42",
              "replacement": "SO"
            }
            """);
        var w = ResultParser.Parse(WireReader.ReadWarning, doc.RootElement);

        Assert.Equal(WarningKind.Deprecation, w.Kind);
        Assert.Equal("CTRL-A", w.ConceptId);
        Assert.Equal("ctrl", w.CategoryId);
        Assert.Equal("rule-42", w.RuleId);
        Assert.Equal("SO", w.Replacement);
    }

    [Fact]
    public void ParseWarning_KindAndMessageOnly_DefaultsOptionalFields()
    {
        using var doc = JsonDocument.Parse("""{"kind":"rule","message":"heads up"}""");
        var w = ResultParser.Parse(WireReader.ReadWarning, doc.RootElement);

        Assert.Equal(WarningKind.Rule, w.Kind);
        Assert.Equal("heads up", w.Message);
        Assert.Null(w.ConceptId);
        Assert.Null(w.CategoryId);
        Assert.Null(w.RuleId);
        Assert.Null(w.Replacement);
    }

    [Fact]
    public void ParseWarning_MessageExplicitNull_IsRefused()
    {
        using var doc = JsonDocument.Parse("""{"kind":"rule","message":null}""");
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadWarning, doc.RootElement));
        Assert.Equal("$.message", ex.Path);
    }

    [Fact]
    public void ParseWarning_NullKind_Throws()
    {
        // kind is wire-required; a null value is malformed input and must fail
        // loud rather than read as an unknown token.
        using var doc = JsonDocument.Parse("""{"kind":null,"message":"m"}""");
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadWarning, doc.RootElement));
        Assert.Equal("$.kind", ex.Path);
    }

    [Fact]
    public void ParseAssertion_UnknownConfidenceToken_KeepsTheToken()
    {
        // Responses are open: a confidence a newer server adds keeps the rest
        // of the assertion readable.
        using var doc = JsonDocument.Parse(
            """{"categoryId":"level","conceptId":"U","confidence":"high","source":"parse"}""");
        var assertion = ResultParser.Parse(WireReader.ReadAssertion, doc.RootElement);
        Assert.Equal("high", assertion.Confidence.ToString());
        Assert.False(assertion.Confidence.IsKnown);
        Assert.Equal("U", assertion.ConceptId);
    }
}

public class ResultParserProcessResultTests
{
    [Fact]
    public void ParseProcessResult_PopulatedErrorsAndWarnings_KeepsEveryEntry()
    {
        const string json = """
            {
              "valid": false,
              "rendered": "H",
              "renders": {},
              "assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},
              "inputWasValid": false,
              "assertions": [],
              "appliedFixes": [],
              "proposedFixes": [],
              "notices": [],
              "errors": [{"id":"e1","kind":"C1","message":"bad constraint"}],
              "warnings": [{"kind":"deprecation","message":"X deprecated"}]
            }
            """;
        var result = ResultParser.Parse(WireReader.ReadProcessResult, json);

        Assert.False(result.Valid);
        Assert.Single(result.Errors);
        Assert.Equal("C1", result.Errors[0].Kind);
        Assert.Single(result.Warnings);
        Assert.Equal(WarningKind.Deprecation, result.Warnings[0].Kind);
    }

    [Fact]
    public void ParseProcessResult_CarriesTheDisplayColor()
    {
        // The display color travels the hand-written parse path and must survive it.
        const string json = """
            {
              "valid": false,
              "rendered": "SENSITIVE",
              "renders": {
                "banner": {"rendered":"SENSITIVE","assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},
                           "displayColor":{"background":"#c62828","text":"#ffffff"}},
                "portion": {"rendered":"S","assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]}}
              },
              "assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},
              "inputWasValid": false,
              "assertions": [{"conceptId":"SENSITIVE","categoryId":"level","confidence":"certain","source":"user"}],
              "errors": [],
              "warnings": [],
              "appliedFixes": [],
              "proposedFixes": [],
              "notices": [],
              "displayColor": {"background":"#c62828","text":"#ffffff"}
            }
            """;
        var result = ResultParser.Parse(WireReader.ReadProcessResult, json);

        Assert.Equal(new ConceptColor(background: "#c62828", text: "#ffffff"), result.DisplayColor);
        // Each named render carries its own color, and none where the runtime sent none.
        Assert.Equal(new ConceptColor(background: "#c62828", text: "#ffffff"), result.Renders["banner"].DisplayColor);
        Assert.Null(result.Renders["portion"].DisplayColor);
    }

    [Fact]
    public void ParseProcessResult_RequiredMembersOnly_LeavesEveryOptionalMemberNull()
    {
        var result = ResultParser.Parse(WireReader.ReadProcessResult, """{"valid":false,"inputWasValid":false,"rendered":"","assertions":[],"errors":[],"warnings":[],"appliedFixes":[],"proposedFixes":[],"notices":[],"renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]}}""");

        Assert.Empty(result.Assertions);
        Assert.Empty(result.Errors);
        Assert.Empty(result.Warnings);
        Assert.Empty(result.AppliedFixes);
        Assert.Empty(result.ProposedFixes);
        Assert.Empty(result.Notices);
        Assert.False(result.Valid);
        Assert.Equal("", result.Rendered);
        Assert.False(result.InputWasValid);
        Assert.Null(result.DisplayColor);
        Assert.Null(result.Recognition);
        // Nothing beyond the one rendering was asked for.
        Assert.Empty(result.Renders);
        Assert.Null(result.SuggestionsFor);
        Assert.Empty(result.Assessment.Emitted);
    }

    [Fact]
    public void ParseProcessResult_MissingAssessment_Throws()
    {
        // The assessment of the one rendering is required on every marking
        // result; without it a caller cannot tell a lossless render from a lossy one.
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadProcessResult, """{"valid":true,"rendered":"H","renders":{}}"""));
    }

    [Fact]
    public void ParseProcessResult_SuggestionsForEntryThatIsNotAnObject_Throws()
    {
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadProcessResult,
            """{"valid":true,"rendered":"H","renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},"suggestionsFor":{"audience":null}}"""));
    }

    [Fact]
    public void ParseProcessResult_UndeclaredRecognitionRole_KeepsTheToken()
    {
        // Responses are open: a role a newer server adds keeps the rest of the
        // recognition account readable.
        var result = ResultParser.Parse(WireReader.ReadProcessResult,
            """{"valid":true,"inputWasValid":true,"rendered":"H","renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},"recognition":{"status":"complete","role":"segment","unmatched":[],"corrections":[]},"assertions":[],"errors":[],"warnings":[],"appliedFixes":[],"proposedFixes":[],"notices":[]}""");
        Assert.Equal("segment", result.Recognition!.Role.ToString());
        Assert.False(result.Recognition.Role!.Value.IsKnown);
    }

    [Fact]
    public void ParseValidateResult_CarriesTheReaderAnswerAndNoAuthoringMembers()
    {
        var result = ResultParser.Parse(WireReader.ReadValidateResult, """
            { "assertions": [ { "categoryId": "level", "conceptId": "CONFIDENTIAL", "confidence": "certain", "source": "parse" } ],
              "valid": true, "inputWasValid": true, "errors": [], "warnings": [], "appliedFixes": [],
              "rendered": "CONF // PARTNERS",
              "assessment": { "emitted": [ { "conceptId": "CONFIDENTIAL", "categoryId": "level" } ], "omitted": [], "collapsed": [], "conflicts": [], "unrepresentable": [] },
              "recognition": { "status": "complete", "inputFormat": "sensitivity/short", "role": "part", "scope": "sensitivity", "unmatched": [] },
              "notices": [] }
            """);

        Assert.True(result.Valid);
        Assert.True(result.InputWasValid);
        Assert.Equal("CONF // PARTNERS", result.Rendered);
        Assert.Equal("CONFIDENTIAL", Assert.Single(result.Assessment.Emitted).ConceptId);
        Assert.Equal("sensitivity/short", result.Recognition!.InputFormat);
        Assert.Equal(ProcessingRole.Part, result.Recognition.Role);
        Assert.Empty(result.Recognition.Unmatched);
    }

    [Fact]
    public void ParseValidateResult_NonObjectRoot_Throws()
    {
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadValidateResult, "[]"));
    }

    [Fact]
    public void ParseProcessResult_WithChangesAndFixes_ConstructsTypedRecords()
    {
        const string json = """
            {
              "valid": true,
              "rendered": "RS/AR",
              "renders": {},
              "assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},
              "inputWasValid": true,
              "assertions": [],
              "errors": [],
              "warnings": [],
              "notices": [],
              "appliedFixes": [{
                "kind":"rule","ruleId": "supersede-1",
                "action": "replace",
                "adds": [{"conceptId": "RS", "categoryId": "level"}],
                "removes": [{"conceptId": "S", "categoryId": "level"}],
                "triggerConceptIds": ["AR"],
                "message": "RS supersedes S"
              }],
              "proposedFixes": [{
                "resolves":["e1"],
                "message": "Add AR to satisfy the handling rule",
                "rendered": "RS/AR",
                "keeps": [{"conceptId": "RS", "categoryId": "level"}, {"conceptId": "AR", "categoryId": "handling"}],
                "adds": [{"conceptId": "AR", "categoryId": "handling"}],
                "removes": [{"conceptId": "S", "categoryId": "level"}]
              }]
            }
            """;
        var r = ResultParser.Parse(WireReader.ReadProcessResult, json);

        Assert.Single(r.AppliedFixes);
        var applied = r.AppliedFixes[0];
        Assert.Equal("supersede-1", applied.RuleId);
        Assert.Equal(ChangeAction.Replace, applied.Action);
        Assert.NotNull(applied.Adds);
        Assert.Equal(new AssertionReference(conceptId: "RS", categoryId: "level"), Assert.Single(applied.Adds!));
        Assert.NotNull(applied.Removes);
        Assert.Equal(new AssertionReference(conceptId: "S", categoryId: "level"), Assert.Single(applied.Removes!));
        Assert.Equal(new[] { "AR" }, applied.TriggerConceptIds);
        Assert.Equal("RS supersedes S", applied.Message);

        Assert.Single(r.ProposedFixes);
        var proposed = r.ProposedFixes[0];
        Assert.Equal("Add AR to satisfy the handling rule", proposed.Message);
        Assert.Equal("RS/AR", proposed.Rendered);
        Assert.Equal(2, proposed.Keeps.Count);
        Assert.Equal(new AssertionReference(conceptId: "RS", categoryId: "level"), proposed.Keeps[0]);
        Assert.Equal(new AssertionReference(conceptId: "AR", categoryId: "handling"), proposed.Keeps[1]);
        Assert.Equal(new[] { new AssertionReference(conceptId: "AR", categoryId: "handling") }, proposed.Adds);
        Assert.Equal(new[] { new AssertionReference(conceptId: "S", categoryId: "level") }, proposed.Removes);
    }

    [Fact]
    public void ParseChange_AddedConceptThatIsNotAnObject_IsRefusedNamingTheElement()
    {
        using var doc = JsonDocument.Parse(
            """{"kind":"rule","ruleId":"r","action":"add","message":"m","adds":[{"conceptId":"RS","categoryId":"level"},7]}""");
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadChange, doc.RootElement));
        Assert.Equal("$.adds[1]", ex.Path);
    }

    [Fact]
    public void ParseExplanationTrace_ConstructsTypedRecords()
    {
        // What explain answers. No other result carries the trace.
        using var doc = JsonDocument.Parse("""
            {
              "input": "s//staff",
              "schemeId": "cedar-valley-protection",
              "rendered": "RS/AR",
              "entries": [{"stage": "repair", "action": "uppercase", "detail": "S -> uppercase", "conceptId": "S", "ruleId": "case-1", "triggerConceptIds": ["S"]}],
              "repairs": [{"ruleId": "case-1", "description": "normalize case", "before": "s", "after": "S", "cosmetic": true}],
              "inferences": [{"ruleId": "handling-1", "conceptId": "AR", "explanation": "AR from context"}],
              "validationErrors": [{"kind": "rule", "ruleId": "need-caveat", "message": "caveat required"}],
              "finalAssertions": [{"categoryId": "level", "conceptId": "RS", "confidence": "certain", "source": "parse"}]
            }
            """);
        var ex = ResultParser.Parse(WireReader.ReadExplanationTrace, doc.RootElement);
        Assert.Equal("s//staff", ex.Input);
        Assert.Equal("cedar-valley-protection", ex.SchemeId);
        Assert.Equal("RS/AR", ex.Rendered);
        Assert.Single(ex.Entries);
        Assert.Equal("repair", ex.Entries[0].Stage);
        Assert.Equal("uppercase", ex.Entries[0].Action);
        Assert.Equal(new[] { "S" }, ex.Entries[0].TriggerConceptIds);
        Assert.Single(ex.Repairs);
        Assert.True(ex.Repairs[0].Cosmetic);
        Assert.Single(ex.Inferences);
        Assert.Equal("AR", ex.Inferences[0].ConceptId);
        Assert.Single(ex.ValidationErrors);
        Assert.Equal("need-caveat", ex.ValidationErrors[0].RuleId);
        Assert.Single(ex.FinalAssertions);
        Assert.Equal(AssertionConfidence.Certain, ex.FinalAssertions[0].Confidence);
    }

    [Fact]
    public void ParseChange_UnknownAction_KeepsTheToken()
    {
        using var doc = JsonDocument.Parse("""
            {"kind":"rule","ruleId":"r","action":"obliterate","message":"m"}
            """);
        var change = ResultParser.Parse(WireReader.ReadChange, doc.RootElement);
        Assert.Equal(new ChangeAction("obliterate"), change.Action);
        Assert.False(change.Action.IsKnown);
        Assert.Equal("r", change.RuleId);
    }

    [Theory]
    [InlineData(
        "add", """{"kind":"rule","ruleId":"r1","action":"add","adds":[{"conceptId":"AR","categoryId":"handling"}],"message":"m"}""",
        true, false)]
    [InlineData(
        "remove", """{"kind":"rule","ruleId":"r1","action":"remove","removes":[{"conceptId":"S","categoryId":"level"}],"message":"m"}""",
        false, true)]
    [InlineData(
        "replace",
        """{"kind":"rule","ruleId":"r1","action":"replace","adds":[{"conceptId":"RS","categoryId":"level"}],"removes":[{"conceptId":"S","categoryId":"level"}],"message":"m"}""",
        true, true)]
    [InlineData("reorder", """{"kind":"rule","ruleId":"r1","action":"reorder","message":"m"}""", false, false)]
    public void ParseChange_EachAction_SetsOnlyTheFieldsThatActionUses(
        string action, string json, bool expectAdd, bool expectRemove)
    {
        using var doc = JsonDocument.Parse(json);
        var change = ResultParser.Parse(WireReader.ReadChange, doc.RootElement);

        Assert.Equal("r1", change.RuleId);
        Assert.Equal("m", change.Message);
        Assert.Equal(ChangeAction.Parse(action), change.Action);
        Assert.Equal(expectAdd, change.Adds is not null);
        Assert.Equal(expectRemove, change.Removes is not null);
    }

    [Fact]
    public void ParseProcessResult_RenderedExplicitNull_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadProcessResult,
            """{"valid":true,"inputWasValid":true,"rendered":null,"assertions":[],"errors":[],"warnings":[],"appliedFixes":[],"proposedFixes":[],"notices":[],"renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]}}"""));
        Assert.Equal("$.rendered", ex.Path);
    }
}

public class ResultParserSuggestionsTests
{
    [Fact]
    public void ParseSuggestions_ObjectWithoutSuggestionsKey_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadSuggestResult, """{"unrelated":"value","warnings":[]}""").Suggestions);
        Assert.Equal("$.suggestions", ex.Path);
    }

    [Fact]
    public void ParseSuggestions_ViewsGatedRequiresAndTheirDisplay_CarriedThrough()
    {
        const string json = """
            {
              "warnings": [],
              "suggestions":[{"kind":"concept","conceptId": "SO",
                "categoryId": "share",
                "label": "SO",
                "name": "Staff only",
                "description": "",
                "group": "Share",
                "order": 0,
                "selected": false,
                "views": {"default": "SO", "long": "STAFF ACCESS ONLY"},
                "gated": true,
                "requires": [{"conceptId":"team-blocker","display":"TEAM BLOCKER"}]
              }]
            }
            """;
        var result = ResultParser.Parse(WireReader.ReadSuggestResult, json).Suggestions;

        Assert.Single(result);
        var row = Assert.IsType<ConceptSuggestion>(result[0]);
        Assert.Equal("STAFF ACCESS ONLY", row.Views["long"]);
        Assert.True(row.Gated);
        Assert.Equal(new SuggestionRequirement("team-blocker", "TEAM BLOCKER"), Assert.Single(row.Requires!));
    }

    [Fact]
    public void ParseSuggestions_GatedRequiresAbsent_YieldNull()
    {
        var result = ResultParser.Parse(WireReader.ReadSuggestResult,
            """{"warnings":[],"suggestions":[{"kind":"concept","conceptId":"U","categoryId":"c","label":"U","name":"U","description":"","group":"G","order":0,"selected":false,"views":{"default":"U"}}]}""");

        var row = Assert.IsType<ConceptSuggestion>(Assert.Single(result.Suggestions));
        Assert.Null(row.Gated);
        Assert.Null(row.Requires);
    }
}

public class ResultParserAggregateResultTests
{
    [Fact]
    public void ParseAggregateResult_PopulatedErrorsAndWarnings_KeepsEveryEntry()
    {
        const string json = """
            {
              "valid": false,
              "rendered": "S",
              "assertions": [],
              "appliedFixes": [],
              "proposedFixes": [],
              "notices": [],
              "errors": [{"id":"e1","kind":"C2","message":"constraint fail"}],
              "warnings": [{"kind":"rule","message":"note"}]
            }
            """;
        var result = ResultParser.Parse(WireReader.ReadAggregateResult, json);

        Assert.False(result.Valid);
        Assert.Single(result.Errors);
        Assert.Equal("C2", result.Errors[0].Kind);
        Assert.Single(result.Warnings);
        Assert.Equal(WarningKind.Rule, result.Warnings[0].Kind);
    }

    [Fact]
    public void ParseAggregateResult_EmptyCollections_ReadAsEmpty()
    {
        var result = ResultParser.Parse(WireReader.ReadAggregateResult, """{"valid":true,"rendered":"H","assertions":[],"errors":[],"warnings":[],"appliedFixes":[],"proposedFixes":[],"notices":[]}""");

        Assert.True(result.Valid);
        Assert.Equal("H", result.Rendered);
        Assert.Empty(result.Assertions);
        Assert.Empty(result.Errors);
        Assert.Empty(result.Warnings);
        Assert.Empty(result.AppliedFixes);
        Assert.Empty(result.Notices);
        Assert.Null(result.DisplayColor);
    }

    [Fact]
    public void ParseAggregateResult_CarriesTheDisplayColor()
    {
        var result = ResultParser.Parse(WireReader.ReadAggregateResult,
            """{"valid":true,"rendered":"H","assertions":[],"errors":[],"warnings":[],"appliedFixes":[],"proposedFixes":[],"notices":[],"displayColor":{"background":"#c62828","text":"#ffffff"}}""");

        Assert.Equal(new ConceptColor(background: "#c62828", text: "#ffffff"), result.DisplayColor);
    }

    [Fact]
    public void ParseAggregateResult_WithFixes_ConstructsTypedRecords()
    {
        const string json = """
            {
              "valid": true,
              "rendered": "H",
              "assertions": [],
              "errors": [],
              "warnings": [],
              "notices": [],
              "appliedFixes": [{"kind":"rule","ruleId":"r","action":"reorder","message":"reordered"}],
              "proposedFixes": [{"message":"drop B","rendered":"H","keeps":[],"adds":[],"removes":[{"conceptId":"B","categoryId":"cat"}]}]
            }
            """;
        var r = ResultParser.Parse(WireReader.ReadAggregateResult, json);

        Assert.Equal(ChangeAction.Reorder, r.AppliedFixes[0].Action);
        Assert.Equal("reordered", Assert.Single(r.AppliedFixes).Message);
    }
}

public class ResultParserScanMatchesTests
{
    [Fact]
    public void ParseScanMatches_RegionWithoutItsOffsets_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadScanResult,
            """[{"marking":"H","type":"marking","wrapped":false,"role":"part","validation":""" + ValidateBody + "}]"));
        Assert.Equal("$[0].span", ex.Path);
    }

    [Fact]
    public void ParseScanMatches_NullMarkingAndType_AreRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadScanResult,
            """[{"marking":null,"type":null,"start":0,"end":1,"wrapped":false,"role":"part","validation":""" + ValidateBody + "}]"));
        Assert.Equal("$[0].marking", ex.Path);
    }

    private const string ValidateBody =
        """{"assertions":[],"valid":true,"inputWasValid":true,"errors":[],"warnings":[],"appliedFixes":[],"rendered":"","notices":[],"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]}}""";

    [Fact]
    public void ParseScanMatches_NoResultField_Throws()
    {
        // Each region carries what validate answers for it. Standing in an empty
        // valid result for a missing one would report a marking nobody judged
        // as valid, so a region without one is malformed.
        Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadScanResult,
            """[{"marking":"H","span":{"start":0,"end":1},"proposedFixes":[],"defaultOutputFormat":"marking","wrapped":false,"role":"whole"}]"""));
    }

    [Fact]
    public void ParseScanMatches_WrappedPart_CarriesInnerTypeAndRecognition()
    {
        // The scan instance the contract publishes: a part found in a wrapper,
        // read as the part view and written in it.
        var matches = ResultParser.ParseList(WireReader.ReadScanResult, """
            [ { "marking": "(CONF // PARTNERS)", "span":{"start":0,"end":18},"proposedFixes":[],"defaultOutputFormat": "sensitivity/short", "wrapped": true,
                "inner": "CONF // PARTNERS", "role": "part",
                "validation": { "assertions": [], "valid": true, "inputWasValid": true, "errors": [], "warnings": [], "appliedFixes": [],
                            "rendered": "CONF // PARTNERS", "assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},
                            "recognition": { "status": "complete", "inputFormat": "sensitivity/short", "role": "part", "scope": "sensitivity", "unmatched": [] },
                            "notices": [] } } ]
            """);

        var match = Assert.Single(matches);
        Assert.Equal("CONF // PARTNERS", match.Inner);
        Assert.Equal("sensitivity/short", match.DefaultOutputFormat);
        Assert.Equal(ProcessingRole.Part, match.Role);
        Assert.Equal("sensitivity/short", match.Validation.Recognition!.InputFormat);
        Assert.Equal(ProcessingRole.Part, match.Validation.Recognition.Role);
    }

    [Fact]
    public void ParseScanMatches_NoInner_StaysNull()
    {
        var matches = ResultParser.ParseList(WireReader.ReadScanResult,
            """[{"marking":"H","span":{"start":0,"end":1},"proposedFixes":[],"defaultOutputFormat":"marking","wrapped":false,"role":"whole","validation":""" + ValidateBody + "}]");
        Assert.Null(Assert.Single(matches).Inner);
    }

    [Fact]
    public void ParseScanMatches_MissingRole_ThrowsOnClosedRequiredEnum()
    {
        // role is wire-required and closed; its absence is malformed
        // input, not a value to default.
        Assert.ThrowsAny<Exception>(() => ResultParser.ParseList(WireReader.ReadScanResult,
            """[{"marking":"H","span":{"start":0,"end":1},"proposedFixes":[],"defaultOutputFormat":"marking","wrapped":false}]"""));
    }
}

public class ResultParserGuideRuleTests
{
    [Fact]
    public void ParseGuideRule_WithCategoryAndDescription_CarriesBoth()
    {
        using var doc = JsonDocument.Parse("""
            {"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule","outcome":{},"category":"level","description":"The level rule"}
            """);
        var rule = ResultParser.Parse(WireReader.ReadGuideRule, doc.RootElement);

        Assert.Equal("level", rule.Category);
        Assert.Equal("The level rule", rule.Description);
    }

    [Fact]
    public void ParseGuideRule_RequiredMembersOnly_LeavesOptionalTextNull()
    {
        using var doc = JsonDocument.Parse("""{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule 1","outcome":{}}""");
        var rule = ResultParser.Parse(WireReader.ReadGuideRule, doc.RootElement);

        Assert.Equal("r1", rule.Rule.RuleId);
        Assert.Equal("Rule 1", rule.Name);
        Assert.Null(rule.Category);
        Assert.Null(rule.Description);
    }

    [Fact]
    public void ParseGuideRule_NullReference_AreRefused()
    {
        using var doc = JsonDocument.Parse("""{"rule":null,"name":"Chosen rule","outcome":{}}""");
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadGuideRule, doc.RootElement));
        Assert.Equal("$.rule", ex.Path);
    }

    [Fact]
    public void ParseGuideRule_FullPayload_CarriesOutcomeOverridesRationale()
    {
        using var doc = JsonDocument.Parse("""
            {
              "rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},
              "name": "IP addresses",
              "outcome": {"rendered": "H//NETINT"},
              "overrides": [{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r0","ruleDigest":"sha256:r0"}],
              "rationale": "Internal addressing reveals network topology."
            }
            """);
        var rule = ResultParser.Parse(WireReader.ReadGuideRule, doc.RootElement);

        Assert.Equal("H//NETINT", rule.Outcome.Rendered);
        Assert.Equal("r0", Assert.Single(rule.Overrides!).RuleId);
        Assert.Equal("Internal addressing reveals network topology.", rule.Rationale);
    }

    [Fact]
    public void ParseGuideRule_OptionalRuleFieldsAbsent_YieldNull()
    {
        using var doc = JsonDocument.Parse("""{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule 1","outcome":{}}""");
        var rule = ResultParser.Parse(WireReader.ReadGuideRule, doc.RootElement);

        Assert.Null(rule.Outcome.Rendered);
        Assert.Null(rule.Overrides);
        Assert.Null(rule.Rationale);
    }
}

public class ResultParserGuideScanResultsTests
{
    [Fact]
    public void ParseGuideScanResults_SpanWithAllFields_CarriesEachField()
    {
        const string json = """
            [{
              "rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Confidential","outcome":{},
              "matchedKeywords": ["confidential"],
              "spans": [{"span":{"start":0,"end":12},"label":"confidential"}],
              "guideId": "guide-1"
            }]
            """;
        var results = ResultParser.ParseList(WireReader.ReadGuideScanResult, json);

        Assert.Single(results);
        Assert.Single(results[0].Spans);
        Assert.Equal(12, results[0].Spans[0].Span.End);
        Assert.Equal("confidential", results[0].Spans[0].Label);
        Assert.Equal(0, results[0].Spans[0].Span.Start);
    }

    [Fact]
    public void ParseGuideScanResults_SpanMissingItsEnd_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadGuideScanResult,
            """[{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule","outcome":{},"guideId":"g1","matchedKeywords":[],"spans":[{"span":{"start":1}}]}]"""));
        Assert.Equal("$[0].spans[0].span.end", ex.Path);
    }

    [Fact]
    public void ParseGuideScanResults_GuideIdNull_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadGuideScanResult,
            """[{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule","outcome":{},"matchedKeywords":[],"guideId":null,"spans":[]}]"""));
        Assert.Equal("$[0].guideId", ex.Path);
    }

    [Fact]
    public void ParseGuideScanResults_GuideIdAbsent_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadGuideScanResult,
            """[{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule","outcome":{},"matchedKeywords":[],"spans":[]}]"""));
        Assert.Equal("$[0].guideId", ex.Path);
    }

    [Fact]
    public void ParseGuideScanResults_NullMatchedKeyword_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadGuideScanResult,
            """[{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule","outcome":{},"guideId":"g1","matchedKeywords":[null,"visible"],"spans":[]}]"""));
        Assert.Equal("$[0].matchedKeywords[0]", ex.Path);
        Assert.Contains("must be a string", ex.Message);
    }

    [Fact]
    public void ParseGuideScanResults_NoRuleField_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadGuideScanResult,
            """[{"guideId":"g1","name":"Named rule","outcome":{},"matchedKeywords":[],"spans":[]}]"""));
        Assert.Equal("$[0].rule", ex.Path);
    }
}

public class ResultParserEvaluationResultTests
{
    [Fact]
    public void ParseEvaluationResult_WithActiveComputedRules_KeepsEveryRule()
    {
        const string json = """
            {
              "targets":[{"scheme":{"kind":"scheme","id":"scheme-a","version":"1.0.0"},"rendered":"H","effectiveMarkings":["H"]}],
              "selectedRules": [],
              "activeComputedRules": [{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"cr1","ruleDigest":"sha256:cr1"},"name":"Computed","outcome":{}}],
              "breakdown": [],
              "contributingBreakdown": []
            }
            """;
        var result = ResultParser.Parse(WireReader.ReadEvaluationResult, json);

        Assert.Single(result.ActiveComputedRules);
        Assert.Equal("cr1", result.ActiveComputedRules[0].Rule.RuleId);
        Assert.Equal("Computed", result.ActiveComputedRules[0].Name);
    }

    [Fact]
    public void ParseEvaluationResult_SparseJson_IsRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadEvaluationResult, """{"targets":[{"scheme":{"kind":"scheme","id":"scheme-a","version":"1.0.0"},"rendered":"M","effectiveMarkings":[]}]}"""));
        Assert.Equal("$.selectedRules", ex.Path);
    }

    [Fact]
    public void ParseEvaluationResult_EmptyCollections_ReadAsEmpty()
    {
        var result = ResultParser.Parse(WireReader.ReadEvaluationResult,
            """{"targets":[{"scheme":{"kind":"scheme","id":"scheme-a","version":"1.0.0"},"rendered":"M","effectiveMarkings":[]}],"selectedRules":[],"activeComputedRules":[],"breakdown":[],"contributingBreakdown":[]}""");

        Assert.Equal("M", Assert.Single(result.Targets).Rendered);
        Assert.Empty(result.SelectedRules);
        Assert.Empty(result.ActiveComputedRules);
        Assert.Empty(Assert.Single(result.Targets).EffectiveMarkings);
        Assert.Empty(result.Breakdown);
        Assert.Empty(result.ContributingBreakdown);
    }

    [Fact]
    public void ParseEvaluationResult_WithBreakdown_ReadsQualifiedRuleReferences()
    {
        const string json = """
            {
              "targets":[{"scheme":{"kind":"scheme","id":"scheme-a","version":"1.0.0"},"rendered":"H","effectiveMarkings":["H"]},{"scheme":{"kind":"scheme","id":"scheme-b","version":"1.0.0"},"rendered":"HIGH","effectiveMarkings":["HIGH"]}],
              "selectedRules": [],
              "activeComputedRules": [],
              "breakdown": [{
                "isComputed": true,
                "wasOverridden": true,
                "overriddenBy": {"artifact": {"kind": "guide", "id": "g", "version": "1.0.0"}, "ruleId": "rule-x", "ruleDigest": "sha256:rx"},
                "rule": {"artifact": {"kind": "guide", "id": "g", "version": "1.0.0"}, "ruleId": "r1", "ruleDigest": "sha256:r1"},
                "outcome": {"rendered": "H"}
              }],
              "contributingBreakdown": [{
                "isComputed": false,
                "wasOverridden": false,
                "rule": {"artifact": {"kind": "guide", "id": "g", "version": "1.0.0"}, "ruleId": "r2", "ruleDigest": "sha256:r2"},
                "outcome": {"rendered": "L"}
              }]
            }
            """;
        var r = ResultParser.Parse(WireReader.ReadEvaluationResult, json);

        Assert.Equal("HIGH", Assert.Single(r.Targets, target => target.Scheme.Id == "scheme-b").Rendered);
        Assert.Single(r.Breakdown);
        var b = r.Breakdown[0];
        Assert.True(b.IsComputed);
        Assert.True(b.WasOverridden);
        Assert.Equal(("rule-x", "sha256:rx", "g"), (b.OverriddenBy!.RuleId, b.OverriddenBy.RuleDigest, b.OverriddenBy.Artifact.Id));
        Assert.Equal(("r1", "sha256:r1"), (b.Rule.RuleId, b.Rule.RuleDigest));
        // The outcome stays opaque JSON, as it does on a guide rule.
        Assert.Equal("H", b.Outcome.Rendered);

        Assert.Single(r.ContributingBreakdown);
        Assert.False(r.ContributingBreakdown[0].IsComputed);
        Assert.Null(r.ContributingBreakdown[0].OverriddenBy);
    }

    [Fact]
    public void ParseEvaluationResults_MultipleItems_ParsesEachInOrder()
    {
        const string json = """
            [
              {
                "targets":[{"scheme":{"kind":"scheme","id":"scheme-a","version":"1.0.0"},"rendered":"H","effectiveMarkings":["H"]}],
                "selectedRules": [{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"R1","outcome":{}}],
                "activeComputedRules": [],
                "breakdown": [],
                "contributingBreakdown": []
              },
              {
                "targets":[{"scheme":{"kind":"scheme","id":"scheme-a","version":"1.0.0"},"rendered":"L","effectiveMarkings":["L"]}],
                "selectedRules": [],
                "activeComputedRules": [],
                "breakdown": [],
                "contributingBreakdown": []
              }
            ]
            """;
        var results = ResultParser.ParseList(WireReader.ReadEvaluationResult, json);

        Assert.Equal(2, results.Count);
        Assert.Equal("H", Assert.Single(results[0].Targets).Rendered);
        Assert.Equal("scheme-a", Assert.Single(results[0].Targets).Scheme.Id);
        Assert.Equal("L", Assert.Single(results[1].Targets).Rendered);
    }

    [Fact]
    public void ParseEvaluationResults_EmptyArray_ReturnsEmpty()
    {
        var results = ResultParser.ParseList(WireReader.ReadEvaluationResult, "[]");

        Assert.Empty(results);
    }
}

public class ResultParserAccessDecisionTests
{
    [Fact]
    public void ParseAccessDecision_RuleMissingRequiredFields_Throws()
    {
        Assert.ThrowsAny<JsonException>(() => ResultParser.Parse(WireReader.ReadAccessDecision,
            """{"granted":false,"rules":[{"granted":false}]}"""));
    }

    [Fact]
    public void ParseAccessDecision_NoRulesProperty_Throws()
    {
        Assert.ThrowsAny<JsonException>(() => ResultParser.Parse(WireReader.ReadAccessDecision, """{"granted":true}"""));
    }
}

// ---------------------------------------------------------------------------
// A required scalar sent as an explicit null is a missing member, not a zero.
// GetDouble/GetInt32/GetBoolean would throw on the null; the refusal names it.
// ---------------------------------------------------------------------------

public class ResultParserExplicitNullScalarTests
{
    [Fact]
    public void ParseSuggestions_NullSelectedAndOrder_AreRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadSuggestResult,
            """{"warnings":[],"suggestions":[{"kind":"concept","conceptId":"x","categoryId":"c","label":"L","name":"X","description":"","group":"G","views":{"default":"X"},"selected":null,"order":null}]}"""));
        Assert.Equal("$.suggestions[0].selected", ex.Path);
    }
}

// ---------------------------------------------------------------------------
// Malformed shapes. A required list that arrives as JSON null or as the wrong
// kind entirely is refused, and a root that is not an array is reported as a
// JsonException rather than an InvalidOperationException from the enumerator.
// Optional members of the wrong kind are the parser's to tolerate.
// ---------------------------------------------------------------------------

public class ResultParserMalformedShapeTests
{
    [Theory]
    [InlineData("warnings", "null")]
    [InlineData("assertions", "null")]
    [InlineData("errors", "null")]
    [InlineData("appliedFixes", "null")]
    [InlineData("proposedFixes", "null")]
    [InlineData("notices", "null")]
    [InlineData("warnings", "\"none\"")]
    [InlineData("notices", "\"none\"")]
    public void ParseProcessResult_RequiredListThatIsNullOrNotAnArray_IsRefused(string member, string value)
    {
        var lists = new[] { "warnings", "assertions", "errors", "appliedFixes", "proposedFixes", "notices" }
            .Select(name => $"\"{name}\":{(name == member ? value : "[]")}");
        var json = """{"valid":true,"inputWasValid":true,"rendered":"LOW","renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},""" + string.Join(",", lists) + "}";

        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadProcessResult, json));
        Assert.Equal($"$.{member}", ex.Path);
    }

    [Fact]
    public void ParseProcessResult_WrongTypedVerdicts_AreRefused()
    {
        // A verdict read as false because it was malformed would be a wrong
        // answer, so neither a wrong type nor a null is defaulted.
        const string tail = ""","renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]}}""";
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadProcessResult, """{"valid":"yes","inputWasValid":true""" + tail));
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadProcessResult, """{"valid":true,"inputWasValid":null""" + tail));
    }

    [Theory]
    [InlineData("""{"valid":true,"renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]}}""")]
    [InlineData("""{"inputWasValid":true,"renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]}}""")]
    public void ParseProcessResult_MissingVerdict_IsRefused(string json) =>
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadProcessResult, json));

    [Fact]
    public void ParseAggregateResult_NullListFields_AreRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadAggregateResult,
            """{"valid":true,"rendered":"LOW","assertions":null,"errors":[],"warnings":[],"appliedFixes":[],"proposedFixes":[],"notices":[]}"""));
        Assert.Equal("$.assertions", ex.Path);
    }

    [Fact]
    public void ParseProcessResult_NoticeMissingItsRequiredFields_IsRefusedAtDepth()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadProcessResult,
            """{"valid":true,"inputWasValid":true,"rendered":"LOW","renders":{},"assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},"assertions":[],"errors":[],"warnings":[],"appliedFixes":[],"proposedFixes":[],"notices":[{"conceptId":"LEVEL_HIGH"}]}"""));
        Assert.Equal("$.notices[0].conceptName", ex.Path);
    }

    [Fact]
    public void ParseEvaluationResult_NullRuleLists_AreRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadEvaluationResult,
            """{"targets":[{"scheme":{"kind":"scheme","id":"scheme-a","version":"1.0.0"},"rendered":"LOW","effectiveMarkings":["LOW"]}],"selectedRules":null,"activeComputedRules":null,"breakdown":null}"""));
        Assert.Equal("$.selectedRules", ex.Path);
    }

    [Fact]
    public void ParseGuideScanResults_NullSpansAndKeywords_AreRefused()
    {
        var ex = Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadGuideScanResult,
            """[{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule","outcome":{},"guideId":"g1","matchedKeywords":null,"spans":null}]"""));
        Assert.Equal("$[0].matchedKeywords", ex.Path);
    }

    [Fact]
    public void ParseScanMatches_NonArrayRoot_ThrowsJsonException()
    {
        Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadScanResult, """{"matches":[]}"""));
    }

    [Fact]
    public void ParseGuideScanResults_NonArrayRoot_ThrowsJsonException()
    {
        Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadGuideScanResult, """{"results":[]}"""));
    }

    [Fact]
    public void ParseEvaluationResults_NonArrayRoot_ThrowsJsonException()
    {
        Assert.Throws<JsonException>(() => ResultParser.ParseList(WireReader.ReadEvaluationResult, """{"results":[]}"""));
    }

    [Fact]
    public void ParseScanMatches_NestedResult_IsCarriedThrough()
    {
        var matches = ResultParser.ParseList(WireReader.ReadScanResult,
            """[{"role":"whole","marking":"LOW","span":{"start":0,"end":3},"proposedFixes":[],"defaultOutputFormat":"banner","wrapped":false,"validation":{"assertions":[],"errors":[],"warnings":[],"appliedFixes":[],"notices":[],"rendered":"LOW","assessment":{"emitted":[],"omitted":[],"collapsed":[],"conflicts":[],"unrepresentable":[]},"valid":true,"inputWasValid":true}}]""");

        Assert.Single(matches);
        Assert.Equal("LOW", matches[0].Validation.Rendered);
        Assert.True(matches[0].Validation.Valid);
        Assert.Empty(matches[0].Validation.Warnings);
    }

    [Fact]
    public void ParseSuggestions_MalformedRequirementIsRefused()
    {
        var error = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadSuggestResult,
            """{"warnings":[],"suggestions":[{"kind":"concept","conceptId":"c1","categoryId":"c","label":"C1","name":"C1","description":"","group":"G","order":0,"selected":false,"views":{"default":"C1"},"requires":[{"conceptId":"c2"}]}]}"""));
        Assert.Equal("$.suggestions[0].requires[0].display", error.Path);
    }

    [Fact]
    public void ParseChange_NonStringTriggerConceptIdsElement_IsRefused()
    {
        using var doc = JsonDocument.Parse(
            """{"kind":"rule","ruleId":"r1","action":"add","message":"m","triggerConceptIds":[{},"c2"]}""");
        var error = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadChange, doc.RootElement));
        Assert.Equal("$.triggerConceptIds[0]", error.Path);
    }

    [Fact]
    public void ParseTraceEntry_NonStringTriggerConceptIdsElement_IsRefused()
    {
        using var doc = JsonDocument.Parse(
            """{"stage":"evaluate","action":"match","detail":"d","triggerConceptIds":[["nested"],"c2"]}""");
        var error = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadTraceEntry, doc.RootElement));
        Assert.Equal("$.triggerConceptIds[0]", error.Path);
    }

    [Fact]
    public void ParseGuideRule_NonStringOverridesElement_IsRefused()
    {
        using var doc = JsonDocument.Parse("""{"rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"r1","ruleDigest":"sha256:r1"},"name":"Rule","outcome":{},"overrides":[7,"r2"]}""");
        var error = Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadGuideRule, doc.RootElement));
        Assert.Equal("$.overrides[0]", error.Path);
    }
}
