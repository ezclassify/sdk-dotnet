using System.Text.Json;
using Xunit;

namespace EzClassify.Tests;

/// <summary>Happy-path wire payloads through ResultParser: each op's canonical response parses into the expected record values.</summary>
public class ResultParserTests
{
    [Fact]
    public void ParseProcessResult_ValidJson_ReturnsExpected()
    {
        const string json = """
            {
              "valid": true,
              "rendered": "H",
              "renders": {
                "banner": { "rendered": "H", "assessment": { "emitted": [{ "conceptId": "LEVEL_HIGH", "categoryId": "level", "value": "A&B" }], "omitted": [], "collapsed": [], "conflicts": [], "unrepresentable": [] } },
                "part": { "rendered": "(H)", "assessment": { "emitted": [], "omitted": [], "collapsed": [], "conflicts": [], "unrepresentable": [] } }
              },
              "assessment": { "emitted": [{ "conceptId": "LEVEL_HIGH", "categoryId": "level" }], "omitted": [], "collapsed": [], "conflicts": [], "unrepresentable": [] },
              "recognition": {
                "status": "partial",
                "inputFormat": "marking/banner",
                "role": "whole",
                "scope": "marking",
                "unmatched": [{"span":{"start":3,"end":4},"text": "?" }],
                "corrections": [{"span":{"start":0,"end":2},"original": "hi", "replacement": "H", "reason": "alias" }]
              },
              "inputWasValid": true,
              "assertions": [
                { "conceptId": "LEVEL_HIGH", "categoryId": "level", "confidence": "certain", "source": "parse" }
              ],
              "errors": [],
              "warnings": [],
              "appliedFixes": [],
              "proposedFixes": [],
              "notices": [
                { "conceptId": "LEVEL_HIGH", "conceptName": "Level High", "type": "handling", "text": "Handle per policy", "required": true }
              ]
            }
            """;
        var result = ResultParser.Parse(WireReader.ReadProcessResult, json);
        Assert.True(result.Valid);
        Assert.Equal("H", result.Rendered);
        Assert.Equal("(H)", result.Renders["part"].Rendered);
        Assert.Equal("LEVEL_HIGH", Assert.Single(result.Assessment.Emitted).ConceptId);
        Assert.Equal(RecognitionStatus.Partial, result.Recognition!.Status);
        // For a scheme that declares surfaces, the view the text was read as.
        Assert.Equal("marking/banner", result.Recognition.InputFormat);
        Assert.Equal(ProcessingRole.Whole, result.Recognition.Role);
        Assert.Equal("marking", result.Recognition.Scope);
        Assert.Equal("?", Assert.Single(result.Recognition.Unmatched).Text);
        Assert.Equal(RecognitionCorrectionReason.Alias, Assert.Single(result.Recognition.Corrections).Reason);
        Assert.Equal("A&B", result.Renders["banner"].Assessment.Emitted[0].Value);
        Assert.True(result.InputWasValid);
        Assert.Single(result.Assertions);
        Assert.Equal("LEVEL_HIGH", result.Assertions[0].ConceptId);
        Assert.Single(result.Notices);
        Assert.Equal("LEVEL_HIGH", result.Notices[0].ConceptId);
        Assert.Equal("Level High", result.Notices[0].ConceptName);
        Assert.Equal("handling", result.Notices[0].Type.ToWire());
        Assert.Equal("Handle per policy", result.Notices[0].Text);
        Assert.True(result.Notices[0].Required);
    }

    [Fact]
    public void ParseSuggestions_EnvelopeResponse_ReturnsList()
    {
        const string json = """
            {
              "suggestions":[{"kind":"concept","conceptId": "LEVEL_HIGH", "label": "H", "categoryId": "level", "description": "Level High", "group": "Level", "name": "Level High", "views": { "default": "H" }, "order": 3, "selected": false }
              ],
              "warnings": []
            }
            """;
        var suggestions = ResultParser.Parse(WireReader.ReadSuggestResult, json).Suggestions;
        Assert.Single(suggestions);
        Assert.Equal("LEVEL_HIGH", Assert.IsType<ConceptSuggestion>(suggestions[0]).ConceptId);
        Assert.Equal("H", Assert.IsType<ConceptSuggestion>(suggestions[0]).Label);
    }

    [Fact]
    public void ParseAggregateResult_ExplainsTheCategoryResult()
    {
        var result = ResultParser.Parse(WireReader.ReadAggregateResult, """
            {
              "valid":true, "rendered":"LOCAL", "assertions":[], "errors":[], "warnings":[],
              "appliedFixes":[], "proposedFixes":[], "notices":[],
              "explanations":[{"categoryId":"release", "reason":"No common recipients.", "concepts":["LOCAL"]}]
            }
            """);
        var decision = Assert.Single(result.Explanations!);
        Assert.Equal("release", decision.CategoryId);
        Assert.Equal("LOCAL", Assert.Single(decision.Concepts!));
        Assert.Equal("No common recipients.", decision.Reason);
    }

    [Fact]
    public void ParseAggregateResult_ValidJson_ReturnsExpected()
    {
        const string json = """
            {
              "valid": true,
              "rendered": "H",
              "assertions": [
                { "conceptId": "LEVEL_HIGH", "categoryId": "level", "confidence": "certain", "source": "rollup" }
              ],
              "errors": [],
              "warnings": [],
              "appliedFixes": [],
              "proposedFixes": [],
              "notices": [
                { "conceptId": "LEVEL_HIGH", "conceptName": "Level High", "type": "handling", "text": "Handle per policy", "required": false }
              ]
            }
            """;
        var result = ResultParser.Parse(WireReader.ReadAggregateResult, json);
        Assert.True(result.Valid);
        Assert.Equal("H", result.Rendered);
        Assert.Single(result.Assertions);
        Assert.Single(result.Notices);
        Assert.Equal("LEVEL_HIGH", result.Notices[0].ConceptId);
        Assert.False(result.Notices[0].Required);
    }

    [Fact]
    public void ParseAccessDecision_Granted_ReturnsGranted()
    {
        const string json = """
            {
              "granted": true,
              "rules": [
                { "name": "Level Check", "outcome":"granted",
                  "rule":{"artifact":{"kind":"access","id":"a","version":"1.0.0"},"ruleId":"rule-1","ruleDigest":"sha256:r"} }
              ],
              "warnings": []
            }
            """;
        var decision = ResultParser.Parse(WireReader.ReadAccessDecision, json);
        Assert.True(decision.Granted);
        Assert.Single(decision.Rules);
        Assert.Equal(AccessRuleOutcome.Granted, decision.Rules[0].Outcome);
        Assert.Equal("rule-1", decision.Rules[0].Rule.RuleId);
    }

    [Fact]
    public void ParseGuideScanResults_FindsMatches()
    {
        const string json = """
            [
              {
                "rule":{"artifact":{"kind":"guide","id":"g1","version":"1.0.0"},"ruleId":"rule-1","ruleDigest":"sha256:rule-1"},"name":"Sensitivity Rule","outcome":{},
                "matchedKeywords": ["confidential"],
                "spans": [{"span":{"start":5,"end":16},"label": "confidential" }],
                "guideId": "guide-1"
              }
            ]
            """;
        var results = ResultParser.ParseList(WireReader.ReadGuideScanResult, json);
        Assert.Single(results);
        Assert.Equal("rule-1", results[0].Rule.RuleId);
        Assert.Contains("confidential", results[0].MatchedKeywords);
        Assert.Equal("guide-1", results[0].GuideId);
    }

    [Fact]
    public void UnreadMarksDistinguishAnUnevaluatedMarkFromAnEvaluatedMark()
    {
        var marks = ResultParser.ParseList(WireReader.ReadUnreadMark, """
            [
              {"text":"(X)","span":{"start":0,"end":3},"inner":"X","proposedFixes":[],"leading":true},
              {"text":"(Y)","span":{"start":3,"end":6},"inner":"Y","errors":[],"proposedFixes":[],"leading":false},
              {"text":"(Z)","span":{"start":6,"end":9},"inner":"Z","leading":false,
               "errors":[{"id":"e1","kind":"unmatched-token","message":"Unknown Z."}],
               "proposedFixes":[{"resolves":["e1"],"rendered":"H","message":"Choose H.",
                                 "adds":[],"keeps":[],"removes":[]}]}
            ]
            """);

        Assert.Null(marks[0].Errors);
        Assert.Empty(marks[1].Errors!);
        var error = Assert.Single(marks[2].Errors!);
        Assert.Equal(error.Id, Assert.Single(Assert.Single(marks[2].ProposedFixes).Resolves));
    }

    [Fact]
    public void SuggestionKindIdentifiesTheOperationForEachRow()
    {
        var result = ResultParser.Parse(WireReader.ReadSuggestResult, """
            {"warnings":[],"suggestions":[
                {"kind":"concept","categoryId":"level","conceptId":"A","group":"Level","label":"A",
                 "name":"A","description":"","views":{},"selected":false,"order":2},
                {"kind":"preset","presetId":"staff","label":"Staff","name":"Staff","description":"","group":"Staff"}
            ]}
            """);
        Assert.Equal(2, Assert.IsType<ConceptSuggestion>(result.Suggestions[0]).Order);
        Assert.Equal("staff", Assert.IsType<PresetSuggestion>(result.Suggestions[1]).PresetId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void DenialsMustExplainTheDecision(string? reason)
    {
        var body = JsonSerializer.Serialize(new
        {
            outcome = "denied",
            rule = new { artifact = new { kind = "access", id = "a", version = "1.0.0" }, ruleId = "r", ruleDigest = "hash" },
            name = "Access",
            reason,
        });
        Assert.Throws<JsonException>(() => ResultParser.Parse(WireReader.ReadAccessRuleResult, body));
    }
}
