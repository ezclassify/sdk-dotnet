#nullable enable

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EzClassify;

/// <summary>Immutable artifact family.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ArtifactKind>))]
public readonly struct ArtifactKind : IEquatable<ArtifactKind>, IWireToken<ArtifactKind>
{
    private const string SchemeValue = "scheme";
    private const string LayerValue = "layer";
    private const string GuideValue = "guide";
    private const string AccessValue = "access";
    private const string ContextValue = "context";
    private const string CrosswalkValue = "crosswalk";

    private readonly string? _value;

    /// <summary>Wraps a wire token, whether or not this SDK declares it.</summary>
    /// <param name="value">The token exactly as it travels on the wire.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public ArtifactKind(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Scheme artifact.</summary>
    public static ArtifactKind Scheme { get; } = new(SchemeValue);

    /// <summary>Layer artifact.</summary>
    public static ArtifactKind Layer { get; } = new(LayerValue);

    /// <summary>Guide artifact.</summary>
    public static ArtifactKind Guide { get; } = new(GuideValue);

    /// <summary>Access-policy artifact.</summary>
    public static ArtifactKind Access { get; } = new(AccessValue);

    /// <summary>Context artifact.</summary>
    public static ArtifactKind Context { get; } = new(ContextValue);

    /// <summary>Crosswalk artifact.</summary>
    public static ArtifactKind Crosswalk { get; } = new(CrosswalkValue);

    /// <summary>Whether this version of the SDK declares the token. False for a value a newer server sent.</summary>
    public bool IsKnown => _value is SchemeValue or LayerValue or GuideValue or AccessValue or ContextValue or CrosswalkValue;

    /// <summary>Decode a token a caller supplies; only a declared artifact kind is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <returns>The declared value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a artifact kind this SDK declares.</exception>
    public static ArtifactKind Parse(string value) => WireToken.Parse<ArtifactKind>(value, "artifact kind");

    /// <summary>Decode a token a caller supplies without throwing; only a declared artifact kind is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <param name="result">The declared value, or <c>default</c> when the token is not declared.</param>
    /// <returns>True when <paramref name="value"/> is a declared token.</returns>
    public static bool TryParse(string? value, out ArtifactKind result) => WireToken.TryParse(value, out result);

    /// <summary>The wire token, exactly as it was received or constructed.</summary>
    /// <exception cref="InvalidOperationException">The value is <c>default(ArtifactKind)</c>, which carries no token.</exception>
    public string ToWire() => WireToken.Require(_value, nameof(ArtifactKind));

    /// <summary>The wire token; empty for <c>default(ArtifactKind)</c>.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public bool Equals(ArtifactKind other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ArtifactKind other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator ==(ArtifactKind left, ArtifactKind right) => left.Equals(right);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator !=(ArtifactKind left, ArtifactKind right) => !left.Equals(right);

    string? IWireToken<ArtifactKind>.Token => _value;

    ArtifactKind IWireToken<ArtifactKind>.FromToken(string value) => new(value);
}

/// <summary>Document response detail profile.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<DocumentResponseProfile>))]
public readonly struct DocumentResponseProfile : IEquatable<DocumentResponseProfile>, IWireToken<DocumentResponseProfile>
{
    private const string SummaryValue = "summary";
    private const string StandardValue = "standard";
    private const string FullValue = "full";

    private readonly string? _value;

    /// <summary>Wraps a wire token, whether or not this SDK declares it.</summary>
    /// <param name="value">The token exactly as it travels on the wire.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public DocumentResponseProfile(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Counts and semantic statuses only.</summary>
    public static DocumentResponseProfile Summary { get; } = new(SummaryValue);

    /// <summary>Default decision-ready detail.</summary>
    public static DocumentResponseProfile Standard { get; } = new(StandardValue);

    /// <summary>Complete evidence and breakdown detail.</summary>
    public static DocumentResponseProfile Full { get; } = new(FullValue);

    /// <summary>Whether this version of the SDK declares the token. False for a value a newer server sent.</summary>
    public bool IsKnown => _value is SummaryValue or StandardValue or FullValue;

    /// <summary>Decode a token a caller supplies; only a declared document response profile is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <returns>The declared value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a document response profile this SDK declares.</exception>
    public static DocumentResponseProfile Parse(string value) => WireToken.Parse<DocumentResponseProfile>(value, "document response profile");

    /// <summary>Decode a token a caller supplies without throwing; only a declared document response profile is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <param name="result">The declared value, or <c>default</c> when the token is not declared.</param>
    /// <returns>True when <paramref name="value"/> is a declared token.</returns>
    public static bool TryParse(string? value, out DocumentResponseProfile result) => WireToken.TryParse(value, out result);

    /// <summary>The wire token, exactly as it was received or constructed.</summary>
    /// <exception cref="InvalidOperationException">The value is <c>default(DocumentResponseProfile)</c>, which carries no token.</exception>
    public string ToWire() => WireToken.Require(_value, nameof(DocumentResponseProfile));

    /// <summary>The wire token; empty for <c>default(DocumentResponseProfile)</c>.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public bool Equals(DocumentResponseProfile other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is DocumentResponseProfile other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator ==(DocumentResponseProfile left, DocumentResponseProfile right) => left.Equals(right);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator !=(DocumentResponseProfile left, DocumentResponseProfile right) => !left.Equals(right);

    string? IWireToken<DocumentResponseProfile>.Token => _value;

    DocumentResponseProfile IWireToken<DocumentResponseProfile>.FromToken(string value) => new(value);
}

/// <summary>Source domain for an access-comparison operand.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<AccessOperandSource>))]
public readonly struct AccessOperandSource : IEquatable<AccessOperandSource>, IWireToken<AccessOperandSource>
{
    private const string SubjectValue = "subject";
    private const string ContextValue = "context";
    private const string AssertionValue = "assertion";
    private const string LiteralValue = "literal";

    private readonly string? _value;

    /// <summary>Wraps a wire token, whether or not this SDK declares it.</summary>
    /// <param name="value">The token exactly as it travels on the wire.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public AccessOperandSource(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Immutable subject data.</summary>
    public static AccessOperandSource Subject { get; } = new(SubjectValue);

    /// <summary>Relationship context data.</summary>
    public static AccessOperandSource Context { get; } = new(ContextValue);

    /// <summary>Document assertion data.</summary>
    public static AccessOperandSource Assertion { get; } = new(AssertionValue);

    /// <summary>Policy-authored literal value.</summary>
    public static AccessOperandSource Literal { get; } = new(LiteralValue);

    /// <summary>Whether this version of the SDK declares the token. False for a value a newer server sent.</summary>
    public bool IsKnown => _value is SubjectValue or ContextValue or AssertionValue or LiteralValue;

    /// <summary>Decode a token a caller supplies; only a declared access operand source is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <returns>The declared value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a access operand source this SDK declares.</exception>
    public static AccessOperandSource Parse(string value) => WireToken.Parse<AccessOperandSource>(value, "access operand source");

    /// <summary>Decode a token a caller supplies without throwing; only a declared access operand source is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <param name="result">The declared value, or <c>default</c> when the token is not declared.</param>
    /// <returns>True when <paramref name="value"/> is a declared token.</returns>
    public static bool TryParse(string? value, out AccessOperandSource result) => WireToken.TryParse(value, out result);

    /// <summary>The wire token, exactly as it was received or constructed.</summary>
    /// <exception cref="InvalidOperationException">The value is <c>default(AccessOperandSource)</c>, which carries no token.</exception>
    public string ToWire() => WireToken.Require(_value, nameof(AccessOperandSource));

    /// <summary>The wire token; empty for <c>default(AccessOperandSource)</c>.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public bool Equals(AccessOperandSource other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is AccessOperandSource other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator ==(AccessOperandSource left, AccessOperandSource right) => left.Equals(right);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator !=(AccessOperandSource left, AccessOperandSource right) => !left.Equals(right);

    string? IWireToken<AccessOperandSource>.Token => _value;

    AccessOperandSource IWireToken<AccessOperandSource>.FromToken(string value) => new(value);
}

/// <summary>Guide-compilation status.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<GuideCompilationStatus>))]
public readonly struct GuideCompilationStatus : IEquatable<GuideCompilationStatus>, IWireToken<GuideCompilationStatus>
{
    private const string NotEvaluatedValue = "not-evaluated";
    private const string NoFindingsValue = "no-findings";
    private const string PendingDeterminationValue = "pending-determination";
    private const string DeterminedSufficientValue = "determined-sufficient";
    private const string DeterminedInsufficientValue = "determined-insufficient";

    private readonly string? _value;

    /// <summary>Wraps a wire token, whether or not this SDK declares it.</summary>
    /// <param name="value">The token exactly as it travels on the wire.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public GuideCompilationStatus(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Guide compilation did not run.</summary>
    public static GuideCompilationStatus NotEvaluated { get; } = new(NotEvaluatedValue);

    /// <summary>No guide findings were produced.</summary>
    public static GuideCompilationStatus NoFindings { get; } = new(NoFindingsValue);

    /// <summary>One or more nominations await determination.</summary>
    public static GuideCompilationStatus PendingDetermination { get; } = new(PendingDeterminationValue);

    /// <summary>Determined guide result is sufficient.</summary>
    public static GuideCompilationStatus DeterminedSufficient { get; } = new(DeterminedSufficientValue);

    /// <summary>Determined guide result is insufficient.</summary>
    public static GuideCompilationStatus DeterminedInsufficient { get; } = new(DeterminedInsufficientValue);

    /// <summary>Whether this version of the SDK declares the token. False for a value a newer server sent.</summary>
    public bool IsKnown => _value is NotEvaluatedValue or NoFindingsValue or PendingDeterminationValue or DeterminedSufficientValue or DeterminedInsufficientValue;

    /// <summary>Decode a token a caller supplies; only a declared guide compilation status is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <returns>The declared value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a guide compilation status this SDK declares.</exception>
    public static GuideCompilationStatus Parse(string value) => WireToken.Parse<GuideCompilationStatus>(value, "guide compilation status");

    /// <summary>Decode a token a caller supplies without throwing; only a declared guide compilation status is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <param name="result">The declared value, or <c>default</c> when the token is not declared.</param>
    /// <returns>True when <paramref name="value"/> is a declared token.</returns>
    public static bool TryParse(string? value, out GuideCompilationStatus result) => WireToken.TryParse(value, out result);

    /// <summary>The wire token, exactly as it was received or constructed.</summary>
    /// <exception cref="InvalidOperationException">The value is <c>default(GuideCompilationStatus)</c>, which carries no token.</exception>
    public string ToWire() => WireToken.Require(_value, nameof(GuideCompilationStatus));

    /// <summary>The wire token; empty for <c>default(GuideCompilationStatus)</c>.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public bool Equals(GuideCompilationStatus other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is GuideCompilationStatus other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator ==(GuideCompilationStatus left, GuideCompilationStatus right) => left.Equals(right);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator !=(GuideCompilationStatus left, GuideCompilationStatus right) => !left.Equals(right);

    string? IWireToken<GuideCompilationStatus>.Token => _value;

    GuideCompilationStatus IWireToken<GuideCompilationStatus>.FromToken(string value) => new(value);
}

/// <summary>What writing the accepted guidance does to one marking.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ProposalStatus>))]
public readonly struct ProposalStatus : IEquatable<ProposalStatus>, IWireToken<ProposalStatus>
{
    private const string UnchangedValue = "unchanged";
    private const string RaisedValue = "raised";
    private const string NeedsReviewValue = "needs-review";
    private const string NotCombinedValue = "not-combined";

    private readonly string? _value;

    /// <summary>Wraps a wire token, whether or not this SDK declares it.</summary>
    /// <param name="value">The token exactly as it travels on the wire.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public ProposalStatus(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The authored marking already covers the minimum, so there is nothing to write.</summary>
    public static ProposalStatus Unchanged { get; } = new(UnchangedValue);

    /// <summary>The proposed marking stands and covers the minimum. The only status a host writes.</summary>
    public static ProposalStatus Raised { get; } = new(RaisedValue);

    /// <summary>The rollup does not stand, does not cover the minimum, or leaves out something the author wrote. A host does not write it.</summary>
    public static ProposalStatus NeedsReview { get; } = new(NeedsReviewValue);

    /// <summary>The authored marking could not be read in full, so nothing was combined. A host does not write it.</summary>
    public static ProposalStatus NotCombined { get; } = new(NotCombinedValue);

    /// <summary>Whether this version of the SDK declares the token. False for a value a newer server sent.</summary>
    public bool IsKnown => _value is UnchangedValue or RaisedValue or NeedsReviewValue or NotCombinedValue;

    /// <summary>Decode a token a caller supplies; only a declared proposal status is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <returns>The declared value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a proposal status this SDK declares.</exception>
    public static ProposalStatus Parse(string value) => WireToken.Parse<ProposalStatus>(value, "proposal status");

    /// <summary>Decode a token a caller supplies without throwing; only a declared proposal status is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <param name="result">The declared value, or <c>default</c> when the token is not declared.</param>
    /// <returns>True when <paramref name="value"/> is a declared token.</returns>
    public static bool TryParse(string? value, out ProposalStatus result) => WireToken.TryParse(value, out result);

    /// <summary>The wire token, exactly as it was received or constructed.</summary>
    /// <exception cref="InvalidOperationException">The value is <c>default(ProposalStatus)</c>, which carries no token.</exception>
    public string ToWire() => WireToken.Require(_value, nameof(ProposalStatus));

    /// <summary>The wire token; empty for <c>default(ProposalStatus)</c>.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public bool Equals(ProposalStatus other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is ProposalStatus other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator ==(ProposalStatus left, ProposalStatus right) => left.Equals(right);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator !=(ProposalStatus left, ProposalStatus right) => !left.Equals(right);

    string? IWireToken<ProposalStatus>.Token => _value;

    ProposalStatus IWireToken<ProposalStatus>.FromToken(string value) => new(value);
}

/// <summary>The authored marking of one unit raised to cover what the accepted guidance requires.</summary>
public sealed record ProposedMarking
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">What writing the guidance does to the marking.</param>
    /// <param name="rendered">The marking to write, in the role the unit has, part or whole. Empty unless the status is <c>raised</c> or <c>needs-review</c>.</param>
    /// <param name="errors">The errors that stand against it. Empty when the status is <c>raised</c> or <c>unchanged</c>.</param>
    public ProposedMarking(ProposalStatus status, string rendered, IReadOnlyList<ValidationError> errors)
    {
        Status = status;
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
    }

    /// <summary>What writing the guidance does to the marking.</summary>
    public ProposalStatus Status { get; }

    /// <summary>The marking to write, in the role the unit has, part or whole. Empty unless the status is <c>raised</c> or <c>needs-review</c>.</summary>
    public string Rendered { get; }

    /// <summary>The errors that stand against it. Empty when the status is <c>raised</c> or <c>unchanged</c>.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }
}

/// <summary>The proposal for the whole marking, with every other surface written from the proposed facts and the guidance's record.</summary>
public sealed record ProposedWholeMarking
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">What writing the guidance does to the marking.</param>
    /// <param name="rendered">The marking to write. Empty unless the status is <c>raised</c> or <c>needs-review</c>.</param>
    /// <param name="errors">The errors that stand against it. Empty when the status is <c>raised</c> or <c>unchanged</c>.</param>
    /// <param name="surfaces">Each other surface of the proposed whole, as <c>GuideCompiledResult.Surfaces</c> defines them.</param>
    public ProposedWholeMarking(ProposalStatus status, string rendered, IReadOnlyList<ValidationError> errors, IReadOnlyList<RenderedSurface> surfaces)
    {
        Status = status;
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
        Surfaces = surfaces ?? throw new ArgumentNullException(nameof(surfaces));
    }

    /// <summary>What writing the guidance does to the marking.</summary>
    public ProposalStatus Status { get; }

    /// <summary>The marking to write. Empty unless the status is <c>raised</c> or <c>needs-review</c>.</summary>
    public string Rendered { get; }

    /// <summary>The errors that stand against it. Empty when the status is <c>raised</c> or <c>unchanged</c>.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Each other surface of the proposed whole, as <c>GuideCompiledResult.Surfaces</c> defines them.</summary>
    public IReadOnlyList<RenderedSurface> Surfaces { get; }
}

/// <summary>How a proposed analyst decision entered the workflow.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<DecisionProposalOrigin>))]
public readonly struct DecisionProposalOrigin : IEquatable<DecisionProposalOrigin>, IWireToken<DecisionProposalOrigin>
{
    private const string AnalystAuthoredValue = "analyst-authored";
    private const string AgentDraftedValue = "agent-drafted";
    private const string HostImportedValue = "host-imported";

    private readonly string? _value;

    /// <summary>Wraps a wire token, whether or not this SDK declares it.</summary>
    /// <param name="value">The token exactly as it travels on the wire.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public DecisionProposalOrigin(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Authored directly by an analyst.</summary>
    public static DecisionProposalOrigin AnalystAuthored { get; } = new(AnalystAuthoredValue);

    /// <summary>Drafted by an agent for review.</summary>
    public static DecisionProposalOrigin AgentDrafted { get; } = new(AgentDraftedValue);

    /// <summary>Imported by the host application.</summary>
    public static DecisionProposalOrigin HostImported { get; } = new(HostImportedValue);

    /// <summary>Whether this version of the SDK declares the token. False for a value a newer server sent.</summary>
    public bool IsKnown => _value is AnalystAuthoredValue or AgentDraftedValue or HostImportedValue;

    /// <summary>Decode a token a caller supplies; only a declared decision proposal origin is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <returns>The declared value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a decision proposal origin this SDK declares.</exception>
    public static DecisionProposalOrigin Parse(string value) => WireToken.Parse<DecisionProposalOrigin>(value, "decision proposal origin");

    /// <summary>Decode a token a caller supplies without throwing; only a declared decision proposal origin is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <param name="result">The declared value, or <c>default</c> when the token is not declared.</param>
    /// <returns>True when <paramref name="value"/> is a declared token.</returns>
    public static bool TryParse(string? value, out DecisionProposalOrigin result) => WireToken.TryParse(value, out result);

    /// <summary>The wire token, exactly as it was received or constructed.</summary>
    /// <exception cref="InvalidOperationException">The value is <c>default(DecisionProposalOrigin)</c>, which carries no token.</exception>
    public string ToWire() => WireToken.Require(_value, nameof(DecisionProposalOrigin));

    /// <summary>The wire token; empty for <c>default(DecisionProposalOrigin)</c>.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public bool Equals(DecisionProposalOrigin other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is DecisionProposalOrigin other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator ==(DecisionProposalOrigin left, DecisionProposalOrigin right) => left.Equals(right);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator !=(DecisionProposalOrigin left, DecisionProposalOrigin right) => !left.Equals(right);

    string? IWireToken<DecisionProposalOrigin>.Token => _value;

    DecisionProposalOrigin IWireToken<DecisionProposalOrigin>.FromToken(string value) => new(value);
}

/// <summary>Analyst decision for a lexical nomination.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<GuideFindingDecision>))]
public readonly struct GuideFindingDecision : IEquatable<GuideFindingDecision>, IWireToken<GuideFindingDecision>
{
    private const string AcceptedValue = "accepted";
    private const string RejectedValue = "rejected";

    private readonly string? _value;

    /// <summary>Wraps a wire token, whether or not this SDK declares it.</summary>
    /// <param name="value">The token exactly as it travels on the wire.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public GuideFindingDecision(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Accept the nomination as an authoritative fact.</summary>
    public static GuideFindingDecision Accepted { get; } = new(AcceptedValue);

    /// <summary>Reject the nomination.</summary>
    public static GuideFindingDecision Rejected { get; } = new(RejectedValue);

    /// <summary>Whether this version of the SDK declares the token. False for a value a newer server sent.</summary>
    public bool IsKnown => _value is AcceptedValue or RejectedValue;

    /// <summary>Decode a token a caller supplies; only a declared guide finding decision is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <returns>The declared value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a guide finding decision this SDK declares.</exception>
    public static GuideFindingDecision Parse(string value) => WireToken.Parse<GuideFindingDecision>(value, "guide finding decision");

    /// <summary>Decode a token a caller supplies without throwing; only a declared guide finding decision is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <param name="result">The declared value, or <c>default</c> when the token is not declared.</param>
    /// <returns>True when <paramref name="value"/> is a declared token.</returns>
    public static bool TryParse(string? value, out GuideFindingDecision result) => WireToken.TryParse(value, out result);

    /// <summary>The wire token, exactly as it was received or constructed.</summary>
    /// <exception cref="InvalidOperationException">The value is <c>default(GuideFindingDecision)</c>, which carries no token.</exception>
    public string ToWire() => WireToken.Require(_value, nameof(GuideFindingDecision));

    /// <summary>The wire token; empty for <c>default(GuideFindingDecision)</c>.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public bool Equals(GuideFindingDecision other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is GuideFindingDecision other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator ==(GuideFindingDecision left, GuideFindingDecision right) => left.Equals(right);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator !=(GuideFindingDecision left, GuideFindingDecision right) => !left.Equals(right);

    string? IWireToken<GuideFindingDecision>.Token => _value;

    GuideFindingDecision IWireToken<GuideFindingDecision>.FromToken(string value) => new(value);
}

/// <summary>Authority state of a guide fact.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<GuideFactKind>))]
public readonly struct GuideFactKind : IEquatable<GuideFactKind>, IWireToken<GuideFactKind>
{
    private const string AcceptedFindingValue = "accepted-finding";
    private const string ManualSelectionValue = "manual-selection";
    private const string ProjectedFindingValue = "projected-finding";

    private readonly string? _value;

    /// <summary>Wraps a wire token, whether or not this SDK declares it.</summary>
    /// <param name="value">The token exactly as it travels on the wire.</param>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    public GuideFactKind(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Accepted lexical finding.</summary>
    public static GuideFactKind AcceptedFinding { get; } = new(AcceptedFindingValue);

    /// <summary>Analyst manual selection.</summary>
    public static GuideFactKind ManualSelection { get; } = new(ManualSelectionValue);

    /// <summary>Unresolved projected finding.</summary>
    public static GuideFactKind ProjectedFinding { get; } = new(ProjectedFindingValue);

    /// <summary>Whether this version of the SDK declares the token. False for a value a newer server sent.</summary>
    public bool IsKnown => _value is AcceptedFindingValue or ManualSelectionValue or ProjectedFindingValue;

    /// <summary>Decode a token a caller supplies; only a declared guide fact kind is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <returns>The declared value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="value"/> is not a guide fact kind this SDK declares.</exception>
    public static GuideFactKind Parse(string value) => WireToken.Parse<GuideFactKind>(value, "guide fact kind");

    /// <summary>Decode a token a caller supplies without throwing; only a declared guide fact kind is accepted.</summary>
    /// <param name="value">The wire token.</param>
    /// <param name="result">The declared value, or <c>default</c> when the token is not declared.</param>
    /// <returns>True when <paramref name="value"/> is a declared token.</returns>
    public static bool TryParse(string? value, out GuideFactKind result) => WireToken.TryParse(value, out result);

    /// <summary>The wire token, exactly as it was received or constructed.</summary>
    /// <exception cref="InvalidOperationException">The value is <c>default(GuideFactKind)</c>, which carries no token.</exception>
    public string ToWire() => WireToken.Require(_value, nameof(GuideFactKind));

    /// <summary>The wire token; empty for <c>default(GuideFactKind)</c>.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public bool Equals(GuideFactKind other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is GuideFactKind other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator ==(GuideFactKind left, GuideFactKind right) => left.Equals(right);

    /// <summary>Ordinal comparison of the wire tokens.</summary>
    public static bool operator !=(GuideFactKind left, GuideFactKind right) => !left.Equals(right);

    string? IWireToken<GuideFactKind>.Token => _value;

    GuideFactKind IWireToken<GuideFactKind>.FromToken(string value) => new(value);
}

/// <summary>Identifies an immutable artifact participating in an operation.</summary>
public sealed record ArtifactReference
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">Artifact family.</param>
    /// <param name="id">Artifact identifier.</param>
    /// <param name="version">Resolved immutable artifact version.</param>
    public ArtifactReference(ArtifactKind kind, string id, string version)
    {
        Kind = kind;
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Version = version ?? throw new ArgumentNullException(nameof(version));
    }

    /// <summary>Artifact family.</summary>
    public ArtifactKind Kind { get; }

    /// <summary>Artifact identifier.</summary>
    public string Id { get; }

    /// <summary>Resolved immutable artifact version.</summary>
    public string Version { get; }

    /// <summary>Content digest when the resolver can supply one.</summary>
    public string? Digest { get; set; }
}

/// <summary>Identifies the exact resolved semantics of one policy rule.</summary>
public sealed record RuleReference
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="artifact">Artifact that owns the rule.</param>
    /// <param name="ruleId">Rule identifier within the owning artifact.</param>
    /// <param name="ruleDigest">RFC 8785/SHA-256 digest of the canonical resolved rule content.</param>
    public RuleReference(ArtifactReference artifact, string ruleId, string ruleDigest)
    {
        Artifact = artifact ?? throw new ArgumentNullException(nameof(artifact));
        RuleId = ruleId ?? throw new ArgumentNullException(nameof(ruleId));
        RuleDigest = ruleDigest ?? throw new ArgumentNullException(nameof(ruleDigest));
    }

    /// <summary>Artifact that owns the rule.</summary>
    public ArtifactReference Artifact { get; }

    /// <summary>Rule identifier within the owning artifact.</summary>
    public string RuleId { get; }

    /// <summary>RFC 8785/SHA-256 digest of the canonical resolved rule content.</summary>
    public string RuleDigest { get; }
}

/// <summary>Compact assertion identity without production metadata.</summary>
public sealed record AssertionReference
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="categoryId">Category containing the asserted concept.</param>
    /// <param name="conceptId">Asserted concept identifier.</param>
    public AssertionReference(string categoryId, string conceptId)
    {
        CategoryId = categoryId ?? throw new ArgumentNullException(nameof(categoryId));
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
    }

    /// <summary>Category containing the asserted concept.</summary>
    public string CategoryId { get; }

    /// <summary>Asserted concept identifier.</summary>
    public string ConceptId { get; }

    /// <summary>Captured value for value-bearing concepts.</summary>
    public string? Value { get; set; }
}

/// <summary>Single Context resolution shared by an operation's result branches.</summary>
public sealed record ContextResolution
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="contextId">Resolved Context identifier.</param>
    /// <param name="resolvedVersion">Concrete Context version used by the operation.</param>
    /// <param name="artifacts">Ordered artifacts participating in the composition.</param>
    public ContextResolution(string contextId, string resolvedVersion, IReadOnlyList<ArtifactReference> artifacts)
    {
        ContextId = contextId ?? throw new ArgumentNullException(nameof(contextId));
        ResolvedVersion = resolvedVersion ?? throw new ArgumentNullException(nameof(resolvedVersion));
        Artifacts = artifacts ?? throw new ArgumentNullException(nameof(artifacts));
    }

    /// <summary>Resolved Context identifier.</summary>
    public string ContextId { get; }

    /// <summary>Concrete Context version used by the operation.</summary>
    public string ResolvedVersion { get; }

    /// <summary>Ordered artifacts participating in the composition.</summary>
    public IReadOnlyList<ArtifactReference> Artifacts { get; }

    /// <summary>The version the request named, an alias such as <c>latest</c> included, and <c>latest</c> when the request named none. <c>resolvedVersion</c> is the concrete version that answered. Absent only from a resolution produced in process without a request.</summary>
    public string? RequestedVersion { get; set; }
}

/// <summary>Stable explanation of a constrained assessment dimension.</summary>
public sealed record AssessmentLimitation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="code">Stable machine-readable limitation code.</param>
    /// <param name="reason">Human-readable explanation safe for the selected response profile.</param>
    public AssessmentLimitation(string code, string reason)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>Stable machine-readable limitation code.</summary>
    public string Code { get; }

    /// <summary>Human-readable explanation safe for the selected response profile.</summary>
    public string Reason { get; }

    /// <summary>Optional operation scope affected by the limitation.</summary>
    public string? Scope { get; set; }
}

/// <summary>Counts from the full result before response projection.</summary>
public sealed record DocumentResponseCounts
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="nominations">Number of lexical nominations.</param>
    /// <param name="evidenceSpans">Number of evidence spans.</param>
    /// <param name="guideUnits">Number of evaluated guide units.</param>
    public DocumentResponseCounts(int nominations, int evidenceSpans, int guideUnits)
    {
        Nominations = nominations;
        EvidenceSpans = evidenceSpans;
        GuideUnits = guideUnits;
    }

    /// <summary>Number of lexical nominations.</summary>
    public int Nominations { get; }

    /// <summary>Number of evidence spans.</summary>
    public int EvidenceSpans { get; }

    /// <summary>Number of evaluated guide units.</summary>
    public int GuideUnits { get; }
}

/// <summary>Explicit detail projection applied after full evaluation.</summary>
public sealed record DocumentResponseProjection
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="profile">Requested response detail profile.</param>
    /// <param name="detailsComplete">True only when the full profile returned every detail.</param>
    /// <param name="omittedFields">JSON-pointer paths omitted by the selected profile.</param>
    /// <param name="counts">Counts from the full result before projection.</param>
    public DocumentResponseProjection(DocumentResponseProfile profile, bool detailsComplete, IReadOnlyList<string> omittedFields, DocumentResponseCounts counts)
    {
        Profile = profile;
        DetailsComplete = detailsComplete;
        OmittedFields = omittedFields ?? throw new ArgumentNullException(nameof(omittedFields));
        Counts = counts ?? throw new ArgumentNullException(nameof(counts));
    }

    /// <summary>Requested response detail profile.</summary>
    public DocumentResponseProfile Profile { get; }

    /// <summary>True only when the full profile returned every detail.</summary>
    public bool DetailsComplete { get; }

    /// <summary>JSON-pointer paths omitted by the selected profile.</summary>
    public IReadOnlyList<string> OmittedFields { get; }

    /// <summary>Counts from the full result before projection.</summary>
    public DocumentResponseCounts Counts { get; }
}

/// <summary>Typed value source captured during access evaluation.</summary>
public sealed record AccessOperand
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="source">Source domain from which the value was read.</param>
    public AccessOperand(AccessOperandSource source)
    {
        Source = source;
    }

    /// <summary>Source domain from which the value was read.</summary>
    public AccessOperandSource Source { get; }

    /// <summary>Dot-path for subject or context operands.</summary>
    public string? Path { get; set; }

    /// <summary>Category addressed by an assertion operand.</summary>
    public string? CategoryId { get; set; }

    /// <summary>Assertions addressed by an assertion operand.</summary>
    public IReadOnlyList<AssertionReference>? Assertions { get; set; }

    /// <summary>Literal or resolved opaque value.</summary>
    public JsonElement? Value { get; set; }
}

/// <summary>Machine-readable result of one access comparison.</summary>
public sealed record AccessComparisonResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="left">Left comparison operand.</param>
    /// <param name="operator">Policy operator applied to the operands.</param>
    /// <param name="right">Right comparison operand.</param>
    /// <param name="matched">Whether the comparison succeeded.</param>
    public AccessComparisonResult(AccessOperand left, string @operator, AccessOperand right, bool matched)
    {
        Left = left ?? throw new ArgumentNullException(nameof(left));
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator));
        Right = right ?? throw new ArgumentNullException(nameof(right));
        Matched = matched;
    }

    /// <summary>Left comparison operand.</summary>
    public AccessOperand Left { get; }

    /// <summary>Policy operator applied to the operands.</summary>
    public string Operator { get; }

    /// <summary>Right comparison operand.</summary>
    public AccessOperand Right { get; }

    /// <summary>Whether the comparison succeeded.</summary>
    public bool Matched { get; }

    /// <summary>Required values missing from the evaluated operand, when applicable.</summary>
    public IReadOnlyList<JsonElement?>? Missing { get; set; }
}

/// <summary>Machine-readable record of why an access rule activated.</summary>
public sealed record AccessRuleActivation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="matched">Whether the rule's activation predicate matched.</param>
    /// <param name="assertions">Assertions that activated the rule.</param>
    /// <param name="contextPaths">Context paths consulted by activation.</param>
    public AccessRuleActivation(bool matched, IReadOnlyList<AssertionReference> assertions, IReadOnlyList<string> contextPaths)
    {
        Matched = matched;
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        ContextPaths = contextPaths ?? throw new ArgumentNullException(nameof(contextPaths));
    }

    /// <summary>Whether the rule's activation predicate matched.</summary>
    public bool Matched { get; }

    /// <summary>Assertions that activated the rule.</summary>
    public IReadOnlyList<AssertionReference> Assertions { get; }

    /// <summary>Context paths consulted by activation.</summary>
    public IReadOnlyList<string> ContextPaths { get; }
}

/// <summary>UTF-8 byte range containing guide evidence.</summary>
public sealed record ContentEvidenceSpan
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive byte offset.</param>
    /// <param name="end">Zero-based exclusive byte offset.</param>
    /// <param name="offsetEncoding">Frozen offset encoding for document evidence.</param>
    /// <param name="rule">Qualified rule that produced the evidence.</param>
    public ContentEvidenceSpan(int start, int end, string offsetEncoding, RuleReference rule)
    {
        Start = start;
        End = end;
        OffsetEncoding = offsetEncoding ?? throw new ArgumentNullException(nameof(offsetEncoding));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
    }

    /// <summary>Zero-based inclusive byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive byte offset.</summary>
    public int End { get; }

    /// <summary>Frozen offset encoding for document evidence.</summary>
    public string OffsetEncoding { get; }

    /// <summary>Qualified rule that produced the evidence.</summary>
    public RuleReference Rule { get; }

    /// <summary>Matched source text, present only in the full response profile.</summary>
    public string? Matched { get; set; }
}

/// <summary>How long a rule's outcome lasts, as the guide states it. Exactly one member is present.</summary>
public sealed record GuideDuration
{
    /// <summary>Whole years, counted from the date of the document the rule is applied to, never from the guide's date.</summary>
    public int? Years { get; set; }

    /// <summary>A fixed date, a real calendar date as <c>YYYY-MM-DD</c>.</summary>
    public string? Until { get; set; }

    /// <summary>An event, in the guide's words.</summary>
    public string? Event { get; set; }
}

/// <summary>The passage a finding was found in: one or more whole paragraphs holding the evidence.</summary>
public sealed record DocumentPassage
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive UTF-8 byte offset.</param>
    /// <param name="end">Zero-based exclusive UTF-8 byte offset.</param>
    /// <param name="offsetEncoding">Frozen byte-offset encoding.</param>
    public DocumentPassage(int start, int end, string offsetEncoding)
    {
        Start = start;
        End = end;
        OffsetEncoding = offsetEncoding ?? throw new ArgumentNullException(nameof(offsetEncoding));
    }

    /// <summary>Zero-based inclusive UTF-8 byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive UTF-8 byte offset.</summary>
    public int End { get; }

    /// <summary>Frozen byte-offset encoding.</summary>
    public string OffsetEncoding { get; }

    /// <summary>The passage's text, present in the standard and full response profiles.</summary>
    public string? Text { get; set; }
}

/// <summary>Lexical nomination requiring analyst review.</summary>
public sealed record GuideNomination
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="findingId">Deterministic identity of this evidence occurrence: the content address of the rule and the passage it was found in. It stays the same while that passage reads the same, wherever it moves, and changes when its words change. Markings in the passage do not count.</param>
    /// <param name="origin">Nomination source; lexical evidence is never authoritative itself. Always <c>lexical</c>, and fixed for this major version. A nomination is by definition a rule's evidence matched in the document text, and the counts, determinations and advisory results that refer to nominations all mean lexical ones. A proposal from any other source (an analyst, an agent, a host) reaches the analyst as a manual selection with its own <c>proposalOrigin</c>. A new nomination source would change what this list means, so it would arrive as a new field, not as a new value here.</param>
    /// <param name="rule">Qualified rule nominated by the evidence.</param>
    /// <param name="ruleName">The rule's name.</param>
    /// <param name="passage">The paragraph the evidence was found in: what the author is asked about.</param>
    /// <param name="evidence">Evidence occurrences supporting the nomination.</param>
    /// <param name="proposedAssertions">Assertions the rule would propose if accepted.</param>
    /// <param name="proposedRendered">What the rule's outcome reads as in the scheme, for display. A rule that states a marking shows it as stated. Facts the rule names are written as a marking's own text is, as <c>GuideCompiledResult.Rendered</c> describes.</param>
    /// <param name="scopeId">The scope id of the unit its answer writes to: the part or unmarked span that holds all of its evidence, else <c>document</c>.</param>
    /// <param name="covered">Whether the authored marking of its unit already holds what its rule requires.</param>
    public GuideNomination(string findingId, string origin, RuleReference rule, string ruleName, DocumentPassage passage, IReadOnlyList<ContentEvidenceSpan> evidence, IReadOnlyList<AssertionReference> proposedAssertions, string proposedRendered, string scopeId, bool covered)
    {
        FindingId = findingId ?? throw new ArgumentNullException(nameof(findingId));
        Origin = origin ?? throw new ArgumentNullException(nameof(origin));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        RuleName = ruleName ?? throw new ArgumentNullException(nameof(ruleName));
        Passage = passage ?? throw new ArgumentNullException(nameof(passage));
        Evidence = evidence ?? throw new ArgumentNullException(nameof(evidence));
        ProposedAssertions = proposedAssertions ?? throw new ArgumentNullException(nameof(proposedAssertions));
        ProposedRendered = proposedRendered ?? throw new ArgumentNullException(nameof(proposedRendered));
        ScopeId = scopeId ?? throw new ArgumentNullException(nameof(scopeId));
        Covered = covered;
    }

    /// <summary>Deterministic identity of this evidence occurrence: the content address of the rule and the passage it was found in.</summary>
    public string FindingId { get; }

    /// <summary>Nomination source; lexical evidence is never authoritative itself. Always <c>lexical</c>, and fixed for this major version.</summary>
    public string Origin { get; }

    /// <summary>Qualified rule nominated by the evidence.</summary>
    public RuleReference Rule { get; }

    /// <summary>The rule's name.</summary>
    public string RuleName { get; }

    /// <summary>The paragraph the evidence was found in: what the author is asked about.</summary>
    public DocumentPassage Passage { get; }

    /// <summary>Evidence occurrences supporting the nomination.</summary>
    public IReadOnlyList<ContentEvidenceSpan> Evidence { get; }

    /// <summary>Assertions the rule would propose if accepted.</summary>
    public IReadOnlyList<AssertionReference> ProposedAssertions { get; }

    /// <summary>What the rule's outcome reads as in the scheme, for display. A rule that states a marking shows it as stated. Facts the rule names are written as a marking's own text is, as <c>GuideCompiledResult.Rendered</c> describes.</summary>
    public string ProposedRendered { get; }

    /// <summary>The scope id of the unit its answer writes to: the part or unmarked span that holds all of its evidence, else <c>document</c>.</summary>
    public string ScopeId { get; }

    /// <summary>Whether the authored marking of its unit already holds what its rule requires.</summary>
    public bool Covered { get; }

    /// <summary>The rule's reference in its guide, such as an item number.</summary>
    public string? Reference { get; set; }

    /// <summary>The rule's text, as written.</summary>
    public string? Description { get; set; }

    /// <summary>The rule's remarks, as written.</summary>
    public string? Rationale { get; set; }

    /// <summary>How long the rule's outcome lasts, as the guide states it.</summary>
    public GuideDuration? Duration { get; set; }
}

/// <summary>
/// The person the host identified as applying guidance. The host takes it from
/// its sign-in; it is never typed into the document. The runtime does not
/// verify it.
/// </summary>
public sealed record GuideActor
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">The identifier the host knows the person by.</param>
    /// <param name="name">The person's name, and position where the host has it, as a marking writes it.</param>
    public GuideActor(string id, string name)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>The identifier the host knows the person by.</summary>
    public string Id { get; }

    /// <summary>The person's name, and position where the host has it, as a marking writes it.</summary>
    public string Name { get; }
}

/// <summary>Explicit analyst decision about one nomination.</summary>
public sealed record GuideFindingDetermination
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="findingId">The nominated occurrence decided on. A determination naming a finding the document does not hold is ignored by an audit and refused by a decision.</param>
    /// <param name="decision">Analyst decision for the nominated occurrence.</param>
    public GuideFindingDetermination(string findingId, GuideFindingDecision decision)
    {
        FindingId = findingId ?? throw new ArgumentNullException(nameof(findingId));
        Decision = decision;
    }

    /// <summary>The nominated occurrence decided on.</summary>
    public string FindingId { get; }

    /// <summary>Analyst decision for the nominated occurrence.</summary>
    public GuideFindingDecision Decision { get; }

    /// <summary>Optional note from the analyst on the decision.</summary>
    public string? Reason { get; set; }

    /// <summary>Optional provenance for how the decision proposal was drafted.</summary>
    public DecisionProposalOrigin? ProposalOrigin { get; set; }
}

/// <summary>Analyst-selected rule input that lexical scanning missed.</summary>
public sealed record ManualGuideSelectionInput
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="documentDigest">Digest of the exact document revision reviewed.</param>
    /// <param name="rule">Qualified loaded rule selected by the analyst.</param>
    /// <param name="evidence">Evidence in the submitted document supporting the selection.</param>
    /// <param name="reason">Analyst-supplied reason for the selection.</param>
    public ManualGuideSelectionInput(string documentDigest, RuleReference rule, IReadOnlyList<ContentEvidenceSpan> evidence, string reason)
    {
        DocumentDigest = documentDigest ?? throw new ArgumentNullException(nameof(documentDigest));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Evidence = evidence ?? throw new ArgumentNullException(nameof(evidence));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>Digest of the exact document revision reviewed.</summary>
    public string DocumentDigest { get; }

    /// <summary>Qualified loaded rule selected by the analyst.</summary>
    public RuleReference Rule { get; }

    /// <summary>Evidence in the submitted document supporting the selection.</summary>
    public IReadOnlyList<ContentEvidenceSpan> Evidence { get; }

    /// <summary>Analyst-supplied reason for the selection.</summary>
    public string Reason { get; }

    /// <summary>Optional provenance for how the selection proposal was drafted.</summary>
    public DecisionProposalOrigin? ProposalOrigin { get; set; }
}

/// <summary>Validated manual guide fact bound to a document revision.</summary>
public sealed record ManualGuideSelection
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="documentDigest">Digest of the exact document revision reviewed.</param>
    /// <param name="rule">Qualified loaded rule selected by the analyst.</param>
    /// <param name="evidence">Evidence in the submitted document supporting the selection.</param>
    /// <param name="reason">Analyst-supplied reason for the selection.</param>
    /// <param name="selectionId">Deterministic selection identity.</param>
    public ManualGuideSelection(string documentDigest, RuleReference rule, IReadOnlyList<ContentEvidenceSpan> evidence, string reason, string selectionId)
    {
        DocumentDigest = documentDigest ?? throw new ArgumentNullException(nameof(documentDigest));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Evidence = evidence ?? throw new ArgumentNullException(nameof(evidence));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
        SelectionId = selectionId ?? throw new ArgumentNullException(nameof(selectionId));
    }

    /// <summary>Digest of the exact document revision reviewed.</summary>
    public string DocumentDigest { get; }

    /// <summary>Qualified loaded rule selected by the analyst.</summary>
    public RuleReference Rule { get; }

    /// <summary>Evidence in the submitted document supporting the selection.</summary>
    public IReadOnlyList<ContentEvidenceSpan> Evidence { get; }

    /// <summary>Analyst-supplied reason for the selection.</summary>
    public string Reason { get; }

    /// <summary>Deterministic selection identity.</summary>
    public string SelectionId { get; }

    /// <summary>Optional provenance for how the selection proposal was drafted.</summary>
    public DecisionProposalOrigin? ProposalOrigin { get; set; }
}

/// <summary>Analyst determinations submitted with a document operation.</summary>
public sealed record GuideDeterminationInput
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="findings">Decisions for lexical nominations.</param>
    /// <param name="manualSelections">Qualified rules manually selected by the analyst.</param>
    public GuideDeterminationInput(IReadOnlyList<GuideFindingDetermination> findings, IReadOnlyList<ManualGuideSelectionInput> manualSelections)
    {
        Findings = findings ?? throw new ArgumentNullException(nameof(findings));
        ManualSelections = manualSelections ?? throw new ArgumentNullException(nameof(manualSelections));
    }

    /// <summary>Decisions for lexical nominations.</summary>
    public IReadOnlyList<GuideFindingDetermination> Findings { get; }

    /// <summary>Qualified rules manually selected by the analyst.</summary>
    public IReadOnlyList<ManualGuideSelectionInput> ManualSelections { get; }
}

/// <summary>Join from assertion support to an authority-bearing guide fact.</summary>
public sealed record GuideFactReference
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">Authority state of the referenced guide fact.</param>
    /// <param name="factId">Finding or manual-selection identifier.</param>
    public GuideFactReference(GuideFactKind kind, string factId)
    {
        Kind = kind;
        FactId = factId ?? throw new ArgumentNullException(nameof(factId));
    }

    /// <summary>Authority state of the referenced guide fact.</summary>
    public GuideFactKind Kind { get; }

    /// <summary>Finding or manual-selection identifier.</summary>
    public string FactId { get; }
}

/// <summary>De-duplicated content lineage for one compiled assertion.</summary>
public sealed record AssertionSupport
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="supportId">Content-derived stable support identifier.</param>
    /// <param name="assertion">Assertion supported by the cited facts and rules.</param>
    /// <param name="rules">Direct and computed rules contributing to the assertion.</param>
    /// <param name="evidence">Canonically ordered evidence for the assertion.</param>
    /// <param name="factReferences">Human-decision or projected facts supplying the assertion.</param>
    public AssertionSupport(string supportId, AssertionReference assertion, IReadOnlyList<RuleReference> rules, IReadOnlyList<ContentEvidenceSpan> evidence, IReadOnlyList<GuideFactReference> factReferences)
    {
        SupportId = supportId ?? throw new ArgumentNullException(nameof(supportId));
        Assertion = assertion ?? throw new ArgumentNullException(nameof(assertion));
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        Evidence = evidence ?? throw new ArgumentNullException(nameof(evidence));
        FactReferences = factReferences ?? throw new ArgumentNullException(nameof(factReferences));
    }

    /// <summary>Content-derived stable support identifier.</summary>
    public string SupportId { get; }

    /// <summary>Assertion supported by the cited facts and rules.</summary>
    public AssertionReference Assertion { get; }

    /// <summary>Direct and computed rules contributing to the assertion.</summary>
    public IReadOnlyList<RuleReference> Rules { get; }

    /// <summary>Canonically ordered evidence for the assertion.</summary>
    public IReadOnlyList<ContentEvidenceSpan> Evidence { get; }

    /// <summary>Human-decision or projected facts supplying the assertion.</summary>
    public IReadOnlyList<GuideFactReference> FactReferences { get; }
}

/// <summary>One surface of a marking other than the one its own text is written on, with the facts it holds.</summary>
public sealed record RenderedSurface
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="scopeId">The scope id of the surface.</param>
    /// <param name="label">The surface's display label.</param>
    /// <param name="rendered">The surface rendered in its default view.</param>
    /// <param name="assertions">The facts this surface writes, in print order.</param>
    /// <param name="valid">Whether the surface stands once settled, as <c>ValidateResult.valid</c> defines it.</param>
    /// <param name="errors">What the scheme's rules find wrong with the surface.</param>
    public RenderedSurface(string scopeId, string label, string rendered, IReadOnlyList<Assertion> assertions, bool valid, IReadOnlyList<ValidationError> errors)
    {
        ScopeId = scopeId ?? throw new ArgumentNullException(nameof(scopeId));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Valid = valid;
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
    }

    /// <summary>The scope id of the surface.</summary>
    public string ScopeId { get; }

    /// <summary>The surface's display label.</summary>
    public string Label { get; }

    /// <summary>The surface rendered in its default view.</summary>
    public string Rendered { get; }

    /// <summary>The facts this surface writes, in print order.</summary>
    public IReadOnlyList<Assertion> Assertions { get; }

    /// <summary>Whether the surface stands once settled, as <c>ValidateResult.valid</c> defines it.</summary>
    public bool Valid { get; }

    /// <summary>What the scheme's rules find wrong with the surface.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }
}

/// <summary>One basis a marking rests on, and the rule that supplied it.</summary>
public sealed record GuideBasis
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="citation">The basis as a marking cites it: the guide's citation, then its word for a rule and the rule's reference when the rule has one.</param>
    /// <param name="rule">The rule the basis came from.</param>
    /// <param name="statedOn">The scope ids of the surfaces that write the fact recording this basis. Empty when no surface states it.</param>
    public GuideBasis(string citation, RuleReference rule, IReadOnlyList<string> statedOn)
    {
        Citation = citation ?? throw new ArgumentNullException(nameof(citation));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        StatedOn = statedOn ?? throw new ArgumentNullException(nameof(statedOn));
    }

    /// <summary>The basis as a marking cites it: the guide's citation, then its word for a rule and the rule's reference when the rule has one.</summary>
    public string Citation { get; }

    /// <summary>The rule the basis came from.</summary>
    public RuleReference Rule { get; }

    /// <summary>The scope ids of the surfaces that write the fact recording this basis. Empty when no surface states it.</summary>
    public IReadOnlyList<string> StatedOn { get; }
}

/// <summary>A computed rule a compilation activated, and the rules that activated it.</summary>
public sealed record GuideComputedRule
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rule">The computed rule.</param>
    /// <param name="activatedBy">The decided rules whose conditions activated it.</param>
    public GuideComputedRule(RuleReference rule, IReadOnlyList<RuleReference> activatedBy)
    {
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        ActivatedBy = activatedBy ?? throw new ArgumentNullException(nameof(activatedBy));
    }

    /// <summary>The computed rule.</summary>
    public RuleReference Rule { get; }

    /// <summary>The decided rules whose conditions activated it.</summary>
    public IReadOnlyList<RuleReference> ActivatedBy { get; }
}

/// <summary>A guide the audit searched, as a person cites it.</summary>
public sealed record GuideSummary
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">Artifact family.</param>
    /// <param name="id">Artifact identifier.</param>
    /// <param name="version">Resolved immutable artifact version.</param>
    /// <param name="name">The guide's name.</param>
    public GuideSummary(ArtifactKind kind, string id, string version, string name)
    {
        Kind = kind;
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Version = version ?? throw new ArgumentNullException(nameof(version));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>Artifact family.</summary>
    public ArtifactKind Kind { get; }

    /// <summary>Artifact identifier.</summary>
    public string Id { get; }

    /// <summary>Resolved immutable artifact version.</summary>
    public string Version { get; }

    /// <summary>The guide's name.</summary>
    public string Name { get; }

    /// <summary>Content digest when the resolver can supply one.</summary>
    public string? Digest { get; set; }

    /// <summary>Who issued the guide and owns the decisions in it.</summary>
    public string? Issuer { get; set; }

    /// <summary>The date the guide was issued or last reviewed, a real calendar date as <c>YYYY-MM-DD</c>.</summary>
    public string? Issued { get; set; }

    /// <summary>Whom to ask about the guide. Shown only: nothing is ever sent to it.</summary>
    public string? Contact { get; set; }

    /// <summary>The guide's display words, such as what it calls a rule.</summary>
    public IReadOnlyDictionary<string, Term>? Vocabulary { get; set; }
}

/// <summary>Deterministic guide compilation for one authority basis and unit.</summary>
public sealed record GuideCompiledResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="assertions">Effective compiled assertions, listed in print order as a validate result's are.</param>
    /// <param name="rendered">The marking's own text: the facts its own output writes. For a scheme that declares <c>render.surfaces</c>, the own output is the default scope's surface in the view a whole takes there, which writes the facts of that scope its formats bind. For a scheme that declares one format for every marking, it is that format, which writes every category it binds, whatever the category's scope. Facts another declared surface writes are in <c>surfaces</c>; a fact a rule states that no declared output writes is reported as the limitation <c>fact-not-written</c>. Empty when the own output writes none of the marking's facts.</param>
    /// <param name="valid">Whether the compiled marking stands once settled, as <c>ValidateResult.valid</c> defines it.</param>
    /// <param name="errors">Validation errors from scheme processing.</param>
    /// <param name="warnings">Non-fatal scheme-processing warnings.</param>
    /// <param name="surfaces">Each other scope with a surface in <c>render.surfaces</c> whose output writes a fact of the marking, such as a record of authority, written in its default view and judged as that surface, in scheme order. A category default the scheme fills there counts, as the scheme's own rendering writes it. Always empty for a scheme that declares one format for every marking.</param>
    /// <param name="basis">Each basis the marking rests on. More than one is the list a scheme's "several" wording points to.</param>
    /// <param name="directRules">Direct rules contributing to the result.</param>
    /// <param name="computedRules">The computed rules the decided rules activated, and which ones activated each.</param>
    /// <param name="overriddenRules">Rules replaced by active overrides.</param>
    /// <param name="supportIds">References into the evaluation support catalog.</param>
    public GuideCompiledResult(IReadOnlyList<Assertion> assertions, string rendered, bool valid, IReadOnlyList<ValidationError> errors, IReadOnlyList<Warning> warnings, IReadOnlyList<RenderedSurface> surfaces, IReadOnlyList<GuideBasis> basis, IReadOnlyList<RuleReference> directRules, IReadOnlyList<GuideComputedRule> computedRules, IReadOnlyList<RuleReference> overriddenRules, IReadOnlyList<string> supportIds)
    {
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Valid = valid;
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
        Warnings = warnings ?? throw new ArgumentNullException(nameof(warnings));
        Surfaces = surfaces ?? throw new ArgumentNullException(nameof(surfaces));
        Basis = basis ?? throw new ArgumentNullException(nameof(basis));
        DirectRules = directRules ?? throw new ArgumentNullException(nameof(directRules));
        ComputedRules = computedRules ?? throw new ArgumentNullException(nameof(computedRules));
        OverriddenRules = overriddenRules ?? throw new ArgumentNullException(nameof(overriddenRules));
        SupportIds = supportIds ?? throw new ArgumentNullException(nameof(supportIds));
    }

    /// <summary>Effective compiled assertions, listed in print order as a validate result's are.</summary>
    public IReadOnlyList<Assertion> Assertions { get; }

    /// <summary>The marking's own text: the facts its own output writes. For a scheme that declares <c>render.surfaces</c>, the own output is the default scope's surface in the view a whole takes there, which writes the facts of that scope its formats bind. For a scheme that declares one format for every marking, it is that format, which writes every category it binds, whatever the category's scope. Facts another declared surface writes are in <c>surfaces</c>; a fact a rule states that no declared output writes is reported as the limitation <c>fact-not-written</c>. Empty when the own output writes none of the marking's facts.</summary>
    public string Rendered { get; }

    /// <summary>Whether the compiled marking stands once settled, as <c>ValidateResult.valid</c> defines it.</summary>
    public bool Valid { get; }

    /// <summary>Validation errors from scheme processing.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Non-fatal scheme-processing warnings.</summary>
    public IReadOnlyList<Warning> Warnings { get; }

    /// <summary>Each other scope with a surface in <c>render.surfaces</c> whose output writes a fact of the marking, such as a record of authority, written in its default view and judged as that surface, in scheme order. A category default the scheme fills there counts, as the scheme's own rendering writes it. Always empty for a scheme that declares one format for every marking.</summary>
    public IReadOnlyList<RenderedSurface> Surfaces { get; }

    /// <summary>Each basis the marking rests on. More than one is the list a scheme's "several" wording points to.</summary>
    public IReadOnlyList<GuideBasis> Basis { get; }

    /// <summary>Direct rules contributing to the result.</summary>
    public IReadOnlyList<RuleReference> DirectRules { get; }

    /// <summary>The computed rules the decided rules activated, and which ones activated each.</summary>
    public IReadOnlyList<GuideComputedRule> ComputedRules { get; }

    /// <summary>Rules replaced by active overrides.</summary>
    public IReadOnlyList<RuleReference> OverriddenRules { get; }

    /// <summary>References into the evaluation support catalog.</summary>
    public IReadOnlyList<string> SupportIds { get; }

    /// <summary>Complete evaluation and process breakdown for the full profile.</summary>
    public GuideCompiledDetail? Detail { get; set; }
}

/// <summary>The guide evaluation and the validate answer a compiled result was built from.</summary>
public sealed record GuideCompiledDetail
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="evaluation">Complete guide evaluation breakdown.</param>
    /// <param name="process">What validate answers for the compiled assertions: the facts settled, whether they stand, and why not. A compiled marking is checked, not corrected, so it carries no fix paths.</param>
    public GuideCompiledDetail(EvaluationResult evaluation, ValidateResult process)
    {
        Evaluation = evaluation ?? throw new ArgumentNullException(nameof(evaluation));
        Process = process ?? throw new ArgumentNullException(nameof(process));
    }

    /// <summary>Complete guide evaluation breakdown.</summary>
    public EvaluationResult Evaluation { get; }

    /// <summary>What validate answers for the compiled assertions: the facts settled, whether they stand, and why not. A compiled marking is checked, not corrected, so it carries no fix paths.</summary>
    public ValidateResult Process { get; }
}

/// <summary>Determined and projected compilation for one document unit.</summary>
public sealed record GuideUnitEvaluation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="scopeId">Opaque stable scope identifier.</param>
    /// <param name="start">Zero-based inclusive UTF-8 byte offset.</param>
    /// <param name="end">Zero-based exclusive UTF-8 byte offset.</param>
    /// <param name="offsetEncoding">Frozen byte-offset encoding.</param>
    /// <param name="determined">Compilation over accepted findings and manual selections.</param>
    /// <param name="projected">Advisory compilation additionally assuming unresolved nominations.</param>
    /// <param name="proposed">The unit's authored marking raised to cover <paramref name="determined"/>. Null when <paramref name="determined"/> is null.</param>
    public GuideUnitEvaluation(string scopeId, int start, int end, string offsetEncoding, GuideCompiledResult? determined, GuideCompiledResult? projected, ProposedMarking? proposed)
    {
        ScopeId = scopeId ?? throw new ArgumentNullException(nameof(scopeId));
        Start = start;
        End = end;
        OffsetEncoding = offsetEncoding ?? throw new ArgumentNullException(nameof(offsetEncoding));
        Determined = determined;
        Projected = projected;
        Proposed = proposed;
    }

    /// <summary>Opaque stable scope identifier.</summary>
    public string ScopeId { get; }

    /// <summary>Zero-based inclusive UTF-8 byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive UTF-8 byte offset.</summary>
    public int End { get; }

    /// <summary>Frozen byte-offset encoding.</summary>
    public string OffsetEncoding { get; }

    /// <summary>Compilation over accepted findings and manual selections.</summary>
    public GuideCompiledResult? Determined { get; }

    /// <summary>Advisory compilation additionally assuming unresolved nominations.</summary>
    public GuideCompiledResult? Projected { get; }

    /// <summary>The unit's authored marking raised to cover <see cref="Determined"/>. Null when <see cref="Determined"/> is null.</summary>
    public ProposedMarking? Proposed { get; }
}

/// <summary>Complete evidence and compilation result for document guide evaluation.</summary>
public sealed record GuideContentEvaluation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="documentDigest">Digest of the exact evaluated document bytes.</param>
    /// <param name="nominations">Canonically ordered lexical nominations.</param>
    /// <param name="determinations">Validated analyst decisions.</param>
    /// <param name="manualSelections">Validated qualified manual selections.</param>
    /// <param name="unresolvedFindingIds">Nomination IDs the author still has to answer: those with no decision whose unit's marking does not already cover them.</param>
    /// <param name="acceptedFindingIds">Accepted nomination IDs.</param>
    /// <param name="rejectedFindingIds">Rejected nomination IDs.</param>
    /// <param name="supportCatalog">De-duplicated assertion support graph.</param>
    /// <param name="units">Compilation results for the document and authored parts.</param>
    /// <param name="limitations">Guide-dimension limitations.</param>
    public GuideContentEvaluation(string documentDigest, IReadOnlyList<GuideNomination> nominations, IReadOnlyList<GuideFindingDetermination> determinations, IReadOnlyList<ManualGuideSelection> manualSelections, IReadOnlyList<string> unresolvedFindingIds, IReadOnlyList<string> acceptedFindingIds, IReadOnlyList<string> rejectedFindingIds, IReadOnlyList<AssertionSupport> supportCatalog, IReadOnlyList<GuideUnitEvaluation> units, IReadOnlyList<AssessmentLimitation> limitations)
    {
        DocumentDigest = documentDigest ?? throw new ArgumentNullException(nameof(documentDigest));
        Nominations = nominations ?? throw new ArgumentNullException(nameof(nominations));
        Determinations = determinations ?? throw new ArgumentNullException(nameof(determinations));
        ManualSelections = manualSelections ?? throw new ArgumentNullException(nameof(manualSelections));
        UnresolvedFindingIds = unresolvedFindingIds ?? throw new ArgumentNullException(nameof(unresolvedFindingIds));
        AcceptedFindingIds = acceptedFindingIds ?? throw new ArgumentNullException(nameof(acceptedFindingIds));
        RejectedFindingIds = rejectedFindingIds ?? throw new ArgumentNullException(nameof(rejectedFindingIds));
        SupportCatalog = supportCatalog ?? throw new ArgumentNullException(nameof(supportCatalog));
        Units = units ?? throw new ArgumentNullException(nameof(units));
        Limitations = limitations ?? throw new ArgumentNullException(nameof(limitations));
    }

    /// <summary>Digest of the exact evaluated document bytes.</summary>
    public string DocumentDigest { get; }

    /// <summary>Canonically ordered lexical nominations.</summary>
    public IReadOnlyList<GuideNomination> Nominations { get; }

    /// <summary>Validated analyst decisions.</summary>
    public IReadOnlyList<GuideFindingDetermination> Determinations { get; }

    /// <summary>Validated qualified manual selections.</summary>
    public IReadOnlyList<ManualGuideSelection> ManualSelections { get; }

    /// <summary>Nomination IDs the author still has to answer: those with no decision whose unit's marking does not already cover them.</summary>
    public IReadOnlyList<string> UnresolvedFindingIds { get; }

    /// <summary>Accepted nomination IDs.</summary>
    public IReadOnlyList<string> AcceptedFindingIds { get; }

    /// <summary>Rejected nomination IDs.</summary>
    public IReadOnlyList<string> RejectedFindingIds { get; }

    /// <summary>De-duplicated assertion support graph.</summary>
    public IReadOnlyList<AssertionSupport> SupportCatalog { get; }

    /// <summary>Compilation results for the document and authored parts.</summary>
    public IReadOnlyList<GuideUnitEvaluation> Units { get; }

    /// <summary>Guide-dimension limitations.</summary>
    public IReadOnlyList<AssessmentLimitation> Limitations { get; }
}

/// <summary>Coverage of one guide unit against determined and projected requirements. Each report compares the authored marking with the facts the compiled marking's own output writes, as <c>GuideCompiledResult.Rendered</c> describes, and its <c>rendered</c> is that compiled marking's own text. With no authored marking, every such fact is missing, and the unit is covered only when there are none.</summary>
public sealed record GuideScopeCoverage
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="scopeId">Unit scope identifier.</param>
    /// <param name="determinedCoverage">Coverage against currently accepted/manual facts.</param>
    /// <param name="projectedCoverage">Advisory coverage assuming unresolved nominations are accepted.</param>
    public GuideScopeCoverage(string scopeId, CoverageReport? determinedCoverage, CoverageReport? projectedCoverage)
    {
        ScopeId = scopeId ?? throw new ArgumentNullException(nameof(scopeId));
        DeterminedCoverage = determinedCoverage;
        ProjectedCoverage = projectedCoverage;
    }

    /// <summary>Unit scope identifier.</summary>
    public string ScopeId { get; }

    /// <summary>Coverage against currently accepted/manual facts.</summary>
    public CoverageReport? DeterminedCoverage { get; }

    /// <summary>Advisory coverage assuming unresolved nominations are accepted.</summary>
    public CoverageReport? ProjectedCoverage { get; }
}

/// <summary>Guide dimension of a document audit.</summary>
public sealed record DocumentGuideAssessment
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">Conservative status of the determined compilation.</param>
    /// <param name="guides">Every guide the audit searched, in the order the Context holds them.</param>
    /// <param name="nominationCount">Number of lexical nominations.</param>
    /// <param name="unresolvedCount">Number of nominations the author still has to answer: those with no decision whose unit's marking does not already cover them.</param>
    /// <param name="acceptedCount">Number of accepted nominations.</param>
    /// <param name="rejectedCount">Number of rejected nominations.</param>
    /// <param name="evidenceSpanCount">Number of evidence spans.</param>
    /// <param name="unitCoverage">Determined/projected coverage for each evaluation unit.</param>
    /// <param name="determinedRequiredWhole">Whole-document requirement from accepted/manual facts.</param>
    /// <param name="projectedRequiredWhole">Advisory whole-document requirement including unresolved facts.</param>
    /// <param name="determinedWholeCoverage">Authored whole coverage of the determined requirement, compared on the facts its own output writes, as <c>GuideScopeCoverage</c> describes. Null when there is no determined requirement.</param>
    /// <param name="projectedWholeCoverage">Authored whole coverage of the projected requirement, compared as <c>DeterminedWholeCoverage</c> is.</param>
    /// <param name="proposedWhole">The authored whole raised to cover <paramref name="determinedRequiredWhole"/> and every part as proposed. Null when nothing is determined, and for a scheme that declares no whole.</param>
    public DocumentGuideAssessment(GuideCompilationStatus status, IReadOnlyList<GuideSummary> guides, int nominationCount, int unresolvedCount, int acceptedCount, int rejectedCount, int evidenceSpanCount, IReadOnlyList<GuideScopeCoverage> unitCoverage, GuideCompiledResult? determinedRequiredWhole, GuideCompiledResult? projectedRequiredWhole, CoverageReport? determinedWholeCoverage, CoverageReport? projectedWholeCoverage, ProposedWholeMarking? proposedWhole)
    {
        Status = status;
        Guides = guides ?? throw new ArgumentNullException(nameof(guides));
        NominationCount = nominationCount;
        UnresolvedCount = unresolvedCount;
        AcceptedCount = acceptedCount;
        RejectedCount = rejectedCount;
        EvidenceSpanCount = evidenceSpanCount;
        UnitCoverage = unitCoverage ?? throw new ArgumentNullException(nameof(unitCoverage));
        DeterminedRequiredWhole = determinedRequiredWhole;
        ProjectedRequiredWhole = projectedRequiredWhole;
        DeterminedWholeCoverage = determinedWholeCoverage;
        ProjectedWholeCoverage = projectedWholeCoverage;
        ProposedWhole = proposedWhole;
    }

    /// <summary>Conservative status of the determined compilation.</summary>
    public GuideCompilationStatus Status { get; }

    /// <summary>Every guide the audit searched, in the order the Context holds them.</summary>
    public IReadOnlyList<GuideSummary> Guides { get; }

    /// <summary>Number of lexical nominations.</summary>
    public int NominationCount { get; }

    /// <summary>Number of nominations the author still has to answer: those with no decision whose unit's marking does not already cover them.</summary>
    public int UnresolvedCount { get; }

    /// <summary>Number of accepted nominations.</summary>
    public int AcceptedCount { get; }

    /// <summary>Number of rejected nominations.</summary>
    public int RejectedCount { get; }

    /// <summary>Number of evidence spans.</summary>
    public int EvidenceSpanCount { get; }

    /// <summary>Determined/projected coverage for each evaluation unit.</summary>
    public IReadOnlyList<GuideScopeCoverage> UnitCoverage { get; }

    /// <summary>Whole-document requirement from accepted/manual facts.</summary>
    public GuideCompiledResult? DeterminedRequiredWhole { get; }

    /// <summary>Advisory whole-document requirement including unresolved facts.</summary>
    public GuideCompiledResult? ProjectedRequiredWhole { get; }

    /// <summary>Authored whole coverage of the determined requirement, compared on the facts its own output writes, as <c>GuideScopeCoverage</c> describes. Null when there is no determined requirement.</summary>
    public CoverageReport? DeterminedWholeCoverage { get; }

    /// <summary>Authored whole coverage of the projected requirement, compared as <c>DeterminedWholeCoverage</c> is.</summary>
    public CoverageReport? ProjectedWholeCoverage { get; }

    /// <summary>The authored whole raised to cover <see cref="DeterminedRequiredWhole"/> and every part as proposed. Null when nothing is determined, and for a scheme that declares no whole.</summary>
    public ProposedWholeMarking? ProposedWhole { get; }

    /// <summary>Evidence and unit detail, omitted by the summary profile.</summary>
    public GuideContentEvaluation? Evaluation { get; set; }
}

/// <summary>Resolved Context envelope returned by document audit.</summary>
public sealed record ContextDocumentAuditResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    /// <param name="responseProjection">Projection metadata, present only for document operations.</param>
    public ContextDocumentAuditResult(ContextResolution resolution, DocumentAuditReport result, DocumentResponseProjection responseProjection)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
        ResponseProjection = responseProjection ?? throw new ArgumentNullException(nameof(responseProjection));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public DocumentAuditReport Result { get; }

    /// <summary>Projection metadata, present only for document operations.</summary>
    public DocumentResponseProjection ResponseProjection { get; }
}

/// <summary>What a decision on a guide finding was, as the runtime keeps it.</summary>
public sealed record GuideDecisionRecord
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="decisionDigest">Digest of the decision and what it was decided about. It does not cover the time, the person, the person's reason or the result, so the same decision confirmed again, or by another person, has the same digest. A record is told apart by who decided and when.</param>
    /// <param name="decidedAt">When the runtime answered, as an ISO 8601 timestamp.</param>
    /// <param name="actor">The person who decided, as the host identified them. The runtime does not verify it.</param>
    /// <param name="findingId">The finding decided on.</param>
    /// <param name="decision">The decision.</param>
    /// <param name="guide">The guide the rule belongs to.</param>
    /// <param name="rule">The rule decided on.</param>
    /// <param name="ruleName">The rule's name.</param>
    /// <param name="passageText">The passage the finding was found in, cut on a character boundary at 8 KiB: 8192 bytes of UTF-8.</param>
    /// <param name="passageTruncated">True when <paramref name="passageText"/> was cut.</param>
    /// <param name="evidence">The evidence the rule matched, with the matched text.</param>
    /// <param name="documentDigest">SHA-256 digest of the exact accepted UTF-8 document bytes.</param>
    /// <param name="result">The whole marking the decision led to. Null when nothing was decided into one.</param>
    public GuideDecisionRecord(string decisionDigest, string decidedAt, GuideActor actor, string findingId, GuideFindingDecision decision, GuideSummary guide, RuleReference rule, string ruleName, string passageText, bool passageTruncated, IReadOnlyList<ContentEvidenceSpan> evidence, string documentDigest, GuideDecisionResult? result)
    {
        DecisionDigest = decisionDigest ?? throw new ArgumentNullException(nameof(decisionDigest));
        DecidedAt = decidedAt ?? throw new ArgumentNullException(nameof(decidedAt));
        Actor = actor ?? throw new ArgumentNullException(nameof(actor));
        FindingId = findingId ?? throw new ArgumentNullException(nameof(findingId));
        Decision = decision;
        Guide = guide ?? throw new ArgumentNullException(nameof(guide));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        RuleName = ruleName ?? throw new ArgumentNullException(nameof(ruleName));
        PassageText = passageText ?? throw new ArgumentNullException(nameof(passageText));
        PassageTruncated = passageTruncated;
        Evidence = evidence ?? throw new ArgumentNullException(nameof(evidence));
        DocumentDigest = documentDigest ?? throw new ArgumentNullException(nameof(documentDigest));
        Result = result;
    }

    /// <summary>Digest of the decision and what it was decided about. It is not unique per record: the same decision confirmed again has the same digest.</summary>
    public string DecisionDigest { get; }

    /// <summary>When the runtime answered, as an ISO 8601 timestamp.</summary>
    public string DecidedAt { get; }

    /// <summary>The person who decided, as the host identified them. The runtime does not verify it.</summary>
    public GuideActor Actor { get; }

    /// <summary>The finding decided on.</summary>
    public string FindingId { get; }

    /// <summary>The decision.</summary>
    public GuideFindingDecision Decision { get; }

    /// <summary>The guide the rule belongs to.</summary>
    public GuideSummary Guide { get; }

    /// <summary>The rule decided on.</summary>
    public RuleReference Rule { get; }

    /// <summary>The rule's name.</summary>
    public string RuleName { get; }

    /// <summary>The passage the finding was found in, cut on a character boundary at 8 KiB: 8192 bytes of UTF-8.</summary>
    public string PassageText { get; }

    /// <summary>True when <see cref="PassageText"/> was cut.</summary>
    public bool PassageTruncated { get; }

    /// <summary>The evidence the rule matched, with the matched text.</summary>
    public IReadOnlyList<ContentEvidenceSpan> Evidence { get; }

    /// <summary>SHA-256 digest of the exact accepted UTF-8 document bytes.</summary>
    public string DocumentDigest { get; }

    /// <summary>The whole marking the decision led to. Null when nothing was decided into one.</summary>
    public GuideDecisionResult? Result { get; }

    /// <summary>The analyst's note, when one was given.</summary>
    public string? Reason { get; set; }

    /// <summary>How the decision proposal was drafted, when the host said.</summary>
    public DecisionProposalOrigin? ProposalOrigin { get; set; }

    /// <summary>The rule's reference in its guide, such as an item number.</summary>
    public string? Reference { get; set; }

    /// <summary>The document's date, when the request gave one: a real calendar date, as <c>YYYY-MM-DD</c>.</summary>
    public string? DocumentDate { get; set; }
}

/// <summary>The whole marking a decision led to.</summary>
public sealed record GuideDecisionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rendered">The marking's own text, as <c>GuideCompiledResult.Rendered</c> defines it.</param>
    /// <param name="assertions">The facts the marking states.</param>
    /// <param name="surfaces">The marking's other surfaces that hold facts, as <c>GuideCompiledResult.Surfaces</c> defines them.</param>
    /// <param name="basis">Each basis the marking rests on.</param>
    public GuideDecisionResult(string rendered, IReadOnlyList<AssertionReference> assertions, IReadOnlyList<RenderedSurface> surfaces, IReadOnlyList<GuideBasis> basis)
    {
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Surfaces = surfaces ?? throw new ArgumentNullException(nameof(surfaces));
        Basis = basis ?? throw new ArgumentNullException(nameof(basis));
    }

    /// <summary>The marking's own text, as <c>GuideCompiledResult.Rendered</c> defines it.</summary>
    public string Rendered { get; }

    /// <summary>The facts the marking states.</summary>
    public IReadOnlyList<AssertionReference> Assertions { get; }

    /// <summary>The marking's other surfaces that hold facts, as <c>GuideCompiledResult.Surfaces</c> defines them.</summary>
    public IReadOnlyList<RenderedSurface> Surfaces { get; }

    /// <summary>Each basis the marking rests on.</summary>
    public IReadOnlyList<GuideBasis> Basis { get; }
}

/// <summary>The outcome of recording a decision on a guide finding.</summary>
public sealed record DocumentDecisionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="recorded">True only when the runtime's audit log wrote and synced the record. An in-process engine and a runtime with no audit log answer false.</param>
    /// <param name="record">The record, always in full whatever the response profile. When <paramref name="recorded"/> is false it is what the runtime would keep.</param>
    /// <param name="report">The audit with the decision applied.</param>
    public DocumentDecisionResult(bool recorded, GuideDecisionRecord record, DocumentAuditReport report)
    {
        Recorded = recorded;
        Record = record ?? throw new ArgumentNullException(nameof(record));
        Report = report ?? throw new ArgumentNullException(nameof(report));
    }

    /// <summary>True only when the runtime's audit log wrote and synced the record.</summary>
    public bool Recorded { get; }

    /// <summary>The record, always in full whatever the response profile.</summary>
    public GuideDecisionRecord Record { get; }

    /// <summary>The audit with the decision applied.</summary>
    public DocumentAuditReport Report { get; }
}

/// <summary>Resolved Context envelope returned by recording a decision on a guide finding.</summary>
public sealed record ContextDocumentDecisionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    /// <param name="responseProjection">Projection metadata, present only for document operations.</param>
    public ContextDocumentDecisionResult(ContextResolution resolution, DocumentDecisionResult result, DocumentResponseProjection responseProjection)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
        ResponseProjection = responseProjection ?? throw new ArgumentNullException(nameof(responseProjection));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public DocumentDecisionResult Result { get; }

    /// <summary>Projection metadata, present only for document operations.</summary>
    public DocumentResponseProjection ResponseProjection { get; }
}
