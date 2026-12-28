// Code generated from the vendored contract@ba53d97d76a76ade7395e99d5b24c999dc5869ecd0b81a329b94ffb628e513d2 by gen.mjs@cc7323395b361d29e62216096ffc8093882d464d29e83e064540f258f7f04410. DO NOT EDIT.
// Re-run via: make regen
#nullable enable

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EzClassify;

/// <summary>Closed artifact families participating in a composed operation.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ArtifactKind>))]
public readonly struct ArtifactKind : IEquatable<ArtifactKind>, IWireToken<ArtifactKind>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ArtifactKind(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>scheme</c> token.</summary>
    public static ArtifactKind Scheme { get; } = new("scheme");

    /// <summary>The <c>layer</c> token.</summary>
    public static ArtifactKind Layer { get; } = new("layer");

    /// <summary>The <c>guide</c> token.</summary>
    public static ArtifactKind Guide { get; } = new("guide");

    /// <summary>The <c>access</c> token.</summary>
    public static ArtifactKind Access { get; } = new("access");

    /// <summary>The <c>crosswalk</c> token.</summary>
    public static ArtifactKind Crosswalk { get; } = new("crosswalk");

    /// <summary>The <c>context</c> token.</summary>
    public static ArtifactKind Context { get; } = new("context");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "scheme" or "layer" or "guide" or "access" or "crosswalk" or "context";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ArtifactKind Parse(string value) => WireToken.Parse<ArtifactKind>(value, nameof(ArtifactKind));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ArtifactKind result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ArtifactKind));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ArtifactKind other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ArtifactKind other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ArtifactKind left, ArtifactKind right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ArtifactKind left, ArtifactKind right) => !left.Equals(right);

    string? IWireToken<ArtifactKind>.Token => _value;
    ArtifactKind IWireToken<ArtifactKind>.FromToken(string value) => new(value);
}

/// <summary>Confidence assigned to an assertion by the processing pipeline.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<AssertionConfidence>))]
public readonly struct AssertionConfidence : IEquatable<AssertionConfidence>, IWireToken<AssertionConfidence>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public AssertionConfidence(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>certain</c> token.</summary>
    public static AssertionConfidence Certain { get; } = new("certain");

    /// <summary>The <c>inferred</c> token.</summary>
    public static AssertionConfidence Inferred { get; } = new("inferred");

    /// <summary>The <c>repaired</c> token.</summary>
    public static AssertionConfidence Repaired { get; } = new("repaired");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "certain" or "inferred" or "repaired";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static AssertionConfidence Parse(string value) => WireToken.Parse<AssertionConfidence>(value, nameof(AssertionConfidence));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out AssertionConfidence result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(AssertionConfidence));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(AssertionConfidence other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is AssertionConfidence other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(AssertionConfidence left, AssertionConfidence right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(AssertionConfidence left, AssertionConfidence right) => !left.Equals(right);

    string? IWireToken<AssertionConfidence>.Token => _value;
    AssertionConfidence IWireToken<AssertionConfidence>.FromToken(string value) => new(value);
}

/// <summary>One spelling of a calendar date. The canonical spelling is the one a value is stored in; the others are read on input and written per view.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<CalendarDateSpelling>))]
public readonly struct CalendarDateSpelling : IEquatable<CalendarDateSpelling>, IWireToken<CalendarDateSpelling>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public CalendarDateSpelling(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>YYYYMMDD</c> token.</summary>
    public static CalendarDateSpelling Compact { get; } = new("YYYYMMDD");

    /// <summary>The <c>YYYY-MM-DD</c> token.</summary>
    public static CalendarDateSpelling Hyphenated { get; } = new("YYYY-MM-DD");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "YYYYMMDD" or "YYYY-MM-DD";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static CalendarDateSpelling Parse(string value) => WireToken.Parse<CalendarDateSpelling>(value, nameof(CalendarDateSpelling));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out CalendarDateSpelling result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(CalendarDateSpelling));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(CalendarDateSpelling other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is CalendarDateSpelling other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(CalendarDateSpelling left, CalendarDateSpelling right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(CalendarDateSpelling left, CalendarDateSpelling right) => !left.Equals(right);

    string? IWireToken<CalendarDateSpelling>.Token => _value;
    CalendarDateSpelling IWireToken<CalendarDateSpelling>.FromToken(string value) => new(value);
}

/// <summary>Discrete mutation represented by an engine <c>Change</c>.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ChangeAction>))]
public readonly struct ChangeAction : IEquatable<ChangeAction>, IWireToken<ChangeAction>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ChangeAction(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>add</c> token.</summary>
    public static ChangeAction Add { get; } = new("add");

    /// <summary>The <c>remove</c> token.</summary>
    public static ChangeAction Remove { get; } = new("remove");

    /// <summary>The <c>replace</c> token.</summary>
    public static ChangeAction Replace { get; } = new("replace");

    /// <summary>The <c>reorder</c> token.</summary>
    public static ChangeAction Reorder { get; } = new("reorder");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "add" or "remove" or "replace" or "reorder";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ChangeAction Parse(string value) => WireToken.Parse<ChangeAction>(value, nameof(ChangeAction));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ChangeAction result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ChangeAction));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ChangeAction other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ChangeAction other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ChangeAction left, ChangeAction right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ChangeAction left, ChangeAction right) => !left.Equals(right);

    string? IWireToken<ChangeAction>.Token => _value;
    ChangeAction IWireToken<ChangeAction>.FromToken(string value) => new(value);
}

/// <summary>What one component of a <c>composite</c> encoding stands for: free text, or a reference to known concepts.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<CompositeEncodingFieldType>))]
public readonly struct CompositeEncodingFieldType : IEquatable<CompositeEncodingFieldType>, IWireToken<CompositeEncodingFieldType>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public CompositeEncodingFieldType(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>text</c> token.</summary>
    public static CompositeEncodingFieldType Text { get; } = new("text");

    /// <summary>The <c>concept</c> token.</summary>
    public static CompositeEncodingFieldType Concept { get; } = new("concept");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "text" or "concept";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static CompositeEncodingFieldType Parse(string value) => WireToken.Parse<CompositeEncodingFieldType>(value, nameof(CompositeEncodingFieldType));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out CompositeEncodingFieldType result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(CompositeEncodingFieldType));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(CompositeEncodingFieldType other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is CompositeEncodingFieldType other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(CompositeEncodingFieldType left, CompositeEncodingFieldType right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(CompositeEncodingFieldType left, CompositeEncodingFieldType right) => !left.Equals(right);

    string? IWireToken<CompositeEncodingFieldType>.Token => _value;
    CompositeEncodingFieldType IWireToken<CompositeEncodingFieldType>.FromToken(string value) => new(value);
}

/// <summary>What kind of notice a concept carries.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ConceptNoticeType>))]
public readonly struct ConceptNoticeType : IEquatable<ConceptNoticeType>, IWireToken<ConceptNoticeType>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ConceptNoticeType(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>warning</c> token.</summary>
    public static ConceptNoticeType Warning { get; } = new("warning");

    /// <summary>The <c>admonition</c> token.</summary>
    public static ConceptNoticeType Admonition { get; } = new("admonition");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "warning" or "admonition";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ConceptNoticeType Parse(string value) => WireToken.Parse<ConceptNoticeType>(value, nameof(ConceptNoticeType));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ConceptNoticeType result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ConceptNoticeType));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ConceptNoticeType other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ConceptNoticeType other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ConceptNoticeType left, ConceptNoticeType right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ConceptNoticeType left, ConceptNoticeType right) => !left.Equals(right);

    string? IWireToken<ConceptNoticeType>.Token => _value;
    ConceptNoticeType IWireToken<ConceptNoticeType>.FromToken(string value) => new(value);
}

/// <summary>What one scheme is to the Context that holds it.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ContextSchemeRole>))]
public readonly struct ContextSchemeRole : IEquatable<ContextSchemeRole>, IWireToken<ContextSchemeRole>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ContextSchemeRole(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>primary</c> token.</summary>
    public static ContextSchemeRole Primary { get; } = new("primary");

    /// <summary>The <c>crosswalk-source</c> token.</summary>
    public static ContextSchemeRole CrosswalkSource { get; } = new("crosswalk-source");

    /// <summary>The <c>crosswalk-target</c> token.</summary>
    public static ContextSchemeRole CrosswalkTarget { get; } = new("crosswalk-target");

    /// <summary>The <c>additional</c> token.</summary>
    public static ContextSchemeRole Additional { get; } = new("additional");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "primary" or "crosswalk-source" or "crosswalk-target" or "additional";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ContextSchemeRole Parse(string value) => WireToken.Parse<ContextSchemeRole>(value, nameof(ContextSchemeRole));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ContextSchemeRole result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ContextSchemeRole));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ContextSchemeRole other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ContextSchemeRole other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ContextSchemeRole left, ContextSchemeRole right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ContextSchemeRole left, ContextSchemeRole right) => !left.Equals(right);

    string? IWireToken<ContextSchemeRole>.Token => _value;
    ContextSchemeRole IWireToken<ContextSchemeRole>.FromToken(string value) => new(value);
}

/// <summary>Completion state of a crosswalk that reached target-scheme processing.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<CrosswalkCompletedTranslationStatus>))]
public readonly struct CrosswalkCompletedTranslationStatus : IEquatable<CrosswalkCompletedTranslationStatus>, IWireToken<CrosswalkCompletedTranslationStatus>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public CrosswalkCompletedTranslationStatus(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>complete</c> token.</summary>
    public static CrosswalkCompletedTranslationStatus Complete { get; } = new("complete");

    /// <summary>The <c>partial</c> token.</summary>
    public static CrosswalkCompletedTranslationStatus Partial { get; } = new("partial");

    /// <summary>The <c>invalid-source</c> token.</summary>
    public static CrosswalkCompletedTranslationStatus InvalidSource { get; } = new("invalid-source");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "complete" or "partial" or "invalid-source";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static CrosswalkCompletedTranslationStatus Parse(string value) => WireToken.Parse<CrosswalkCompletedTranslationStatus>(value, nameof(CrosswalkCompletedTranslationStatus));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out CrosswalkCompletedTranslationStatus result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(CrosswalkCompletedTranslationStatus));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(CrosswalkCompletedTranslationStatus other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is CrosswalkCompletedTranslationStatus other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(CrosswalkCompletedTranslationStatus left, CrosswalkCompletedTranslationStatus right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(CrosswalkCompletedTranslationStatus left, CrosswalkCompletedTranslationStatus right) => !left.Equals(right);

    string? IWireToken<CrosswalkCompletedTranslationStatus>.Token => _value;
    CrosswalkCompletedTranslationStatus IWireToken<CrosswalkCompletedTranslationStatus>.FromToken(string value) => new(value);
}

/// <summary>Decision a reviewed crosswalk makes for one source assertion.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<CrosswalkDisposition>))]
public readonly struct CrosswalkDisposition : IEquatable<CrosswalkDisposition>, IWireToken<CrosswalkDisposition>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public CrosswalkDisposition(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>carry</c> token.</summary>
    public static CrosswalkDisposition Carry { get; } = new("carry");

    /// <summary>The <c>review</c> token.</summary>
    public static CrosswalkDisposition Review { get; } = new("review");

    /// <summary>The <c>omit</c> token.</summary>
    public static CrosswalkDisposition Omit { get; } = new("omit");

    /// <summary>The <c>forbid</c> token.</summary>
    public static CrosswalkDisposition Forbid { get; } = new("forbid");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "carry" or "review" or "omit" or "forbid";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static CrosswalkDisposition Parse(string value) => WireToken.Parse<CrosswalkDisposition>(value, nameof(CrosswalkDisposition));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out CrosswalkDisposition result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(CrosswalkDisposition));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(CrosswalkDisposition other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is CrosswalkDisposition other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(CrosswalkDisposition left, CrosswalkDisposition right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(CrosswalkDisposition left, CrosswalkDisposition right) => !left.Equals(right);

    string? IWireToken<CrosswalkDisposition>.Token => _value;
    CrosswalkDisposition IWireToken<CrosswalkDisposition>.FromToken(string value) => new(value);
}

/// <summary>Strategy for choosing one candidate from a reviewed cross-field decision.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<CrosswalkSelectionStrategy>))]
public readonly struct CrosswalkSelectionStrategy : IEquatable<CrosswalkSelectionStrategy>, IWireToken<CrosswalkSelectionStrategy>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public CrosswalkSelectionStrategy(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>first-match</c> token.</summary>
    public static CrosswalkSelectionStrategy FirstMatch { get; } = new("first-match");

    /// <summary>The <c>most-matches</c> token.</summary>
    public static CrosswalkSelectionStrategy MostMatches { get; } = new("most-matches");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "first-match" or "most-matches";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static CrosswalkSelectionStrategy Parse(string value) => WireToken.Parse<CrosswalkSelectionStrategy>(value, nameof(CrosswalkSelectionStrategy));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out CrosswalkSelectionStrategy result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(CrosswalkSelectionStrategy));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(CrosswalkSelectionStrategy other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is CrosswalkSelectionStrategy other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(CrosswalkSelectionStrategy left, CrosswalkSelectionStrategy right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(CrosswalkSelectionStrategy left, CrosswalkSelectionStrategy right) => !left.Equals(right);

    string? IWireToken<CrosswalkSelectionStrategy>.Token => _value;
    CrosswalkSelectionStrategy IWireToken<CrosswalkSelectionStrategy>.FromToken(string value) => new(value);
}

/// <summary>Describes how a decision proposal entered the analyst workflow.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<DecisionProposalOrigin>))]
public readonly struct DecisionProposalOrigin : IEquatable<DecisionProposalOrigin>, IWireToken<DecisionProposalOrigin>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public DecisionProposalOrigin(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>analyst-authored</c> token.</summary>
    public static DecisionProposalOrigin AnalystAuthored { get; } = new("analyst-authored");

    /// <summary>The <c>agent-drafted</c> token.</summary>
    public static DecisionProposalOrigin AgentDrafted { get; } = new("agent-drafted");

    /// <summary>The <c>host-imported</c> token.</summary>
    public static DecisionProposalOrigin HostImported { get; } = new("host-imported");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "analyst-authored" or "agent-drafted" or "host-imported";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static DecisionProposalOrigin Parse(string value) => WireToken.Parse<DecisionProposalOrigin>(value, nameof(DecisionProposalOrigin));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out DecisionProposalOrigin result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(DecisionProposalOrigin));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(DecisionProposalOrigin other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is DecisionProposalOrigin other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(DecisionProposalOrigin left, DecisionProposalOrigin right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(DecisionProposalOrigin left, DecisionProposalOrigin right) => !left.Equals(right);

    string? IWireToken<DecisionProposalOrigin>.Token => _value;
    DecisionProposalOrigin IWireToken<DecisionProposalOrigin>.FromToken(string value) => new(value);
}

/// <summary>Structural verdict derived from authored document markings. Every value describes the text the audit scanned: under a <c>scan-incomplete</c> limitation the rest of the document was not scanned.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<DocumentOverallVerdict>))]
public readonly struct DocumentOverallVerdict : IEquatable<DocumentOverallVerdict>, IWireToken<DocumentOverallVerdict>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public DocumentOverallVerdict(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>pass</c> token.</summary>
    public static DocumentOverallVerdict Pass { get; } = new("pass");

    /// <summary>The <c>inadequate-coverage</c> token.</summary>
    public static DocumentOverallVerdict InadequateCoverage { get; } = new("inadequate-coverage");

    /// <summary>The <c>procedural-gap</c> token.</summary>
    public static DocumentOverallVerdict ProceduralGap { get; } = new("procedural-gap");

    /// <summary>The <c>mixed</c> token.</summary>
    public static DocumentOverallVerdict Mixed { get; } = new("mixed");

    /// <summary>The <c>unmarked</c> token.</summary>
    public static DocumentOverallVerdict Unmarked { get; } = new("unmarked");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "pass" or "inadequate-coverage" or "procedural-gap" or "mixed" or "unmarked";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static DocumentOverallVerdict Parse(string value) => WireToken.Parse<DocumentOverallVerdict>(value, nameof(DocumentOverallVerdict));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out DocumentOverallVerdict result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(DocumentOverallVerdict));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(DocumentOverallVerdict other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is DocumentOverallVerdict other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(DocumentOverallVerdict left, DocumentOverallVerdict right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(DocumentOverallVerdict left, DocumentOverallVerdict right) => !left.Equals(right);

    string? IWireToken<DocumentOverallVerdict>.Token => _value;
    DocumentOverallVerdict IWireToken<DocumentOverallVerdict>.FromToken(string value) => new(value);
}

/// <summary>Controls how much evidence detail a document operation returns.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<DocumentResponseProfile>))]
public readonly struct DocumentResponseProfile : IEquatable<DocumentResponseProfile>, IWireToken<DocumentResponseProfile>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public DocumentResponseProfile(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>summary</c> token.</summary>
    public static DocumentResponseProfile Summary { get; } = new("summary");

    /// <summary>The <c>standard</c> token.</summary>
    public static DocumentResponseProfile Standard { get; } = new("standard");

    /// <summary>The <c>full</c> token.</summary>
    public static DocumentResponseProfile Full { get; } = new("full");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "summary" or "standard" or "full";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static DocumentResponseProfile Parse(string value) => WireToken.Parse<DocumentResponseProfile>(value, nameof(DocumentResponseProfile));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out DocumentResponseProfile result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(DocumentResponseProfile));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(DocumentResponseProfile other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is DocumentResponseProfile other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(DocumentResponseProfile left, DocumentResponseProfile right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(DocumentResponseProfile left, DocumentResponseProfile right) => !left.Equals(right);

    string? IWireToken<DocumentResponseProfile>.Token => _value;
    DocumentResponseProfile IWireToken<DocumentResponseProfile>.FromToken(string value) => new(value);
}

/// <summary>Whether a heading is written before or after the values it heads.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<FormatHeaderPosition>))]
public readonly struct FormatHeaderPosition : IEquatable<FormatHeaderPosition>, IWireToken<FormatHeaderPosition>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public FormatHeaderPosition(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>prefix</c> token.</summary>
    public static FormatHeaderPosition Prefix { get; } = new("prefix");

    /// <summary>The <c>suffix</c> token.</summary>
    public static FormatHeaderPosition Suffix { get; } = new("suffix");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "prefix" or "suffix";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static FormatHeaderPosition Parse(string value) => WireToken.Parse<FormatHeaderPosition>(value, nameof(FormatHeaderPosition));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out FormatHeaderPosition result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(FormatHeaderPosition));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(FormatHeaderPosition other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is FormatHeaderPosition other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(FormatHeaderPosition left, FormatHeaderPosition right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(FormatHeaderPosition left, FormatHeaderPosition right) => !left.Equals(right);

    string? IWireToken<FormatHeaderPosition>.Token => _value;
    FormatHeaderPosition IWireToken<FormatHeaderPosition>.FromToken(string value) => new(value);
}

/// <summary>How a format's text is framed: plain text or XML attributes on one element.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<FormatSyntaxType>))]
public readonly struct FormatSyntaxType : IEquatable<FormatSyntaxType>, IWireToken<FormatSyntaxType>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public FormatSyntaxType(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>Plain text.</summary>
    public static FormatSyntaxType Text { get; } = new("text");

    /// <summary>XML attributes on one element.</summary>
    public static FormatSyntaxType XmlAttributes { get; } = new("xml-attributes");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "text" or "xml-attributes";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static FormatSyntaxType Parse(string value) => WireToken.Parse<FormatSyntaxType>(value, nameof(FormatSyntaxType));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out FormatSyntaxType result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(FormatSyntaxType));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(FormatSyntaxType other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is FormatSyntaxType other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(FormatSyntaxType left, FormatSyntaxType right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(FormatSyntaxType left, FormatSyntaxType right) => !left.Equals(right);

    string? IWireToken<FormatSyntaxType>.Token => _value;
    FormatSyntaxType IWireToken<FormatSyntaxType>.FromToken(string value) => new(value);
}

/// <summary>Closed status of the analyst-determined guide compilation dimension. <c>determined-sufficient</c> means every accepted finding's unit meets what is called for and the whole meets what the guidance calls for on the document, as the audit's coverage reports state.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<GuideCompilationStatus>))]
public readonly struct GuideCompilationStatus : IEquatable<GuideCompilationStatus>, IWireToken<GuideCompilationStatus>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public GuideCompilationStatus(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>not-evaluated</c> token.</summary>
    public static GuideCompilationStatus NotEvaluated { get; } = new("not-evaluated");

    /// <summary>The <c>no-findings</c> token.</summary>
    public static GuideCompilationStatus NoFindings { get; } = new("no-findings");

    /// <summary>The <c>pending-determination</c> token.</summary>
    public static GuideCompilationStatus PendingDetermination { get; } = new("pending-determination");

    /// <summary>The <c>determined-sufficient</c> token.</summary>
    public static GuideCompilationStatus DeterminedSufficient { get; } = new("determined-sufficient");

    /// <summary>The <c>determined-insufficient</c> token.</summary>
    public static GuideCompilationStatus DeterminedInsufficient { get; } = new("determined-insufficient");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "not-evaluated" or "no-findings" or "pending-determination" or "determined-sufficient" or "determined-insufficient";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static GuideCompilationStatus Parse(string value) => WireToken.Parse<GuideCompilationStatus>(value, nameof(GuideCompilationStatus));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out GuideCompilationStatus result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(GuideCompilationStatus));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(GuideCompilationStatus other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GuideCompilationStatus other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(GuideCompilationStatus left, GuideCompilationStatus right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(GuideCompilationStatus left, GuideCompilationStatus right) => !left.Equals(right);

    string? IWireToken<GuideCompilationStatus>.Token => _value;
    GuideCompilationStatus IWireToken<GuideCompilationStatus>.FromToken(string value) => new(value);
}

/// <summary>Authority state of a fact used by guide compilation.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<GuideFactKind>))]
public readonly struct GuideFactKind : IEquatable<GuideFactKind>, IWireToken<GuideFactKind>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public GuideFactKind(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>accepted-finding</c> token.</summary>
    public static GuideFactKind AcceptedFinding { get; } = new("accepted-finding");

    /// <summary>The <c>manual-selection</c> token.</summary>
    public static GuideFactKind ManualSelection { get; } = new("manual-selection");

    /// <summary>The <c>projected-finding</c> token.</summary>
    public static GuideFactKind ProjectedFinding { get; } = new("projected-finding");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "accepted-finding" or "manual-selection" or "projected-finding";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static GuideFactKind Parse(string value) => WireToken.Parse<GuideFactKind>(value, nameof(GuideFactKind));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out GuideFactKind result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(GuideFactKind));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(GuideFactKind other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GuideFactKind other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(GuideFactKind left, GuideFactKind right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(GuideFactKind left, GuideFactKind right) => !left.Equals(right);

    string? IWireToken<GuideFactKind>.Token => _value;
    GuideFactKind IWireToken<GuideFactKind>.FromToken(string value) => new(value);
}

/// <summary>Analyst determination for a nominated guide finding.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<GuideFindingDecision>))]
public readonly struct GuideFindingDecision : IEquatable<GuideFindingDecision>, IWireToken<GuideFindingDecision>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public GuideFindingDecision(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>accepted</c> token.</summary>
    public static GuideFindingDecision Accepted { get; } = new("accepted");

    /// <summary>The <c>rejected</c> token.</summary>
    public static GuideFindingDecision Rejected { get; } = new("rejected");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "accepted" or "rejected";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static GuideFindingDecision Parse(string value) => WireToken.Parse<GuideFindingDecision>(value, nameof(GuideFindingDecision));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out GuideFindingDecision result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(GuideFindingDecision));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(GuideFindingDecision other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is GuideFindingDecision other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(GuideFindingDecision left, GuideFindingDecision right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(GuideFindingDecision left, GuideFindingDecision right) => !left.Equals(right);

    string? IWireToken<GuideFindingDecision>.Token => _value;
    GuideFindingDecision IWireToken<GuideFindingDecision>.FromToken(string value) => new(value);
}

/// <summary>Structural role of a marking within a processing operation.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ProcessingRole>))]
public readonly struct ProcessingRole : IEquatable<ProcessingRole>, IWireToken<ProcessingRole>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ProcessingRole(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>whole</c> token.</summary>
    public static ProcessingRole Whole { get; } = new("whole");

    /// <summary>The <c>part</c> token.</summary>
    public static ProcessingRole Part { get; } = new("part");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "whole" or "part";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ProcessingRole Parse(string value) => WireToken.Parse<ProcessingRole>(value, nameof(ProcessingRole));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ProcessingRole result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ProcessingRole));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ProcessingRole other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ProcessingRole other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ProcessingRole left, ProcessingRole right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ProcessingRole left, ProcessingRole right) => !left.Equals(right);

    string? IWireToken<ProcessingRole>.Token => _value;
    ProcessingRole IWireToken<ProcessingRole>.FromToken(string value) => new(value);
}

/// <summary>Readiness warning codes a runtime replica reports on its readiness probe.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ReadinessWarning>))]
public readonly struct ReadinessWarning : IEquatable<ReadinessWarning>, IWireToken<ReadinessWarning>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ReadinessWarning(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>audit-degraded</c> token.</summary>
    public static ReadinessWarning AuditDegraded { get; } = new("audit-degraded");

    /// <summary>The <c>application-allowance-exceeded</c> token.</summary>
    public static ReadinessWarning ApplicationAllowanceExceeded { get; } = new("application-allowance-exceeded");

    /// <summary>The <c>generation-refused</c> token.</summary>
    public static ReadinessWarning GenerationRefused { get; } = new("generation-refused");

    /// <summary>The <c>desired-state-stale</c> token.</summary>
    public static ReadinessWarning DesiredStateStale { get; } = new("desired-state-stale");

    /// <summary>The <c>content-refused</c> token.</summary>
    public static ReadinessWarning ContentRefused { get; } = new("content-refused");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "audit-degraded" or "application-allowance-exceeded" or "generation-refused" or "desired-state-stale" or "content-refused";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ReadinessWarning Parse(string value) => WireToken.Parse<ReadinessWarning>(value, nameof(ReadinessWarning));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ReadinessWarning result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ReadinessWarning));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ReadinessWarning other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ReadinessWarning other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ReadinessWarning left, ReadinessWarning right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ReadinessWarning left, ReadinessWarning right) => !left.Equals(right);

    string? IWireToken<ReadinessWarning>.Token => _value;
    ReadinessWarning IWireToken<ReadinessWarning>.FromToken(string value) => new(value);
}

/// <summary>Replica readiness state reported by GET /v1/ready. <c>ready</c> once the replica may receive traffic after RuntimeHost initialization and required-artifact checks. License expiration never takes a mission runtime out of service.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ReadyStatus>))]
public readonly struct ReadyStatus : IEquatable<ReadyStatus>, IWireToken<ReadyStatus>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ReadyStatus(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>ready</c> token.</summary>
    public static ReadyStatus Ready { get; } = new("ready");

    /// <summary>The <c>starting</c> token.</summary>
    public static ReadyStatus Starting { get; } = new("starting");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "ready" or "starting";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ReadyStatus Parse(string value) => WireToken.Parse<ReadyStatus>(value, nameof(ReadyStatus));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ReadyStatus result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ReadyStatus));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ReadyStatus other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ReadyStatus other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ReadyStatus left, ReadyStatus right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ReadyStatus left, ReadyStatus right) => !left.Equals(right);

    string? IWireToken<ReadyStatus>.Token => _value;
    ReadyStatus IWireToken<ReadyStatus>.FromToken(string value) => new(value);
}

/// <summary>Why recognition rewrote one span of the input on the way to a reading.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<RecognitionCorrectionReason>))]
public readonly struct RecognitionCorrectionReason : IEquatable<RecognitionCorrectionReason>, IWireToken<RecognitionCorrectionReason>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public RecognitionCorrectionReason(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>case</c> token.</summary>
    public static RecognitionCorrectionReason Case { get; } = new("case");

    /// <summary>The <c>alias</c> token.</summary>
    public static RecognitionCorrectionReason Alias { get; } = new("alias");

    /// <summary>The <c>order</c> token.</summary>
    public static RecognitionCorrectionReason Order { get; } = new("order");

    /// <summary>The <c>separator</c> token.</summary>
    public static RecognitionCorrectionReason Separator { get; } = new("separator");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "case" or "alias" or "order" or "separator";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static RecognitionCorrectionReason Parse(string value) => WireToken.Parse<RecognitionCorrectionReason>(value, nameof(RecognitionCorrectionReason));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out RecognitionCorrectionReason result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(RecognitionCorrectionReason));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(RecognitionCorrectionReason other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is RecognitionCorrectionReason other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(RecognitionCorrectionReason left, RecognitionCorrectionReason right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(RecognitionCorrectionReason left, RecognitionCorrectionReason right) => !left.Equals(right);

    string? IWireToken<RecognitionCorrectionReason>.Token => _value;
    RecognitionCorrectionReason IWireToken<RecognitionCorrectionReason>.FromToken(string value) => new(value);
}

/// <summary>The ceilings recognition can reach.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<RecognitionLimit>))]
public readonly struct RecognitionLimit : IEquatable<RecognitionLimit>, IWireToken<RecognitionLimit>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public RecognitionLimit(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>input-length</c> token.</summary>
    public static RecognitionLimit InputLength { get; } = new("input-length");

    /// <summary>The <c>transitions</c> token.</summary>
    public static RecognitionLimit Transitions { get; } = new("transitions");

    /// <summary>The <c>lookups</c> token.</summary>
    public static RecognitionLimit Lookups { get; } = new("lookups");

    /// <summary>The <c>live-states</c> token.</summary>
    public static RecognitionLimit LiveStates { get; } = new("live-states");

    /// <summary>The <c>sweep</c> token.</summary>
    public static RecognitionLimit Sweep { get; } = new("sweep");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "input-length" or "transitions" or "lookups" or "live-states" or "sweep";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static RecognitionLimit Parse(string value) => WireToken.Parse<RecognitionLimit>(value, nameof(RecognitionLimit));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out RecognitionLimit result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(RecognitionLimit));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(RecognitionLimit other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is RecognitionLimit other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(RecognitionLimit left, RecognitionLimit right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(RecognitionLimit left, RecognitionLimit right) => !left.Equals(right);

    string? IWireToken<RecognitionLimit>.Token => _value;
    RecognitionLimit IWireToken<RecognitionLimit>.FromToken(string value) => new(value);
}

/// <summary>How far recognition got.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<RecognitionStatus>))]
public readonly struct RecognitionStatus : IEquatable<RecognitionStatus>, IWireToken<RecognitionStatus>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public RecognitionStatus(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>complete</c> token.</summary>
    public static RecognitionStatus Complete { get; } = new("complete");

    /// <summary>The <c>partial</c> token.</summary>
    public static RecognitionStatus Partial { get; } = new("partial");

    /// <summary>The <c>ambiguous</c> token.</summary>
    public static RecognitionStatus Ambiguous { get; } = new("ambiguous");

    /// <summary>The <c>unrecognized</c> token.</summary>
    public static RecognitionStatus Unrecognized { get; } = new("unrecognized");

    /// <summary>The <c>resource-limit</c> token.</summary>
    public static RecognitionStatus ResourceLimit { get; } = new("resource-limit");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "complete" or "partial" or "ambiguous" or "unrecognized" or "resource-limit";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static RecognitionStatus Parse(string value) => WireToken.Parse<RecognitionStatus>(value, nameof(RecognitionStatus));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out RecognitionStatus result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(RecognitionStatus));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(RecognitionStatus other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is RecognitionStatus other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(RecognitionStatus left, RecognitionStatus right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(RecognitionStatus left, RecognitionStatus right) => !left.Equals(right);

    string? IWireToken<RecognitionStatus>.Token => _value;
    RecognitionStatus IWireToken<RecognitionStatus>.FromToken(string value) => new(value);
}

/// <summary>How a format runs the fields it writes together.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<RenderFormatMode>))]
public readonly struct RenderFormatMode : IEquatable<RenderFormatMode>, IWireToken<RenderFormatMode>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public RenderFormatMode(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>inline</c> token.</summary>
    public static RenderFormatMode Inline { get; } = new("inline");

    /// <summary>The <c>block</c> token.</summary>
    public static RenderFormatMode Block { get; } = new("block");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "inline" or "block";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static RenderFormatMode Parse(string value) => WireToken.Parse<RenderFormatMode>(value, nameof(RenderFormatMode));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out RenderFormatMode result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(RenderFormatMode));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(RenderFormatMode other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is RenderFormatMode other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(RenderFormatMode left, RenderFormatMode right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(RenderFormatMode left, RenderFormatMode right) => !left.Equals(right);

    string? IWireToken<RenderFormatMode>.Token => _value;
    RenderFormatMode IWireToken<RenderFormatMode>.FromToken(string value) => new(value);
}

/// <summary>How far a scan got.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ScanStatus>))]
public readonly struct ScanStatus : IEquatable<ScanStatus>, IWireToken<ScanStatus>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ScanStatus(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>complete</c> token.</summary>
    public static ScanStatus Complete { get; } = new("complete");

    /// <summary>The <c>resource-limit</c> token.</summary>
    public static ScanStatus ResourceLimit { get; } = new("resource-limit");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "complete" or "resource-limit";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ScanStatus Parse(string value) => WireToken.Parse<ScanStatus>(value, nameof(ScanStatus));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ScanStatus result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ScanStatus));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ScanStatus other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ScanStatus other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ScanStatus left, ScanStatus right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ScanStatus left, ScanStatus right) => !left.Equals(right);

    string? IWireToken<ScanStatus>.Token => _value;
    ScanStatus IWireToken<ScanStatus>.FromToken(string value) => new(value);
}

/// <summary>How concepts within a category are sorted during rendering.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<SortType>))]
public readonly struct SortType : IEquatable<SortType>, IWireToken<SortType>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public SortType(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>position</c> token.</summary>
    public static SortType Position { get; } = new("position");

    /// <summary>The <c>alphabetical</c> token.</summary>
    public static SortType Alphabetical { get; } = new("alphabetical");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "position" or "alphabetical";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static SortType Parse(string value) => WireToken.Parse<SortType>(value, nameof(SortType));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out SortType result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(SortType));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(SortType other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is SortType other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(SortType left, SortType right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(SortType left, SortType right) => !left.Equals(right);

    string? IWireToken<SortType>.Token => _value;
    SortType IWireToken<SortType>.FromToken(string value) => new(value);
}

/// <summary>Why this format cannot write a fact it was given.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<UnrepresentableFactReason>))]
public readonly struct UnrepresentableFactReason : IEquatable<UnrepresentableFactReason>, IWireToken<UnrepresentableFactReason>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public UnrepresentableFactReason(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>unframable</c> token.</summary>
    public static UnrepresentableFactReason Unframable { get; } = new("unframable");

    /// <summary>The <c>reserved-literal</c> token.</summary>
    public static UnrepresentableFactReason ReservedLiteral { get; } = new("reserved-literal");

    /// <summary>The <c>ambiguous-identity</c> token.</summary>
    public static UnrepresentableFactReason AmbiguousIdentity { get; } = new("ambiguous-identity");

    /// <summary>The <c>no-field</c> token.</summary>
    public static UnrepresentableFactReason NoField { get; } = new("no-field");

    /// <summary>The <c>no-view</c> token.</summary>
    public static UnrepresentableFactReason NoView { get; } = new("no-view");

    /// <summary>The <c>value-lossy</c> token.</summary>
    public static UnrepresentableFactReason ValueLossy { get; } = new("value-lossy");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "unframable" or "reserved-literal" or "ambiguous-identity" or "no-field" or "no-view" or "value-lossy";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static UnrepresentableFactReason Parse(string value) => WireToken.Parse<UnrepresentableFactReason>(value, nameof(UnrepresentableFactReason));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out UnrepresentableFactReason result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(UnrepresentableFactReason));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(UnrepresentableFactReason other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is UnrepresentableFactReason other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(UnrepresentableFactReason left, UnrepresentableFactReason right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(UnrepresentableFactReason left, UnrepresentableFactReason right) => !left.Equals(right);

    string? IWireToken<UnrepresentableFactReason>.Token => _value;
    UnrepresentableFactReason IWireToken<UnrepresentableFactReason>.FromToken(string value) => new(value);
}

/// <summary>Why an output was refused whole, before any of its facts was written.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<UnrepresentableOutputReason>))]
public readonly struct UnrepresentableOutputReason : IEquatable<UnrepresentableOutputReason>, IWireToken<UnrepresentableOutputReason>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public UnrepresentableOutputReason(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>unresolved-context</c> token.</summary>
    public static UnrepresentableOutputReason UnresolvedContext { get; } = new("unresolved-context");

    /// <summary>The <c>ambiguous-representation</c> token.</summary>
    public static UnrepresentableOutputReason AmbiguousRepresentation { get; } = new("ambiguous-representation");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "unresolved-context" or "ambiguous-representation";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static UnrepresentableOutputReason Parse(string value) => WireToken.Parse<UnrepresentableOutputReason>(value, nameof(UnrepresentableOutputReason));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out UnrepresentableOutputReason result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(UnrepresentableOutputReason));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(UnrepresentableOutputReason other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is UnrepresentableOutputReason other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(UnrepresentableOutputReason left, UnrepresentableOutputReason right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(UnrepresentableOutputReason left, UnrepresentableOutputReason right) => !left.Equals(right);

    string? IWireToken<UnrepresentableOutputReason>.Token => _value;
    UnrepresentableOutputReason IWireToken<UnrepresentableOutputReason>.FromToken(string value) => new(value);
}

/// <summary>Non-blocking warning category: a deprecated concept, a scheme's authored <c>warn</c> rule, or a notice the engine gives about the operation itself.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<WarningKind>))]
public readonly struct WarningKind : IEquatable<WarningKind>, IWireToken<WarningKind>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public WarningKind(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>deprecation</c> token.</summary>
    public static WarningKind Deprecation { get; } = new("deprecation");

    /// <summary>The <c>rule</c> token.</summary>
    public static WarningKind Rule { get; } = new("rule");

    /// <summary>The <c>notice</c> token.</summary>
    public static WarningKind Notice { get; } = new("notice");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "deprecation" or "rule" or "notice";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static WarningKind Parse(string value) => WireToken.Parse<WarningKind>(value, nameof(WarningKind));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out WarningKind result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(WarningKind));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(WarningKind other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is WarningKind other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(WarningKind left, WarningKind right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(WarningKind left, WarningKind right) => !left.Equals(right);

    string? IWireToken<WarningKind>.Token => _value;
    WarningKind IWireToken<WarningKind>.FromToken(string value) => new(value);
}

/// <summary>Granted or denied when the rule applied, not-applicable when it did not match the marking.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<AccessRuleOutcome>))]
public readonly struct AccessRuleOutcome : IEquatable<AccessRuleOutcome>, IWireToken<AccessRuleOutcome>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public AccessRuleOutcome(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>granted</c> token.</summary>
    public static AccessRuleOutcome Granted { get; } = new("granted");

    /// <summary>The <c>not-applicable</c> token.</summary>
    public static AccessRuleOutcome NotApplicable { get; } = new("not-applicable");

    /// <summary>The <c>denied</c> token.</summary>
    public static AccessRuleOutcome Denied { get; } = new("denied");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "granted" or "not-applicable" or "denied";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static AccessRuleOutcome Parse(string value) => WireToken.Parse<AccessRuleOutcome>(value, nameof(AccessRuleOutcome));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out AccessRuleOutcome result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(AccessRuleOutcome));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(AccessRuleOutcome other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is AccessRuleOutcome other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(AccessRuleOutcome left, AccessRuleOutcome right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(AccessRuleOutcome left, AccessRuleOutcome right) => !left.Equals(right);

    string? IWireToken<AccessRuleOutcome>.Token => _value;
    AccessRuleOutcome IWireToken<AccessRuleOutcome>.FromToken(string value) => new(value);
}

/// <summary>Unsettled means that the required evidence was unavailable.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<ConditionOutcome>))]
public readonly struct ConditionOutcome : IEquatable<ConditionOutcome>, IWireToken<ConditionOutcome>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public ConditionOutcome(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>holds</c> token.</summary>
    public static ConditionOutcome Holds { get; } = new("holds");

    /// <summary>The <c>fails</c> token.</summary>
    public static ConditionOutcome Fails { get; } = new("fails");

    /// <summary>The <c>unsettled</c> token.</summary>
    public static ConditionOutcome Unsettled { get; } = new("unsettled");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "holds" or "fails" or "unsettled";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static ConditionOutcome Parse(string value) => WireToken.Parse<ConditionOutcome>(value, nameof(ConditionOutcome));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out ConditionOutcome result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(ConditionOutcome));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(ConditionOutcome other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ConditionOutcome other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(ConditionOutcome left, ConditionOutcome right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(ConditionOutcome left, ConditionOutcome right) => !left.Equals(right);

    string? IWireToken<ConditionOutcome>.Token => _value;
    ConditionOutcome IWireToken<ConditionOutcome>.FromToken(string value) => new(value);
}

/// <summary>How the concept matched the input, when reported.</summary>
[JsonConverter(typeof(WireTokenJsonConverter<SuggestionSource>))]
public readonly struct SuggestionSource : IEquatable<SuggestionSource>, IWireToken<SuggestionSource>
{
    private readonly string? _value;

    /// <summary>Preserves a wire token, including a value introduced by a newer server.</summary>
    public SuggestionSource(string value) => _value = value ?? throw new ArgumentNullException(nameof(value));

    /// <summary>The <c>parse</c> token.</summary>
    public static SuggestionSource Parsed { get; } = new("parse");

    /// <summary>The <c>alias</c> token.</summary>
    public static SuggestionSource Alias { get; } = new("alias");

    /// <summary>Whether this SDK declares the token.</summary>
    public bool IsKnown => _value is "parse" or "alias";

    /// <summary>Parses a declared token. Throws <see cref="ArgumentException"/> for an unknown token.</summary>
    public static SuggestionSource Parse(string value) => WireToken.Parse<SuggestionSource>(value, nameof(SuggestionSource));

    /// <summary>Parses a declared token and returns false for an unknown token.</summary>
    public static bool TryParse(string? value, out SuggestionSource result) => WireToken.TryParse(value, out result);

    /// <summary>The exact wire token. The default value carries no token and cannot be sent.</summary>
    public string ToWire() => WireToken.Require(_value, nameof(SuggestionSource));

    /// <summary>The wire token or an empty string for the default value.</summary>
    public override string ToString() => _value ?? string.Empty;

    /// <summary>Compares the two tokens ordinally.</summary>
    public bool Equals(SuggestionSource other) => string.Equals(_value, other._value, StringComparison.Ordinal);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is SuggestionSource other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => WireToken.Hash(_value);

    /// <summary>True for identical tokens.</summary>
    public static bool operator ==(SuggestionSource left, SuggestionSource right) => left.Equals(right);

    /// <summary>True for different tokens.</summary>
    public static bool operator !=(SuggestionSource left, SuggestionSource right) => !left.Equals(right);

    string? IWireToken<SuggestionSource>.Token => _value;
    SuggestionSource IWireToken<SuggestionSource>.FromToken(string value) => new(value);
}

/// <summary>Overall access decision with per-rule breakdown.</summary>
public sealed record AccessDecision
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="granted">True when all applicable rules granted access.</param>
    /// <param name="rules">One result per rule in the policy, in policy order.</param>
    /// <param name="warnings">Warnings from preparing and evaluating the target, including automatic changes. Present on granted and denied decisions; empty when none apply.</param>
    public AccessDecision(bool granted, IReadOnlyList<AccessRuleResult> rules, IReadOnlyList<Warning> warnings)
    {
        Granted = granted;
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        Warnings = warnings ?? throw new ArgumentNullException(nameof(warnings));
    }

    /// <summary>True when all applicable rules granted access.</summary>
    public bool Granted { get; }

    /// <summary>One result per rule in the policy, in policy order.</summary>
    public IReadOnlyList<AccessRuleResult> Rules { get; }

    /// <summary>Warnings from preparing and evaluating the target, including automatic changes. Present on granted and denied decisions; empty when none apply.</summary>
    public IReadOnlyList<Warning> Warnings { get; }
}

/// <summary>Aggregated immutable-policy requirements for a trusted target.</summary>
public sealed record AccessRequirementsDescription
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="assertions">Settled assertions in print order, each with its display text.</param>
    /// <param name="access">Access artifact whose policy was described.</param>
    /// <param name="scheme">Scheme artifact used to normalize the target.</param>
    /// <param name="appliedRules">Qualified rules activated by the trusted target.</param>
    /// <param name="rules">Per-rule immutable-policy descriptions.</param>
    /// <param name="combinedAttributesNeeded">Union of subject and environment paths needed to evaluate the target.</param>
    public AccessRequirementsDescription(IReadOnlyList<DisplayedAssertion> assertions, ArtifactReference access, ArtifactReference scheme, IReadOnlyList<RuleReference> appliedRules, IReadOnlyList<AccessRuleDescription> rules, IReadOnlyList<string> combinedAttributesNeeded)
    {
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Access = access ?? throw new ArgumentNullException(nameof(access));
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        AppliedRules = appliedRules ?? throw new ArgumentNullException(nameof(appliedRules));
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
        CombinedAttributesNeeded = combinedAttributesNeeded ?? throw new ArgumentNullException(nameof(combinedAttributesNeeded));
    }

    /// <summary>Settled assertions in print order, each with its display text.</summary>
    public IReadOnlyList<DisplayedAssertion> Assertions { get; }

    /// <summary>Access artifact whose policy was described.</summary>
    public ArtifactReference Access { get; }

    /// <summary>Scheme artifact used to normalize the target.</summary>
    public ArtifactReference Scheme { get; }

    /// <summary>Qualified rules activated by the trusted target.</summary>
    public IReadOnlyList<RuleReference> AppliedRules { get; }

    /// <summary>Per-rule immutable-policy descriptions.</summary>
    public IReadOnlyList<AccessRuleDescription> Rules { get; }

    /// <summary>Union of subject and environment paths needed to evaluate the target.</summary>
    public IReadOnlyList<string> CombinedAttributesNeeded { get; }

    /// <summary>Normalized marking when the caller supplied or derived one.</summary>
    public string? Marking { get; set; }

    /// <summary>Resolved display color of the marking, when the scheme supplies one.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>Public information about an access rule. Show the name and any explanation the policy author supplied. Use <c>attributesNeeded</c> to collect inputs for an access check.</summary>
public sealed record AccessRuleDescription
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rule">Qualified rule being described.</param>
    /// <param name="access">Access artifact that owns the rule.</param>
    /// <param name="scheme">Scheme artifact whose assertions the rule evaluates.</param>
    /// <param name="name">Human-readable rule name.</param>
    /// <param name="attributesNeeded">Subject or environment paths required to evaluate the rule.</param>
    /// <param name="dependsOn">Qualified rules this rule depends on.</param>
    /// <param name="overrides">Qualified rules this rule overrides.</param>
    public AccessRuleDescription(RuleReference rule, ArtifactReference access, ArtifactReference scheme, string name, IReadOnlyList<string> attributesNeeded, IReadOnlyList<RuleReference> dependsOn, IReadOnlyList<RuleReference> overrides)
    {
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Access = access ?? throw new ArgumentNullException(nameof(access));
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        AttributesNeeded = attributesNeeded ?? throw new ArgumentNullException(nameof(attributesNeeded));
        DependsOn = dependsOn ?? throw new ArgumentNullException(nameof(dependsOn));
        Overrides = overrides ?? throw new ArgumentNullException(nameof(overrides));
    }

    /// <summary>Qualified rule being described.</summary>
    public RuleReference Rule { get; }

    /// <summary>Access artifact that owns the rule.</summary>
    public ArtifactReference Access { get; }

    /// <summary>Scheme artifact whose assertions the rule evaluates.</summary>
    public ArtifactReference Scheme { get; }

    /// <summary>Human-readable rule name.</summary>
    public string Name { get; }

    /// <summary>Subject or environment paths required to evaluate the rule.</summary>
    public IReadOnlyList<string> AttributesNeeded { get; }

    /// <summary>Qualified rules this rule depends on.</summary>
    public IReadOnlyList<RuleReference> DependsOn { get; }

    /// <summary>Qualified rules this rule overrides.</summary>
    public IReadOnlyList<RuleReference> Overrides { get; }

    /// <summary>Public explanation supplied by the policy author.</summary>
    public string? Description { get; set; }
}

/// <summary>What a single qualified access rule decided about the marking.</summary>
public sealed record AccessRuleResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="outcome">Granted or denied when the rule applied, not-applicable when it did not match the marking.</param>
    /// <param name="rule">Qualified rule identity and semantic digest.</param>
    /// <param name="name">Name to show in a decision explanation.</param>
    public AccessRuleResult(AccessRuleOutcome outcome, RuleReference rule, string name)
    {
        Outcome = outcome;
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>Granted or denied when the rule applied, not-applicable when it did not match the marking.</summary>
    public AccessRuleOutcome Outcome { get; }

    /// <summary>Qualified rule identity and semantic digest.</summary>
    public RuleReference Rule { get; }

    /// <summary>Name to show in a decision explanation.</summary>
    public string Name { get; }

    /// <summary>Why the rule reached its decision. Required for a denial.</summary>
    public string? Reason { get; set; }

    /// <summary>Deprecated-to-current concept substitutions that processing applied to the data before this rule was evaluated.</summary>
    public IReadOnlyList<ConceptModernization>? ModernizedFrom { get; set; }
}

/// <summary>Response body for GET /v1/ctx/{ctxId}/{version?}/access/rules: every rule in the context's access policy, with the policy's own marking.</summary>
public sealed record AccessRules
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rules">Descriptions for every rule in the access policy, in declared order.</param>
    public AccessRules(IReadOnlyList<AccessRuleDescription> rules)
    {
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }

    /// <summary>Descriptions for every rule in the access policy, in declared order.</summary>
    public IReadOnlyList<AccessRuleDescription> Rules { get; }

    /// <summary>The access policy document's own overall marking, exactly as its <c>access.marking</c> writes it. Display only: never interpreted. Omitted when the document declares none.</summary>
    public string? Marking { get; set; }
}

/// <summary>Why the combined marking holds what it does in one category.</summary>
public sealed record AggregateExplanation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="categoryId">Category the explanation concerns.</param>
    /// <param name="reason">Why these markings produced this outcome.</param>
    public AggregateExplanation(string categoryId, string reason)
    {
        CategoryId = categoryId ?? throw new ArgumentNullException(nameof(categoryId));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>Category the explanation concerns.</summary>
    public string CategoryId { get; }

    /// <summary>Why these markings produced this outcome.</summary>
    public string Reason { get; }

    /// <summary>Concept ids in the final result for <c>categoryId</c>, when applicable.</summary>
    public IReadOnlyList<string>? Concepts { get; set; }

    /// <summary>Ids of concepts some part holds that a rollup step left out of the result: in a category the step decided, in a <c>list</c> that went with the concept heading it, or in any category when the step removes the concept. Also the members a group consumes, which stay in <c>assertions</c> and are not written. <c>reason</c> names the same concepts in words. Absent when nothing was left out.</summary>
    public IReadOnlyList<string>? LeftOut { get; set; }
}

/// <summary>The combined whole produced by rolling up several markings. The engine applies changes during the rollup and reports the verdict on that whole. Every shared field has the meaning in <c>ValidateResult</c>.</summary>
public sealed record AggregateResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="assertions">The assertions of the combined marking, listed in print order as a validate result's are: the order the rendered marking places each concept; a concept the rendering leaves out appears where it would print.</param>
    /// <param name="rendered">The combined marking, written in the output format. When <c>valid</c> is false it shows only what could be combined, and is not a marking to use. The <c>refused</c> mark is on <c>assertions</c>. This text cannot carry it.</param>
    /// <param name="valid">True when the combined marking stands once settled, as <c>ValidateResult.valid</c> defines it.</param>
    /// <param name="errors">The constraints the combined marking violates.</param>
    /// <param name="warnings">Advisory signals about the combined marking.</param>
    /// <param name="appliedFixes">The changes the rollup made to reach the combined marking.</param>
    /// <param name="notices">The notices the scheme attaches to the concepts in <c>assertions</c>, collected the same way the notices operation collects them. Always present, empty when the aggregate carries none, so a consumer can read the field without checking that it exists.</param>
    public AggregateResult(IReadOnlyList<Assertion> assertions, string rendered, bool valid, IReadOnlyList<ValidationError> errors, IReadOnlyList<Warning> warnings, IReadOnlyList<Change> appliedFixes, IReadOnlyList<Notice> notices)
    {
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Valid = valid;
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
        Warnings = warnings ?? throw new ArgumentNullException(nameof(warnings));
        AppliedFixes = appliedFixes ?? throw new ArgumentNullException(nameof(appliedFixes));
        Notices = notices ?? throw new ArgumentNullException(nameof(notices));
    }

    /// <summary>The assertions of the combined marking, listed in print order as a validate result's are: the order the rendered marking places each concept; a concept the rendering leaves out appears where it would print.</summary>
    public IReadOnlyList<Assertion> Assertions { get; }

    /// <summary>The combined marking, written in the output format. When <c>valid</c> is false it shows only what could be combined, and is not a marking to use. The <c>refused</c> mark is on <c>assertions</c>. This text cannot carry it.</summary>
    public string Rendered { get; }

    /// <summary>True when the combined marking stands once settled, as <c>ValidateResult.valid</c> defines it.</summary>
    public bool Valid { get; }

    /// <summary>The constraints the combined marking violates.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Advisory signals about the combined marking.</summary>
    public IReadOnlyList<Warning> Warnings { get; }

    /// <summary>The changes the rollup made to reach the combined marking.</summary>
    public IReadOnlyList<Change> AppliedFixes { get; }

    /// <summary>The notices the scheme attaches to the concepts in <c>assertions</c>, collected the same way the notices operation collects them. Always present, empty when the aggregate carries none, so a consumer can read the field without checking that it exists.</summary>
    public IReadOnlyList<Notice> Notices { get; }

    /// <summary>Explanations of the combined marking by category.</summary>
    public IReadOnlyList<AggregateExplanation>? Explanations { get; set; }

    /// <summary>Portable scheme-derived display color for the final post-rollup marking. Embedding hosts may override this presentation default.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>Identifies an immutable artifact participating in a composed operation.</summary>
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

/// <summary>A concept asserted in a category during processing, with how it was produced and where it came from.</summary>
public sealed record Assertion
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="categoryId">The id of the category the concept is asserted in.</param>
    /// <param name="conceptId">The id of the concept.</param>
    /// <param name="confidence">How the assertion was produced: <c>certain</c> when read or handed in as stated, <c>inferred</c> when an inference rule added it, or <c>repaired</c> when the engine added or rewrote it while repairing the marking.</param>
    /// <param name="source">Where this assertion came from. An open string: the engine labels the facts it adds, and a caller or a host may label the facts it hands in however it likes.</param>
    public Assertion(string categoryId, string conceptId, AssertionConfidence confidence, string source)
    {
        CategoryId = categoryId ?? throw new ArgumentNullException(nameof(categoryId));
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
        Confidence = confidence;
        Source = source ?? throw new ArgumentNullException(nameof(source));
    }

    /// <summary>The id of the category the concept is asserted in.</summary>
    public string CategoryId { get; }

    /// <summary>The id of the concept.</summary>
    public string ConceptId { get; }

    /// <summary>How the assertion was produced: <c>certain</c> when read or handed in as stated, <c>inferred</c> when an inference rule added it, or <c>repaired</c> when the engine added or rewrote it while repairing the marking.</summary>
    public AssertionConfidence Confidence { get; }

    /// <summary>Where this assertion came from. An open string: the engine labels the facts it adds, and a caller or a host may label the facts it hands in however it likes.</summary>
    public string Source { get; }

    /// <summary>The authored rule that produced this assertion, when one did.</summary>
    public string? SourceRule { get; set; }

    /// <summary>Engine cause of a derived fact when no authored rule produced it. Examples include <c>tier-child-requires-parent</c> and <c>header-of-stated-member</c>. The set is open. An assertion cannot have both <c>sourceCode</c> and <c>sourceRule</c>.</summary>
    public string? SourceCode { get; set; }

    /// <summary>The value of a concept that takes one (<c>text_input</c>).</summary>
    public string? Value { get; set; }

    /// <summary>The deprecated concept this assertion was modernized from.</summary>
    public string? ReplacedConceptId { get; set; }

    /// <summary>True when this fact comes from a marking that was refused: one that was not valid or was not read completely. Every fact of such a result has it, and no fact of a marking that stands does.</summary>
    public bool? Refused { get; set; }
}

/// <summary>Compact reference to an assertion without engine-production metadata.</summary>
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

/// <summary>Explains why an assessment dimension or conclusion is constrained.</summary>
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

/// <summary>A value that is a calendar date: a real year, month and day.</summary>
public sealed record CalendarDateValueEncoding : ValueEncoding
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="type">A calendar date: a real year, month and day. Never a timestamp.</param>
    /// <param name="canonical">The spelling the value is stored in.</param>
    /// <param name="accepts">Spellings accepted on input.</param>
    public CalendarDateValueEncoding(string type, string canonical, IReadOnlyList<CalendarDateSpelling> accepts)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        Canonical = canonical ?? throw new ArgumentNullException(nameof(canonical));
        Accepts = accepts ?? throw new ArgumentNullException(nameof(accepts));
    }

    /// <summary>A calendar date: a real year, month and day. Never a timestamp.</summary>
    public string Type { get; }

    /// <summary>The spelling the value is stored in.</summary>
    public string Canonical { get; }

    /// <summary>Spellings accepted on input.</summary>
    public IReadOnlyList<CalendarDateSpelling> Accepts { get; }

    /// <summary>Per-view output spelling; views not named here use <c>canonical</c>.</summary>
    public IReadOnlyDictionary<string, CalendarDateSpelling>? Views { get; set; }
}

/// <summary>Resolved view of a scheme category, suitable for display and selection UIs.</summary>
public sealed record CategoryView
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Unique category identifier.</param>
    /// <param name="label">Resolved human-readable label (always a plain string).</param>
    /// <param name="required">True when an unconditional marking requirement names this category in <c>all_of</c>. Membership in <c>any_of</c> alone does not require it.</param>
    public CategoryView(string id, string label, bool required)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Required = required;
    }

    /// <summary>Unique category identifier.</summary>
    public string Id { get; }

    /// <summary>Resolved human-readable label (always a plain string).</summary>
    public string Label { get; }

    /// <summary>True when an unconditional marking requirement names this category in <c>all_of</c>. Membership in <c>any_of</c> alone does not require it.</summary>
    public bool Required { get; }

    /// <summary>Whether only one concept can be selected in this category.</summary>
    public bool? Single { get; set; }

    /// <summary>Sort keys for this category, in priority order.</summary>
    public IReadOnlyList<SortType>? Sort { get; set; }

    /// <summary>Concept positions used only by this category's position sort.</summary>
    public IReadOnlyDictionary<string, double>? PositionOverrides { get; set; }

    /// <summary>Scope IDs this category is visible in.</summary>
    public IReadOnlyList<string>? Scopes { get; set; }

    /// <summary>Declared rendering position (lower = earlier). Not resolved from array order.</summary>
    public double? Position { get; set; }

    /// <summary>When true, the category grades its concepts by severity <c>rank</c>, and a coverage comparison counts a whole-marking concept here as covering a part's concept of equal or lower rank. It does not change rendering.</summary>
    public bool? HierarchyRoot { get; set; }

    /// <summary>Concept ID to assert automatically when no selection exists in this category. With <c>single: true</c>, this provides a default level. Present only when the scheme's <c>default_concept</c> for the category always applies. A default that depends on a condition is applied by the engine and not described here.</summary>
    public string? DefaultConcept { get; set; }
}

/// <summary>A change the engine actually made while processing. Lives in <c>appliedFixes</c>; a declined addition is not a change.</summary>
public sealed record Change
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">Cause of the change. <c>rule</c> identifies an authored rule. Other causes include <c>deprecation</c>, <c>recognition-role</c>, <c>recognition-case</c>, <c>recognition-alias</c>, <c>recognition-order</c> and <c>recognition-separator</c>. Display <c>message</c> for an unfamiliar kind.</param>
    /// <param name="action">'add' (only <c>adds</c> set), 'remove' (only <c>removes</c> set), 'replace' (both), 'reorder' (neither: the input parsed via a tolerant rule; the canonical form is in the result's <c>rendered</c>).</param>
    /// <param name="message">What the change did, in words.</param>
    public Change(string kind, ChangeAction action, string message)
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        Action = action;
        Message = message ?? throw new ArgumentNullException(nameof(message));
    }

    /// <summary>Cause of the change. <c>rule</c> identifies an authored rule. Other causes include <c>deprecation</c>, <c>recognition-role</c>, <c>recognition-case</c>, <c>recognition-alias</c>, <c>recognition-order</c> and <c>recognition-separator</c>. Display <c>message</c> for an unfamiliar kind.</summary>
    public string Kind { get; }

    /// <summary>'add' (only <c>adds</c> set), 'remove' (only <c>removes</c> set), 'replace' (both), 'reorder' (neither: the input parsed via a tolerant rule; the canonical form is in the result's <c>rendered</c>).</summary>
    public ChangeAction Action { get; }

    /// <summary>What the change did, in words.</summary>
    public string Message { get; }

    /// <summary>The authored rule id. Present exactly when <c>kind</c> is <c>rule</c>.</summary>
    public string? RuleId { get; set; }

    /// <summary>Concepts the change added. Set for <c>add</c> and <c>replace</c>.</summary>
    public IReadOnlyList<AssertionReference>? Adds { get; set; }

    /// <summary>Concepts the change removed. Set for <c>remove</c> and <c>replace</c>.</summary>
    public IReadOnlyList<AssertionReference>? Removes { get; set; }

    /// <summary>Concepts that prompted this change, independent of category and value.</summary>
    public IReadOnlyList<string>? TriggerConceptIds { get; set; }
}

/// <summary>Result of a coverage check. The engine is given a list of part markings and a single whole marking, aggregates the parts in the scheme's format, then compares the whole with the parts category by category.</summary>
public sealed record CheckCoverageResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="covered">Whether the whole covers the parts. True when <c>missing</c> and <c>excess</c> are both empty and no rollup was refused. False otherwise; <c>missing</c>, <c>excess</c> and <c>refusals</c> together say why.</param>
    /// <param name="missing">Concepts the parts need that the whole does not carry, judged per category as described on this type. In a <c>pipeline</c> category whose findings are not narrowed, this can include a value the pipeline itself adds when it rolls the whole up with the parts. Empty when the whole lacks nothing. They are marked <c>refused</c> when the marking the parts come to does not stand.</param>
    /// <param name="missingLabels">Display labels for the concepts in <c>missing</c>, for showing to a person. A label appears once even when several concepts display the same way, so the list can be shorter than <c>missing</c> and is not aligned with it by position. Where the operation takes an output format, labels are spelled in it. Empty when <c>missing</c> is empty.</param>
    /// <param name="excess">Concepts the whole carries that the parts do not account for, judged per category as described on this type. In a <c>pipeline</c> category whose findings are not narrowed it means every whole value the rollup of whole and parts drops, which can include values the parts carry. Everywhere else it means values the parts do not allow.</param>
    /// <param name="excessLabels">Display labels for the concepts in <c>excess</c>, for showing to a person. A label appears once even when several concepts display the same way, so the list can be shorter than <c>excess</c> and is not aligned with it by position. Where the operation takes an output format, labels are spelled in it. Empty when <c>excess</c> is empty.</param>
    /// <param name="rendered">The parts' aggregate, written in the requested format, so a UI can show the computed rollup without a separate aggregate call. Empty when there are no part markings.</param>
    public CheckCoverageResult(bool covered, IReadOnlyList<Assertion> missing, IReadOnlyList<string> missingLabels, IReadOnlyList<Assertion> excess, IReadOnlyList<string> excessLabels, string rendered)
    {
        Covered = covered;
        Missing = missing ?? throw new ArgumentNullException(nameof(missing));
        MissingLabels = missingLabels ?? throw new ArgumentNullException(nameof(missingLabels));
        Excess = excess ?? throw new ArgumentNullException(nameof(excess));
        ExcessLabels = excessLabels ?? throw new ArgumentNullException(nameof(excessLabels));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
    }

    /// <summary>Whether the whole covers the parts. True when <c>missing</c> and <c>excess</c> are both empty and no rollup was refused. False otherwise; <c>missing</c>, <c>excess</c> and <c>refusals</c> together say why.</summary>
    public bool Covered { get; }

    /// <summary>Concepts the parts need that the whole does not carry, judged per category as described on this type. In a <c>pipeline</c> category whose findings are not narrowed, this can include a value the pipeline itself adds when it rolls the whole up with the parts. Empty when the whole lacks nothing. They are marked <c>refused</c> when the marking the parts come to does not stand.</summary>
    public IReadOnlyList<Assertion> Missing { get; }

    /// <summary>Display labels for the concepts in <c>missing</c>, for showing to a person. A label appears once even when several concepts display the same way, so the list can be shorter than <c>missing</c> and is not aligned with it by position. Where the operation takes an output format, labels are spelled in it. Empty when <c>missing</c> is empty.</summary>
    public IReadOnlyList<string> MissingLabels { get; }

    /// <summary>Concepts the whole carries that the parts do not account for, judged per category as described on this type. In a <c>pipeline</c> category whose findings are not narrowed it means every whole value the rollup of whole and parts drops, which can include values the parts carry. Everywhere else it means values the parts do not allow.</summary>
    public IReadOnlyList<Assertion> Excess { get; }

    /// <summary>Display labels for the concepts in <c>excess</c>, for showing to a person. A label appears once even when several concepts display the same way, so the list can be shorter than <c>excess</c> and is not aligned with it by position. Where the operation takes an output format, labels are spelled in it. Empty when <c>excess</c> is empty.</summary>
    public IReadOnlyList<string> ExcessLabels { get; }

    /// <summary>The parts' aggregate, written in the requested format, so a UI can show the computed rollup without a separate aggregate call. Empty when there are no part markings.</summary>
    public string Rendered { get; }

    /// <summary>Explanations of the rollup in <c>rendered</c> by category.</summary>
    public IReadOnlyList<AggregateExplanation>? Explanations { get; set; }

    /// <summary>Resolved color of the computed rollup, when available.</summary>
    public ConceptColor? DisplayColor { get; set; }

    /// <summary>What the scheme said when it refused a rollup this check computed, in the scheme's own words: the parts rolled up together, or the whole rolled up with them.</summary>
    public IReadOnlyList<ValidationError>? Refusals { get; set; }
}

/// <summary>One component of a resolved <c>composite</c> encoding.</summary>
public sealed record CompositeEncodingField
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="name">Component name, used in diagnostics.</param>
    /// <param name="type">Whether the component is free text or a reference to known concepts.</param>
    public CompositeEncodingField(string name, CompositeEncodingFieldType type)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Type = type;
    }

    /// <summary>Component name, used in diagnostics.</summary>
    public string Name { get; }

    /// <summary>Whether the component is free text or a reference to known concepts.</summary>
    public CompositeEncodingFieldType Type { get; }

    /// <summary>Whether the component must be present. Default true.</summary>
    public bool? Required { get; set; }

    /// <summary>Written once before the component.</summary>
    public string? Prefix { get; set; }

    /// <summary>Written once after the component.</summary>
    public string? Suffix { get; set; }

    /// <summary><c>type: concept</c>: the concept ids this component may name.</summary>
    public IReadOnlyList<string>? Concepts { get; set; }

    /// <summary><c>type: concept</c>: the view the component is written in.</summary>
    public string? View { get; set; }
}

/// <summary>An ordered set of components stored as one normalized string.</summary>
public sealed record CompositeValueEncoding : ValueEncoding
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="type">An ordered set of components stored as one normalized string.</param>
    /// <param name="fields">The components, in the order they are written.</param>
    public CompositeValueEncoding(string type, IReadOnlyList<CompositeEncodingField> fields)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
        Fields = fields ?? throw new ArgumentNullException(nameof(fields));
    }

    /// <summary>An ordered set of components stored as one normalized string.</summary>
    public string Type { get; }

    /// <summary>The components, in the order they are written.</summary>
    public IReadOnlyList<CompositeEncodingField> Fields { get; }

    /// <summary>Joins the components.</summary>
    public string? Separator { get; set; }
}

/// <summary>Portable scheme-default display colors, carried as a text/background pair so contrast is authored together. In category mode they are declared only on concepts in the category named by <c>render.color_from</c>; consuming hosts may override them.</summary>
public sealed record ConceptColor
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="background">Background color as a CSS hex string.</param>
    /// <param name="text">Text/foreground color as a CSS hex string.</param>
    public ConceptColor(string background, string text)
    {
        Background = background ?? throw new ArgumentNullException(nameof(background));
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>Background color as a CSS hex string.</summary>
    public string Background { get; }

    /// <summary>Text/foreground color as a CSS hex string.</summary>
    public string Text { get; }
}

/// <summary>Pre-formatted tooltip content for a concept: name, definition, guidance, and applicable rules.</summary>
public sealed record ConceptDescription
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="conceptId">The id of the concept described.</param>
    /// <param name="categoryId">The category the concept belongs to.</param>
    /// <param name="name">The concept's display name.</param>
    /// <param name="lines">Pre-formatted lines for tooltip display (header, description, guidance, rules).</param>
    public ConceptDescription(string conceptId, string categoryId, string name, IReadOnlyList<string> lines)
    {
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
        CategoryId = categoryId ?? throw new ArgumentNullException(nameof(categoryId));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Lines = lines ?? throw new ArgumentNullException(nameof(lines));
    }

    /// <summary>The id of the concept described.</summary>
    public string ConceptId { get; }

    /// <summary>The category the concept belongs to.</summary>
    public string CategoryId { get; }

    /// <summary>The concept's display name.</summary>
    public string Name { get; }

    /// <summary>Pre-formatted lines for tooltip display (header, description, guidance, rules).</summary>
    public IReadOnlyList<string> Lines { get; }

    /// <summary>Authored part marking for the concept entry, for reference display.</summary>
    public string? Marking { get; set; }

    /// <summary>Part marking for view values. When absent, display the concept marking.</summary>
    public string? ViewsMarking { get; set; }

    /// <summary>Part marking for membership. When absent, display the concept marking.</summary>
    public string? MembersMarking { get; set; }

    /// <summary>What the concept means, as the scheme defines it.</summary>
    public string? Definition { get; set; }

    /// <summary>How to apply the concept, as the scheme advises.</summary>
    public string? Guidance { get; set; }

    /// <summary>The scheme's rules that involve the concept, each as a sentence.</summary>
    public IReadOnlyList<string>? Rules { get; set; }
}

/// <summary>One deprecated-to-current concept substitution that processing applied before an access rule was evaluated.</summary>
public sealed record ConceptModernization
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="conceptId">Current concept the access rule was evaluated against.</param>
    /// <param name="replacedConceptId">Deprecated concept the data was actually marked with.</param>
    /// <param name="conceptDisplay">Resolved operational display for <c>conceptId</c>.</param>
    /// <param name="replacedConceptDisplay">Resolved operational display for <c>replacedConceptId</c>.</param>
    public ConceptModernization(string conceptId, string replacedConceptId, string conceptDisplay, string replacedConceptDisplay)
    {
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
        ReplacedConceptId = replacedConceptId ?? throw new ArgumentNullException(nameof(replacedConceptId));
        ConceptDisplay = conceptDisplay ?? throw new ArgumentNullException(nameof(conceptDisplay));
        ReplacedConceptDisplay = replacedConceptDisplay ?? throw new ArgumentNullException(nameof(replacedConceptDisplay));
    }

    /// <summary>Current concept the access rule was evaluated against.</summary>
    public string ConceptId { get; }

    /// <summary>Deprecated concept the data was actually marked with.</summary>
    public string ReplacedConceptId { get; }

    /// <summary>Resolved operational display for <c>conceptId</c>.</summary>
    public string ConceptDisplay { get; }

    /// <summary>Resolved operational display for <c>replacedConceptId</c>.</summary>
    public string ReplacedConceptDisplay { get; }
}

/// <summary>Regulatory or handling notice attached to a concept: the text the marking requires, what kind of notice it is, and whether showing it is mandatory. Whether a notice applies to a marking is the engine's to decide; a result carries the notices that apply as <c>Notice</c> entries.</summary>
public sealed record ConceptNotice
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="type">What kind of notice this is.</param>
    /// <param name="required">Whether this notice MUST be displayed (regulatory requirement)</param>
    /// <param name="text">The notice text the marking requires.</param>
    public ConceptNotice(ConceptNoticeType type, bool required, string text)
    {
        Type = type;
        Required = required;
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>What kind of notice this is.</summary>
    public ConceptNoticeType Type { get; }

    /// <summary>Whether this notice MUST be displayed (regulatory requirement)</summary>
    public bool Required { get; }

    /// <summary>The notice text the marking requires.</summary>
    public string Text { get; }

    /// <summary>The value this notice is registered under, keyed by view.</summary>
    public IReadOnlyDictionary<string, string>? Views { get; set; }
}

/// <summary>A concept a picker may offer, with its selection state and display views.</summary>
public sealed record ConceptSuggestion : Suggestion
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">A concept in one category.</param>
    /// <param name="conceptId">The id of the suggested concept.</param>
    /// <param name="categoryId">The category the concept belongs to.</param>
    /// <param name="label">Primary display label in the current render format.</param>
    /// <param name="description">Secondary label (longer name or alternate view).</param>
    /// <param name="name">Human-readable concept name.</param>
    /// <param name="views">All views for this concept.</param>
    /// <param name="group">Category label for UI grouping.</param>
    /// <param name="selected">True if this concept is already in the current marking.</param>
    /// <param name="order">Zero-based dense ordinal of the concept's resolved position. Concepts at the same authored position share an ordinal. Authored positions may be fractional. This value is always a whole number.</param>
    public ConceptSuggestion(string kind, string conceptId, string categoryId, string label, string description, string name, IReadOnlyDictionary<string, string> views, string group, bool selected, int order)
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
        CategoryId = categoryId ?? throw new ArgumentNullException(nameof(categoryId));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Views = views ?? throw new ArgumentNullException(nameof(views));
        Group = group ?? throw new ArgumentNullException(nameof(group));
        Selected = selected;
        Order = order;
    }

    /// <summary>A concept in one category.</summary>
    public string Kind { get; }

    /// <summary>The id of the suggested concept.</summary>
    public string ConceptId { get; }

    /// <summary>The category the concept belongs to.</summary>
    public string CategoryId { get; }

    /// <summary>Primary display label in the current render format.</summary>
    public string Label { get; }

    /// <summary>Secondary label (longer name or alternate view).</summary>
    public string Description { get; }

    /// <summary>Human-readable concept name.</summary>
    public string Name { get; }

    /// <summary>All views for this concept.</summary>
    public IReadOnlyDictionary<string, string> Views { get; }

    /// <summary>Category label for UI grouping.</summary>
    public string Group { get; }

    /// <summary>True if this concept is already in the current marking.</summary>
    public bool Selected { get; }

    /// <summary>Zero-based dense ordinal of the concept's resolved position. Concepts at the same authored position share an ordinal. Authored positions may be fractional. This value is always a whole number.</summary>
    public int Order { get; }

    /// <summary>Zero-based indentation level in the returned browse order. Omitted when the result supplies no hierarchy for the suggestion.</summary>
    public int? Depth { get; set; }

    /// <summary>How the concept matched the input, when reported.</summary>
    public SuggestionSource? Source { get; set; }

    /// <summary>True when this concept matches the active filter but cannot sit with what the marking holds: a forbidden combination or an exclusive choice. Gated suggestions are surfaced as non-selectable, explanatory rows so the user can see why the concept is unavailable. Only populated when the caller passes <c>includeGated: true</c> and a filter is active. An ordinary requirement gives a hint in <c>requires</c>. Choices withheld until the marking is established are absent.</summary>
    public bool? Gated { get; set; }

    /// <summary>Concepts this choice would newly require. The option stays selectable. Once chosen, each unmet requirement is an ordinary validation error. Omitted when the choice creates no new requirements.</summary>
    public IReadOnlyList<SuggestionRequirement>? Requires { get; set; }
}

/// <summary>Resolved view of a concept, suitable for display and adapter consumers.</summary>
public sealed record ConceptView
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Unique concept identifier.</param>
    /// <param name="name">Human-readable display name.</param>
    /// <param name="views">Display representations keyed by view name; includes at least <c>'default'</c>.</param>
    /// <param name="aliases">Alternative strings that parse to this concept.</param>
    /// <param name="categories">Category IDs this concept belongs to.</param>
    /// <param name="parents">Broader concept IDs forming the hierarchy chain.</param>
    /// <param name="position">Resolved rendering position within a category (lower = earlier).</param>
    public ConceptView(string id, string name, IReadOnlyDictionary<string, string> views, IReadOnlyList<string> aliases, IReadOnlyList<string> categories, IReadOnlyList<string> parents, double position)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Views = views ?? throw new ArgumentNullException(nameof(views));
        Aliases = aliases ?? throw new ArgumentNullException(nameof(aliases));
        Categories = categories ?? throw new ArgumentNullException(nameof(categories));
        Parents = parents ?? throw new ArgumentNullException(nameof(parents));
        Position = position;
    }

    /// <summary>Unique concept identifier.</summary>
    public string Id { get; }

    /// <summary>Human-readable display name.</summary>
    public string Name { get; }

    /// <summary>Display representations keyed by view name; includes at least <c>'default'</c>.</summary>
    public IReadOnlyDictionary<string, string> Views { get; }

    /// <summary>Alternative strings that parse to this concept.</summary>
    public IReadOnlyList<string> Aliases { get; }

    /// <summary>Category IDs this concept belongs to.</summary>
    public IReadOnlyList<string> Categories { get; }

    /// <summary>Broader concept IDs forming the hierarchy chain.</summary>
    public IReadOnlyList<string> Parents { get; }

    /// <summary>Resolved rendering position within a category (lower = earlier).</summary>
    public double Position { get; }

    /// <summary>Authored part marking for the concept entry, for reference display.</summary>
    public string? Marking { get; set; }

    /// <summary>Part marking for view values. When absent, display the concept marking.</summary>
    public string? ViewsMarking { get; set; }

    /// <summary>Part marking for membership. When absent, display the concept marking.</summary>
    public string? MembersMarking { get; set; }

    /// <summary>Portable scheme-default display color pair, present only on concepts in the scheme's category-based <c>color_from</c> mode. Absent otherwise.</summary>
    public ConceptColor? Color { get; set; }

    /// <summary>Resolved severity rank for max/min rollup aggregation (higher = more severe).</summary>
    public double? Rank { get; set; }

    /// <summary>Tier label: marks this concept as a partial marking.</summary>
    public string? Tier { get; set; }

    /// <summary>For group concepts: the member concept IDs. A group is expanded to its members only to compare it. A marking is written with the codes its author wrote, so a member stated beside its group is written too. A group may consume its members in a rollup, which then writes only the group.</summary>
    public IReadOnlyList<string>? Members { get; set; }

    /// <summary>Scope IDs this concept is visible in.</summary>
    public IReadOnlyList<string>? Scopes { get; set; }

    /// <summary>Whether this concept is deprecated.</summary>
    public bool? Deprecated { get; set; }

    /// <summary>Human-readable deprecation message.</summary>
    public string? DeprecatedMessage { get; set; }

    /// <summary>Concept ID that should be used instead of this deprecated concept.</summary>
    public string? DeprecatedReplacement { get; set; }

    /// <summary>Definition text from the concept's documentation block.</summary>
    public string? Definition { get; set; }

    /// <summary>Where this concept came from: the provenance text the scheme records against it.</summary>
    public string? Citation { get; set; }

    /// <summary>Usage guidance from the concept's documentation block.</summary>
    public string? Guidance { get; set; }

    /// <summary>Regulatory or policy notices shown with this concept.</summary>
    public IReadOnlyList<ConceptNotice>? Notices { get; set; }

    /// <summary>Human-readable summary of rules that reference this concept. Set by <c>buildSchemeView</c>; absent from <c>getConceptsInCategory</c>.</summary>
    public IReadOnlyList<string>? RulesReferencing { get; set; }

    /// <summary>Text-input configuration for free-text concepts.</summary>
    public ConceptTextInput? TextInput { get; set; }
}

/// <summary>One named condition evaluated against the settled marking.</summary>
public sealed record ConditionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="name">Condition name supplied in <c>evaluateConditions</c>.</param>
    /// <param name="outcome">Unsettled means that the required evidence was unavailable.</param>
    public ConditionResult(string name, ConditionOutcome outcome)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Outcome = outcome;
    }

    /// <summary>Condition name supplied in <c>evaluateConditions</c>.</summary>
    public string Name { get; }

    /// <summary>Unsettled means that the required evidence was unavailable.</summary>
    public ConditionOutcome Outcome { get; }
}

/// <summary>Evidence in the submitted document. Encoding participates in its identity.</summary>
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

/// <summary>Context envelope returned by trusted-target access checks.</summary>
public sealed record ContextAccessDecisionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextAccessDecisionResult(ContextResolution resolution, AccessDecision result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public AccessDecision Result { get; }
}

/// <summary>Context envelope returned by immutable-policy requirement description.</summary>
public sealed record ContextAccessRequirementsResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextAccessRequirementsResult(ContextResolution resolution, AccessRequirementsDescription result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public AccessRequirementsDescription Result { get; }
}

/// <summary>Component reference echoed in a <c>ContextDescription</c>.</summary>
public sealed record ContextComponentDescriptor
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Component id from the context declaration.</param>
    /// <param name="version">Requested version literal (concrete semver or 'latest').</param>
    /// <param name="resolvedVersion">Concrete version after <c>latest</c> resolution.</param>
    public ContextComponentDescriptor(string id, string version, string resolvedVersion)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Version = version ?? throw new ArgumentNullException(nameof(version));
        ResolvedVersion = resolvedVersion ?? throw new ArgumentNullException(nameof(resolvedVersion));
    }

    /// <summary>Component id from the context declaration.</summary>
    public string Id { get; }

    /// <summary>Requested version literal (concrete semver or 'latest').</summary>
    public string Version { get; }

    /// <summary>Concrete version after <c>latest</c> resolution.</summary>
    public string ResolvedVersion { get; }

    /// <summary>Layers nested beneath this component, in composition order.</summary>
    public IReadOnlyList<ContextComponentDescriptor>? Layers { get; set; }
}

/// <summary>One candidate of a cross-field decision a Context's crosswalk applies, as its handbook prints it. What picks the candidate is one sentence the engine writes, and every fact is written as <c>CrosswalkMapping</c> writes it. A selection reads:</summary>
public sealed record ContextCrosswalkCandidate
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Stable candidate identifier within its selection.</param>
    /// <param name="disposition">Treatment applied when this candidate is selected.</param>
    /// <param name="trigger">When this candidate is chosen, in one sentence: for <c>first-match</c>, the facts that pick it; for <c>most-matches</c>, the facts it counts; for the fallback, that it applies when no other candidate does.</param>
    /// <param name="reason">Why this candidate is chosen and applied as it is.</param>
    public ContextCrosswalkCandidate(string id, CrosswalkDisposition disposition, string trigger, string reason)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Disposition = disposition;
        Trigger = trigger ?? throw new ArgumentNullException(nameof(trigger));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>Stable candidate identifier within its selection.</summary>
    public string Id { get; }

    /// <summary>Treatment applied when this candidate is selected.</summary>
    public CrosswalkDisposition Disposition { get; }

    /// <summary>When this candidate is chosen, in one sentence: for <c>first-match</c>, the facts that pick it; for <c>most-matches</c>, the facts it counts; for the fallback, that it applies when no other candidate does.</summary>
    public string Trigger { get; }

    /// <summary>Why this candidate is chosen and applied as it is.</summary>
    public string Reason { get; }

    /// <summary>Per-fact mappings that apply when this candidate is selected.</summary>
    public IReadOnlyList<CrosswalkMapping>? Mappings { get; set; }

    /// <summary>Facts emitted once when this candidate is selected, written as <c>CrosswalkMapping.targets</c> are.</summary>
    public IReadOnlyList<string>? Targets { get; set; }

    /// <summary>Authority behind the candidate decision, when one exists.</summary>
    public string? Authority { get; set; }

    /// <summary>Operator guidance for the candidate decision.</summary>
    public string? Guidance { get; set; }

    /// <summary>Citation supporting the candidate decision.</summary>
    public string? Citation { get; set; }
}

/// <summary>One crosswalk a Context holds, with the reviewed decisions it applies.</summary>
public sealed record ContextCrosswalkDescriptor
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Crosswalk id, from the crosswalk document; what <c>translate</c> takes.</param>
    /// <param name="version">Concrete crosswalk version that answers in this Context.</param>
    /// <param name="name">Human-readable crosswalk name.</param>
    /// <param name="source">Selector of the scheme this crosswalk translates from.</param>
    /// <param name="target">Selector of the scheme this crosswalk translates to.</param>
    /// <param name="mappings">How each source assertion translates, in declared order.</param>
    /// <param name="selections">Cross-field decisions, in declared order. Empty when there are none.</param>
    public ContextCrosswalkDescriptor(string id, string version, string name, string source, string target, IReadOnlyList<CrosswalkMapping> mappings, IReadOnlyList<ContextCrosswalkSelection> selections)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Version = version ?? throw new ArgumentNullException(nameof(version));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Source = source ?? throw new ArgumentNullException(nameof(source));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Mappings = mappings ?? throw new ArgumentNullException(nameof(mappings));
        Selections = selections ?? throw new ArgumentNullException(nameof(selections));
    }

    /// <summary>Crosswalk id, from the crosswalk document; what <c>translate</c> takes.</summary>
    public string Id { get; }

    /// <summary>Concrete crosswalk version that answers in this Context.</summary>
    public string Version { get; }

    /// <summary>Human-readable crosswalk name.</summary>
    public string Name { get; }

    /// <summary>Selector of the scheme this crosswalk translates from.</summary>
    public string Source { get; }

    /// <summary>Selector of the scheme this crosswalk translates to.</summary>
    public string Target { get; }

    /// <summary>How each source assertion translates, in declared order.</summary>
    public IReadOnlyList<CrosswalkMapping> Mappings { get; }

    /// <summary>Cross-field decisions, in declared order. Empty when there are none.</summary>
    public IReadOnlyList<ContextCrosswalkSelection> Selections { get; }

    /// <summary>General usage and review guidance, when the crosswalk declares it.</summary>
    public string? Guidance { get; set; }

    /// <summary>Primary citation for the crosswalk, when it declares one.</summary>
    public string? Citation { get; set; }

    /// <summary>The crosswalk document's own overall marking, exactly as its <c>crosswalk.marking</c> writes it. Display only: never interpreted. Absent when the document declares none.</summary>
    public string? Marking { get; set; }
}

/// <summary>One cross-field decision a Context's crosswalk applies, as its handbook prints it, with every candidate's treatment written out.</summary>
public sealed record ContextCrosswalkSelection
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Selection id, as reviewed.</param>
    /// <param name="strategy">How one candidate is chosen.</param>
    /// <param name="candidates">Candidates in declared order; order breaks ties, a fallback is last.</param>
    public ContextCrosswalkSelection(string id, CrosswalkSelectionStrategy strategy, IReadOnlyList<ContextCrosswalkCandidate> candidates)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Strategy = strategy;
        Candidates = candidates ?? throw new ArgumentNullException(nameof(candidates));
    }

    /// <summary>Selection id, as reviewed.</summary>
    public string Id { get; }

    /// <summary>How one candidate is chosen.</summary>
    public CrosswalkSelectionStrategy Strategy { get; }

    /// <summary>Candidates in declared order; order breaks ties, a fallback is last.</summary>
    public IReadOnlyList<ContextCrosswalkCandidate> Candidates { get; }
}

/// <summary>Context envelope returned by a directional crosswalk translation.</summary>
public sealed record ContextCrosswalkTranslationResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextCrosswalkTranslationResult(ContextResolution resolution, CrosswalkTranslationResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public CrosswalkTranslationResult Result { get; }
}

/// <summary>Response body for GET /v1/ctx/{ctxId}/{version}: decomposed context.</summary>
public sealed record ContextDescription
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Context id.</param>
    /// <param name="version">Concrete context version after <c>latest</c> resolution.</param>
    /// <param name="scheme">The composed scheme (base of the layer stack).</param>
    /// <param name="schemes">Every scheme this Context holds, primary first, each with the selector that addresses it.</param>
    public ContextDescription(string id, string version, ContextComponentDescriptor scheme, IReadOnlyList<ContextSchemeDescriptor> schemes)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Version = version ?? throw new ArgumentNullException(nameof(version));
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        Schemes = schemes ?? throw new ArgumentNullException(nameof(schemes));
    }

    /// <summary>Context id.</summary>
    public string Id { get; }

    /// <summary>Concrete context version after <c>latest</c> resolution.</summary>
    public string Version { get; }

    /// <summary>The composed scheme (base of the layer stack).</summary>
    public ContextComponentDescriptor Scheme { get; }

    /// <summary>Every scheme this Context holds, primary first, each with the selector that addresses it.</summary>
    public IReadOnlyList<ContextSchemeDescriptor> Schemes { get; }

    /// <summary>Optional human-readable description copied from the declaration.</summary>
    public string? Description { get; set; }

    /// <summary>Guide components in precedence order, or omitted when none.</summary>
    public IReadOnlyList<ContextComponentDescriptor>? Guides { get; set; }

    /// <summary>Access policy component, or omitted when the context defines no access doc.</summary>
    public ContextComponentDescriptor? Access { get; set; }

    /// <summary>Crosswalk components in declaration order, or omitted when the context declares none. A crosswalk the context follows at <c>latest</c> reports here the concrete version that answered. This is provenance; the source and target schemes and the reviewed mappings are on <c>crosswalk/describe</c>.</summary>
    public IReadOnlyList<ContextComponentDescriptor>? Crosswalks { get; set; }
}

/// <summary>Resolved Context envelope returned by document audit operations.</summary>
public sealed record ContextDocumentAuditResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    /// <param name="responseProjection">Projection of the full assessment, including counts before filtering.</param>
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

    /// <summary>Projection of the full assessment, including counts before filtering.</summary>
    public DocumentResponseProjection ResponseProjection { get; }
}

/// <summary>Resolved Context envelope returned by the document decision operation.</summary>
public sealed record ContextDocumentDecisionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    /// <param name="responseProjection">Projection of the full assessment, including counts before filtering.</param>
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

    /// <summary>Projection of the full assessment, including counts before filtering.</summary>
    public DocumentResponseProjection ResponseProjection { get; }
}

/// <summary>Context envelope returned by guide evaluation.</summary>
public sealed record ContextGuideEvaluationResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextGuideEvaluationResult(ContextResolution resolution, EvaluationResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public EvaluationResult Result { get; }
}

/// <summary>Context envelope returned by guide text scanning.</summary>
public sealed record ContextGuideScanResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextGuideScanResult(ContextResolution resolution, IReadOnlyList<GuideScanResult> result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public IReadOnlyList<GuideScanResult> Result { get; }
}

/// <summary>Context envelope returned by guide structural view.</summary>
public sealed record ContextGuideViewResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextGuideViewResult(ContextResolution resolution, GuideStructuralView result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public GuideStructuralView Result { get; }
}

/// <summary>Response body for GET /v1/ctx: the context ids this caller may use.</summary>
public sealed record ContextList
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="contexts">Context ids the caller may use, sorted alphabetically.</param>
    public ContextList(IReadOnlyList<string> contexts)
    {
        Contexts = contexts ?? throw new ArgumentNullException(nameof(contexts));
    }

    /// <summary>Context ids the caller may use, sorted alphabetically.</summary>
    public IReadOnlyList<string> Contexts { get; }
}

/// <summary>Resolution identity shared by every branch of one Context operation.</summary>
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

/// <summary>Context envelope returned by scheme aggregation.</summary>
public sealed record ContextSchemeAggregateResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeAggregateResult(ContextResolution resolution, AggregateResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public AggregateResult Result { get; }
}

/// <summary>Context envelope returned by concept description.</summary>
public sealed record ContextSchemeConceptDescriptionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeConceptDescriptionResult(ContextResolution resolution, ConceptDescription result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public ConceptDescription Result { get; }
}

/// <summary>Context envelope returned by scheme coverage checks.</summary>
public sealed record ContextSchemeCoverageResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeCoverageResult(ContextResolution resolution, CheckCoverageResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public CheckCoverageResult Result { get; }
}

/// <summary>One scheme a Context holds, and the selector that addresses it.</summary>
public sealed record ContextSchemeDescriptor
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="selector">Context-local key that selects this scheme.</param>
    /// <param name="id">Scheme id, from the scheme document itself.</param>
    /// <param name="version">Scheme version, from the scheme document itself.</param>
    /// <param name="roles">What this scheme is to the Context. Never empty.</param>
    public ContextSchemeDescriptor(string selector, string id, string version, IReadOnlyList<ContextSchemeRole> roles)
    {
        Selector = selector ?? throw new ArgumentNullException(nameof(selector));
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Version = version ?? throw new ArgumentNullException(nameof(version));
        Roles = roles ?? throw new ArgumentNullException(nameof(roles));
    }

    /// <summary>Context-local key that selects this scheme.</summary>
    public string Selector { get; }

    /// <summary>Scheme id, from the scheme document itself.</summary>
    public string Id { get; }

    /// <summary>Scheme version, from the scheme document itself.</summary>
    public string Version { get; }

    /// <summary>What this scheme is to the Context. Never empty.</summary>
    public IReadOnlyList<ContextSchemeRole> Roles { get; }
}

/// <summary>Context envelope returned by scheme diff.</summary>
public sealed record ContextSchemeDiffResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeDiffResult(ContextResolution resolution, DiffResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public DiffResult Result { get; }
}

/// <summary>Context envelope returned by a scheme explanation.</summary>
public sealed record ContextSchemeExplainResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeExplainResult(ContextResolution resolution, ExplanationTrace result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public ExplanationTrace Result { get; }
}

/// <summary>Context envelope returned by scheme notice collection.</summary>
public sealed record ContextSchemeNoticesResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeNoticesResult(ContextResolution resolution, IReadOnlyList<Notice> result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public IReadOnlyList<Notice> Result { get; }
}

/// <summary>Context envelope returned by scheme processing.</summary>
public sealed record ContextSchemeProcessResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeProcessResult(ContextResolution resolution, ProcessResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public ProcessResult Result { get; }
}

/// <summary>Context envelope returned by scheme rendering.</summary>
public sealed record ContextSchemeRenderResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeRenderResult(ContextResolution resolution, RenderResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public RenderResult Result { get; }
}

/// <summary>Context envelope returned by scheme text scanning.</summary>
public sealed record ContextSchemeScanResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeScanResult(ContextResolution resolution, ScanOutcome result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public ScanOutcome Result { get; }
}

/// <summary>Context envelope returned by per-category scheme suggestions: the options keyed by category id, the same map a process call returns in <c>suggestionsFor</c>.</summary>
public sealed record ContextSchemeSuggestForCategoriesResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeSuggestForCategoriesResult(ContextResolution resolution, IReadOnlyDictionary<string, SuggestResult> result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public IReadOnlyDictionary<string, SuggestResult> Result { get; }
}

/// <summary>Context envelope returned by scheme suggestions.</summary>
public sealed record ContextSchemeSuggestResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeSuggestResult(ContextResolution resolution, SuggestResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public SuggestResult Result { get; }
}

/// <summary>Context envelope returned by scheme validation.</summary>
public sealed record ContextSchemeValidateResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeValidateResult(ContextResolution resolution, ValidateResult result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public ValidateResult Result { get; }
}

/// <summary>Context envelope returned by scheme structural view.</summary>
public sealed record ContextSchemeViewResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="resolution">Single resolved composition used throughout the operation.</param>
    /// <param name="result">Typed operation result.</param>
    public ContextSchemeViewResult(ContextResolution resolution, SchemeStructuralView result)
    {
        Resolution = resolution ?? throw new ArgumentNullException(nameof(resolution));
        Result = result ?? throw new ArgumentNullException(nameof(result));
    }

    /// <summary>Single resolved composition used throughout the operation.</summary>
    public ContextResolution Resolution { get; }

    /// <summary>Typed operation result.</summary>
    public SchemeStructuralView Result { get; }
}

/// <summary>Response body for GET /v1/ctx/{ctxId}: versions for a given context id.</summary>
public sealed record ContextVersions
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Echoed context id.</param>
    /// <param name="versions">Every installed version the caller may use, sorted highest-first.</param>
    public ContextVersions(string id, IReadOnlyList<string> versions)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Versions = versions ?? throw new ArgumentNullException(nameof(versions));
    }

    /// <summary>Echoed context id.</summary>
    public string Id { get; }

    /// <summary>Every installed version the caller may use, sorted highest-first.</summary>
    public IReadOnlyList<string> Versions { get; }
}

/// <summary>Translation that reached target-scheme processing.</summary>
public sealed record CrosswalkCompletedTranslationResult : CrosswalkTranslationResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="crosswalk">Crosswalk artifact used for the operation.</param>
    /// <param name="sourceScheme">Source scheme artifact.</param>
    /// <param name="targetScheme">Target scheme artifact.</param>
    /// <param name="source">What validate answers for the source marking: its facts, whether it stands, and how it was read. A translation reads the source; it does not correct it, so the answer carries no fix paths.</param>
    /// <param name="outcomes">Ordered treatment of every source assertion.</param>
    /// <param name="selections">Cross-field candidate chosen for every declared selection.</param>
    /// <param name="target">What validate answers for the target marking, built only from the carried assertions. Nothing was read, so it has no <c>recognition</c>.</param>
    /// <param name="status">Completion state after source and target processing.</param>
    public CrosswalkCompletedTranslationResult(ArtifactReference crosswalk, ArtifactReference sourceScheme, ArtifactReference targetScheme, ValidateResult source, IReadOnlyList<CrosswalkOutcome> outcomes, IReadOnlyList<CrosswalkSelectionOutcome> selections, ValidateResult target, CrosswalkCompletedTranslationStatus status)
    {
        Crosswalk = crosswalk ?? throw new ArgumentNullException(nameof(crosswalk));
        SourceScheme = sourceScheme ?? throw new ArgumentNullException(nameof(sourceScheme));
        TargetScheme = targetScheme ?? throw new ArgumentNullException(nameof(targetScheme));
        Source = source ?? throw new ArgumentNullException(nameof(source));
        Outcomes = outcomes ?? throw new ArgumentNullException(nameof(outcomes));
        Selections = selections ?? throw new ArgumentNullException(nameof(selections));
        Target = target ?? throw new ArgumentNullException(nameof(target));
        Status = status;
    }

    /// <summary>Crosswalk artifact used for the operation.</summary>
    public ArtifactReference Crosswalk { get; }

    /// <summary>Source scheme artifact.</summary>
    public ArtifactReference SourceScheme { get; }

    /// <summary>Target scheme artifact.</summary>
    public ArtifactReference TargetScheme { get; }

    /// <summary>What validate answers for the source marking: its facts, whether it stands, and how it was read. A translation reads the source; it does not correct it, so the answer carries no fix paths.</summary>
    public ValidateResult Source { get; }

    /// <summary>Ordered treatment of every source assertion.</summary>
    public IReadOnlyList<CrosswalkOutcome> Outcomes { get; }

    /// <summary>Cross-field candidate chosen for every declared selection.</summary>
    public IReadOnlyList<CrosswalkSelectionOutcome> Selections { get; }

    /// <summary>What validate answers for the target marking, built only from the carried assertions. Nothing was read, so it has no <c>recognition</c>.</summary>
    public ValidateResult Target { get; }

    /// <summary>Completion state after source and target processing.</summary>
    public CrosswalkCompletedTranslationStatus Status { get; }
}

/// <summary>Response body for GET /v1/ctx/{ctxId}/{version?}/crosswalk/describe: every crosswalk the context holds.</summary>
public sealed record CrosswalkDescription
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="crosswalks">Every crosswalk in the context, in declaration order.</param>
    public CrosswalkDescription(IReadOnlyList<ContextCrosswalkDescriptor> crosswalks)
    {
        Crosswalks = crosswalks ?? throw new ArgumentNullException(nameof(crosswalks));
    }

    /// <summary>Every crosswalk in the context, in declaration order.</summary>
    public IReadOnlyList<ContextCrosswalkDescriptor> Crosswalks { get; }
}

/// <summary>A matched prohibition that aborted a crosswalk translation.</summary>
public abstract record CrosswalkForbidMatch
{
    private protected CrosswalkForbidMatch() { }
}

/// <summary>Translation aborted before target processing by one or more prohibitions.</summary>
public sealed record CrosswalkForbiddenTranslationResult : CrosswalkTranslationResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="crosswalk">Crosswalk artifact used for the operation.</param>
    /// <param name="sourceScheme">Source scheme artifact.</param>
    /// <param name="targetScheme">Target scheme artifact.</param>
    /// <param name="source">What validate answers for the source marking: its facts, whether it stands, and how it was read. A translation reads the source; it does not correct it, so the answer carries no fix paths.</param>
    /// <param name="outcomes">Ordered treatment of every source assertion.</param>
    /// <param name="selections">Cross-field candidate chosen for every declared selection.</param>
    /// <param name="forbiddenBy">Every matched prohibition, in deterministic evaluation order.</param>
    /// <param name="status">Terminal hard-stop state.</param>
    public CrosswalkForbiddenTranslationResult(ArtifactReference crosswalk, ArtifactReference sourceScheme, ArtifactReference targetScheme, ValidateResult source, IReadOnlyList<CrosswalkOutcome> outcomes, IReadOnlyList<CrosswalkSelectionOutcome> selections, IReadOnlyList<CrosswalkForbidMatch> forbiddenBy, string status)
    {
        Crosswalk = crosswalk ?? throw new ArgumentNullException(nameof(crosswalk));
        SourceScheme = sourceScheme ?? throw new ArgumentNullException(nameof(sourceScheme));
        TargetScheme = targetScheme ?? throw new ArgumentNullException(nameof(targetScheme));
        Source = source ?? throw new ArgumentNullException(nameof(source));
        Outcomes = outcomes ?? throw new ArgumentNullException(nameof(outcomes));
        Selections = selections ?? throw new ArgumentNullException(nameof(selections));
        ForbiddenBy = forbiddenBy ?? throw new ArgumentNullException(nameof(forbiddenBy));
        Status = status ?? throw new ArgumentNullException(nameof(status));
    }

    /// <summary>Crosswalk artifact used for the operation.</summary>
    public ArtifactReference Crosswalk { get; }

    /// <summary>Source scheme artifact.</summary>
    public ArtifactReference SourceScheme { get; }

    /// <summary>Target scheme artifact.</summary>
    public ArtifactReference TargetScheme { get; }

    /// <summary>What validate answers for the source marking: its facts, whether it stands, and how it was read. A translation reads the source; it does not correct it, so the answer carries no fix paths.</summary>
    public ValidateResult Source { get; }

    /// <summary>Ordered treatment of every source assertion.</summary>
    public IReadOnlyList<CrosswalkOutcome> Outcomes { get; }

    /// <summary>Cross-field candidate chosen for every declared selection.</summary>
    public IReadOnlyList<CrosswalkSelectionOutcome> Selections { get; }

    /// <summary>Every matched prohibition, in deterministic evaluation order.</summary>
    public IReadOnlyList<CrosswalkForbidMatch> ForbiddenBy { get; }

    /// <summary>Terminal hard-stop state.</summary>
    public string Status { get; }
}

/// <summary>One mapping of a Context's crosswalk, as its handbook prints it. The engine writes each side from the schemes' own category and concept names, so the row reads without the crosswalk document and carries no ids a program could load back in as a crosswalk. A row reads:</summary>
public sealed record CrosswalkMapping
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Stable identifier the mapping was reviewed under.</param>
    /// <param name="source">The source fact this mapping decides, written <c>Category: Concept</c> in the source scheme's names. A value-bearing concept shows its value in parentheses, such as <c>Review date: Date (2030-01-01)</c>.</param>
    /// <param name="disposition">Whether the fact is carried, reviewed, omitted, or forbids translation.</param>
    /// <param name="reason">Why the mapping decides as it does.</param>
    public CrosswalkMapping(string id, string source, CrosswalkDisposition disposition, string reason)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Source = source ?? throw new ArgumentNullException(nameof(source));
        Disposition = disposition;
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>Stable identifier the mapping was reviewed under.</summary>
    public string Id { get; }

    /// <summary>The source fact this mapping decides, written <c>Category: Concept</c> in the source scheme's names. A value-bearing concept shows its value in parentheses, such as <c>Review date: Date (2030-01-01)</c>.</summary>
    public string Source { get; }

    /// <summary>Whether the fact is carried, reviewed, omitted, or forbids translation.</summary>
    public CrosswalkDisposition Disposition { get; }

    /// <summary>Why the mapping decides as it does.</summary>
    public string Reason { get; }

    /// <summary>The target facts, one per entry, written as <c>source</c> is in the target scheme's names. A target that copies the source's value says so, such as <c>Review date: Date (value copied)</c>. <c>carry</c> emits every entry; <c>review</c> proposes them. Absent for <c>omit</c> and <c>forbid</c>, which have none.</summary>
    public IReadOnlyList<string>? Targets { get; set; }

    /// <summary>Authority or reviewed source behind the mapping, when one exists.</summary>
    public string? Authority { get; set; }

    /// <summary>Operator guidance for applying or reviewing this mapping.</summary>
    public string? Guidance { get; set; }

    /// <summary>Citation supporting this mapping decision.</summary>
    public string? Citation { get; set; }
}

/// <summary>A per-assertion mapping that prohibited a crosswalk translation.</summary>
public sealed record CrosswalkMappingForbidMatch : CrosswalkForbidMatch
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">A per-assertion mapping prohibited the translation.</param>
    /// <param name="mappingId">Stable mapping id.</param>
    /// <param name="source">Source assertion that matched the mapping.</param>
    /// <param name="reason">Human-readable basis for the prohibition.</param>
    public CrosswalkMappingForbidMatch(string kind, string mappingId, AssertionReference source, string reason)
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        MappingId = mappingId ?? throw new ArgumentNullException(nameof(mappingId));
        Source = source ?? throw new ArgumentNullException(nameof(source));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>A per-assertion mapping prohibited the translation.</summary>
    public string Kind { get; }

    /// <summary>Stable mapping id.</summary>
    public string MappingId { get; }

    /// <summary>Source assertion that matched the mapping.</summary>
    public AssertionReference Source { get; }

    /// <summary>Human-readable basis for the prohibition.</summary>
    public string Reason { get; }

    /// <summary>Authority copied from the mapping, when declared.</summary>
    public string? Authority { get; set; }

    /// <summary>Operator guidance copied from the mapping, when declared.</summary>
    public string? Guidance { get; set; }

    /// <summary>Supporting citation copied from the mapping, when declared.</summary>
    public string? Citation { get; set; }
}

/// <summary>Per-assertion decision produced by a crosswalk translation.</summary>
public sealed record CrosswalkOutcome
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="source">Source assertion considered by the crosswalk.</param>
    /// <param name="disposition">Mapping decision, <c>unmapped</c> when the artifact has no rule, or <c>not-selected</c> when the assertion is covered only by a selection candidate that lost.</param>
    /// <param name="targets">Emitted targets for <c>carry</c>, proposed targets for <c>review</c>.</param>
    /// <param name="reason">Reviewable explanation of the decision.</param>
    public CrosswalkOutcome(AssertionReference source, string disposition, IReadOnlyList<AssertionReference> targets, string reason)
    {
        Source = source ?? throw new ArgumentNullException(nameof(source));
        Disposition = disposition ?? throw new ArgumentNullException(nameof(disposition));
        Targets = targets ?? throw new ArgumentNullException(nameof(targets));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>Source assertion considered by the crosswalk.</summary>
    public AssertionReference Source { get; }

    /// <summary>Mapping decision, <c>unmapped</c> when the artifact has no rule, or <c>not-selected</c> when the assertion is covered only by a selection candidate that lost.</summary>
    public string Disposition { get; }

    /// <summary>Emitted targets for <c>carry</c>, proposed targets for <c>review</c>.</summary>
    public IReadOnlyList<AssertionReference> Targets { get; }

    /// <summary>Reviewable explanation of the decision.</summary>
    public string Reason { get; }

    /// <summary>Matched mapping id, absent when no mapping covers the assertion. On a <c>not-selected</c> outcome, <c>&lt;selection&gt;:&lt;candidate&gt;</c> names the candidate that lost.</summary>
    public string? MappingId { get; set; }

    /// <summary>Authority copied from the mapping, when declared.</summary>
    public string? Authority { get; set; }

    /// <summary>Operator guidance copied from the mapping, when declared.</summary>
    public string? Guidance { get; set; }

    /// <summary>Supporting citation copied from the mapping, when declared.</summary>
    public string? Citation { get; set; }
}

/// <summary>A selected cross-field candidate that prohibited a crosswalk translation.</summary>
public sealed record CrosswalkSelectionForbidMatch : CrosswalkForbidMatch
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">A selected cross-field candidate prohibited the translation.</param>
    /// <param name="selectionId">Selection definition id.</param>
    /// <param name="candidateId">Selected candidate id.</param>
    /// <param name="sources">Source assertions explicitly covered by the candidate.</param>
    /// <param name="reason">Human-readable basis for the prohibition.</param>
    public CrosswalkSelectionForbidMatch(string kind, string selectionId, string candidateId, IReadOnlyList<AssertionReference> sources, string reason)
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        SelectionId = selectionId ?? throw new ArgumentNullException(nameof(selectionId));
        CandidateId = candidateId ?? throw new ArgumentNullException(nameof(candidateId));
        Sources = sources ?? throw new ArgumentNullException(nameof(sources));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>A selected cross-field candidate prohibited the translation.</summary>
    public string Kind { get; }

    /// <summary>Selection definition id.</summary>
    public string SelectionId { get; }

    /// <summary>Selected candidate id.</summary>
    public string CandidateId { get; }

    /// <summary>Source assertions explicitly covered by the candidate.</summary>
    public IReadOnlyList<AssertionReference> Sources { get; }

    /// <summary>Human-readable basis for the prohibition.</summary>
    public string Reason { get; }

    /// <summary>Authority copied from the candidate, when declared.</summary>
    public string? Authority { get; set; }

    /// <summary>Operator guidance copied from the candidate, when declared.</summary>
    public string? Guidance { get; set; }

    /// <summary>Supporting citation copied from the candidate, when declared.</summary>
    public string? Citation { get; set; }
}

/// <summary>Selected branch of one cross-field crosswalk decision.</summary>
public sealed record CrosswalkSelectionOutcome
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="selectionId">Selection definition id.</param>
    /// <param name="candidateId">Candidate chosen by the selection strategy.</param>
    /// <param name="disposition">Treatment applied by the selected candidate.</param>
    /// <param name="targets">Targets emitted for <c>carry</c>, or proposed for <c>review</c>.</param>
    /// <param name="reason">Human-readable basis copied from the selected candidate.</param>
    public CrosswalkSelectionOutcome(string selectionId, string candidateId, CrosswalkDisposition disposition, IReadOnlyList<AssertionReference> targets, string reason)
    {
        SelectionId = selectionId ?? throw new ArgumentNullException(nameof(selectionId));
        CandidateId = candidateId ?? throw new ArgumentNullException(nameof(candidateId));
        Disposition = disposition;
        Targets = targets ?? throw new ArgumentNullException(nameof(targets));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
    }

    /// <summary>Selection definition id.</summary>
    public string SelectionId { get; }

    /// <summary>Candidate chosen by the selection strategy.</summary>
    public string CandidateId { get; }

    /// <summary>Treatment applied by the selected candidate.</summary>
    public CrosswalkDisposition Disposition { get; }

    /// <summary>Targets emitted for <c>carry</c>, or proposed for <c>review</c>.</summary>
    public IReadOnlyList<AssertionReference> Targets { get; }

    /// <summary>Human-readable basis copied from the selected candidate.</summary>
    public string Reason { get; }

    /// <summary>Authority copied from the selected candidate, when declared.</summary>
    public string? Authority { get; set; }

    /// <summary>Operator guidance copied from the selected candidate, when declared.</summary>
    public string? Guidance { get; set; }

    /// <summary>Supporting citation copied from the selected candidate, when declared.</summary>
    public string? Citation { get; set; }
}

/// <summary>Result of applying a reviewed directional crosswalk.</summary>
public abstract record CrosswalkTranslationResult
{
    private protected CrosswalkTranslationResult() { }
}

/// <summary>Comparison of two assertion sets: which assertions were added, removed, or shared.</summary>
public sealed record DiffResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="added">Assertions in the second marking and not the first. They are marked <c>refused</c> when the second marking does not stand.</param>
    /// <param name="removed">Assertions in the first marking and not the second. They are marked <c>refused</c> when the first marking does not stand.</param>
    /// <param name="common">Assertions in both markings, as the first marking holds them. Concept and category decide sameness; confidence, source and value are not compared. They are marked <c>refused</c> when either marking does not stand.</param>
    public DiffResult(IReadOnlyList<Assertion> added, IReadOnlyList<Assertion> removed, IReadOnlyList<Assertion> common)
    {
        Added = added ?? throw new ArgumentNullException(nameof(added));
        Removed = removed ?? throw new ArgumentNullException(nameof(removed));
        Common = common ?? throw new ArgumentNullException(nameof(common));
    }

    /// <summary>Assertions in the second marking and not the first. They are marked <c>refused</c> when the second marking does not stand.</summary>
    public IReadOnlyList<Assertion> Added { get; }

    /// <summary>Assertions in the first marking and not the second. They are marked <c>refused</c> when the first marking does not stand.</summary>
    public IReadOnlyList<Assertion> Removed { get; }

    /// <summary>Assertions in both markings, as the first marking holds them. Concept and category decide sameness; confidence, source and value are not compared. They are marked <c>refused</c> when either marking does not stand.</summary>
    public IReadOnlyList<Assertion> Common { get; }
}

/// <summary>One settled assertion and the text that represents it to a reader.</summary>
public sealed record DisplayedAssertion
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="assertion">The complete assertion, including its source and confidence.</param>
    /// <param name="display">Resolved form to show when explaining the requirement.</param>
    public DisplayedAssertion(Assertion assertion, string display)
    {
        Assertion = assertion ?? throw new ArgumentNullException(nameof(assertion));
        Display = display ?? throw new ArgumentNullException(nameof(display));
    }

    /// <summary>The complete assertion, including its source and confidence.</summary>
    public Assertion Assertion { get; }

    /// <summary>Resolved form to show when explaining the requirement.</summary>
    public string Display { get; }
}

/// <summary>Authored structural and analyst-determined guide audit of one document.</summary>
public sealed record DocumentAuditReport
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="markingRequirements">Evaluated canonical marking requirements, independent of discovered evidence.</param>
    /// <param name="whole">First authored whole with its associated surfaces combined, or null when absent.</param>
    /// <param name="wholes">Every authored document-wide marking occurrence.</param>
    /// <param name="wholeValidation">How the first authored whole was judged, as a whole that must cover the authored parts that read as markings, with the facts it states. Null when the document has no authored whole.</param>
    /// <param name="parts">Authored part markings and their governed regions.</param>
    /// <param name="wholeCoversParts">Authored whole coverage of authored parts.</param>
    /// <param name="unmarkedSpans">Text no part marking governs. Empty under a scheme with no parts.</param>
    /// <param name="proceduralFlags">Stable authored-procedure findings.</param>
    /// <param name="overallVerdict">Verdict derived only from authored structural dimensions.</param>
    /// <param name="vocabulary">Scheme-provided display vocabulary.</param>
    /// <param name="documentDigest">SHA-256 digest of the exact accepted UTF-8 document bytes.</param>
    /// <param name="guideAssessment">Guide compilation dimension, or null when no guide applies.</param>
    /// <param name="limitations">Document-level assessment limitations. With scope <c>guide</c>, a code is one of:</param>
    public DocumentAuditReport(DocumentMarkingRequirements markingRequirements, string? whole, IReadOnlyList<DocumentWholeOccurrence> wholes, MarkingValidation? wholeValidation, IReadOnlyList<DocumentPartAssessment> parts, CheckCoverageResult? wholeCoversParts, IReadOnlyList<DocumentUnmarkedSpan> unmarkedSpans, IReadOnlyList<string> proceduralFlags, DocumentOverallVerdict overallVerdict, IReadOnlyDictionary<string, Term>? vocabulary, string documentDigest, DocumentGuideAssessment? guideAssessment, IReadOnlyList<AssessmentLimitation> limitations)
    {
        MarkingRequirements = markingRequirements ?? throw new ArgumentNullException(nameof(markingRequirements));
        Whole = whole;
        Wholes = wholes ?? throw new ArgumentNullException(nameof(wholes));
        WholeValidation = wholeValidation;
        Parts = parts ?? throw new ArgumentNullException(nameof(parts));
        WholeCoversParts = wholeCoversParts;
        UnmarkedSpans = unmarkedSpans ?? throw new ArgumentNullException(nameof(unmarkedSpans));
        ProceduralFlags = proceduralFlags ?? throw new ArgumentNullException(nameof(proceduralFlags));
        OverallVerdict = overallVerdict;
        Vocabulary = vocabulary;
        DocumentDigest = documentDigest ?? throw new ArgumentNullException(nameof(documentDigest));
        GuideAssessment = guideAssessment;
        Limitations = limitations ?? throw new ArgumentNullException(nameof(limitations));
    }

    /// <summary>Evaluated canonical marking requirements, independent of discovered evidence.</summary>
    public DocumentMarkingRequirements MarkingRequirements { get; }

    /// <summary>First authored whole with its associated surfaces combined, or null when absent.</summary>
    public string? Whole { get; }

    /// <summary>Every authored document-wide marking occurrence.</summary>
    public IReadOnlyList<DocumentWholeOccurrence> Wholes { get; }

    /// <summary>How the first authored whole was judged, as a whole that must cover the authored parts that read as markings, with the facts it states. Null when the document has no authored whole.</summary>
    public MarkingValidation? WholeValidation { get; }

    /// <summary>Authored part markings and their governed regions.</summary>
    public IReadOnlyList<DocumentPartAssessment> Parts { get; }

    /// <summary>Authored whole coverage of authored parts.</summary>
    public CheckCoverageResult? WholeCoversParts { get; }

    /// <summary>Text no part marking governs. Empty under a scheme with no parts.</summary>
    public IReadOnlyList<DocumentUnmarkedSpan> UnmarkedSpans { get; }

    /// <summary>Stable authored-procedure findings.</summary>
    public IReadOnlyList<string> ProceduralFlags { get; }

    /// <summary>Verdict derived only from authored structural dimensions.</summary>
    public DocumentOverallVerdict OverallVerdict { get; }

    /// <summary>Scheme-provided display vocabulary.</summary>
    public IReadOnlyDictionary<string, Term>? Vocabulary { get; }

    /// <summary>SHA-256 digest of the exact accepted UTF-8 document bytes.</summary>
    public string DocumentDigest { get; }

    /// <summary>Guide compilation dimension, or null when no guide applies.</summary>
    public DocumentGuideAssessment? GuideAssessment { get; }

    /// <summary>Document-level assessment limitations. With scope <c>guide</c>, a code is one of:</summary>
    public IReadOnlyList<AssessmentLimitation> Limitations { get; }
}

/// <summary>The outcome of recording a decision on a guide finding.</summary>
public sealed record DocumentDecisionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="recorded">True only when the runtime's audit log wrote and synced the record. An in-process engine and a runtime with no audit log answer false.</param>
    /// <param name="record">The record, always in full whatever the response profile. When <c>recorded</c> is false it is what the runtime would keep.</param>
    /// <param name="report">The audit with the decision applied.</param>
    public DocumentDecisionResult(bool recorded, GuideDecisionRecord record, DocumentAuditReport report)
    {
        Recorded = recorded;
        Record = record ?? throw new ArgumentNullException(nameof(record));
        Report = report ?? throw new ArgumentNullException(nameof(report));
    }

    /// <summary>True only when the runtime's audit log wrote and synced the record. An in-process engine and a runtime with no audit log answer false.</summary>
    public bool Recorded { get; }

    /// <summary>The record, always in full whatever the response profile. When <c>recorded</c> is false it is what the runtime would keep.</summary>
    public GuideDecisionRecord Record { get; }

    /// <summary>The audit with the decision applied.</summary>
    public DocumentAuditReport Report { get; }
}

/// <summary>Guide dimension of a document audit.</summary>
public sealed record DocumentGuideAssessment
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">Conservative status of the determined compilation: <c>determined-insufficient</c> when any unit, whole or part, is not covered.</param>
    /// <param name="guides">Every guide the audit searched, in the order the Context holds them.</param>
    /// <param name="nominationCount">Number of lexical nominations.</param>
    /// <param name="unresolvedCount">Number of nominations the author still has to answer, as <c>GuideContentEvaluation.unresolvedFindingIds</c> defines them.</param>
    /// <param name="acceptedCount">Number of accepted nominations.</param>
    /// <param name="rejectedCount">Number of rejected nominations.</param>
    /// <param name="evidenceSpanCount">Number of evidence spans.</param>
    /// <param name="unitCoverage">Determined/projected coverage for each evaluation unit.</param>
    /// <param name="determinedRequiredWhole">Whole-document requirement from accepted/manual facts.</param>
    /// <param name="projectedRequiredWhole">Advisory whole-document requirement including unresolved facts.</param>
    /// <param name="determinedWholeCoverage">Authored whole coverage of the determined requirement, compared on the facts its own output writes, as <c>GuideUnitCoverage</c> describes. The whole is covered only when every occurrence of it meets the requirement. Null in two cases: there is no determined requirement, or there is one and an authored whole cannot be read, so it cannot be compared with the compiled marking. A client tells them apart by <c>determinedRequiredWhole</c>, which is null in the first case, and by <c>status</c>, which is <c>not-evaluated</c> in the second.</param>
    /// <param name="projectedWholeCoverage">Authored whole coverage of the projected requirement, compared as <c>determinedWholeCoverage</c> is. Null in the same two cases, judged against <c>projectedRequiredWhole</c>.</param>
    public DocumentGuideAssessment(GuideCompilationStatus status, IReadOnlyList<GuideSummary> guides, int nominationCount, int unresolvedCount, int acceptedCount, int rejectedCount, int evidenceSpanCount, IReadOnlyList<GuideUnitCoverage> unitCoverage, GuideCompiledResult? determinedRequiredWhole, GuideCompiledResult? projectedRequiredWhole, CheckCoverageResult? determinedWholeCoverage, CheckCoverageResult? projectedWholeCoverage)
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
    }

    /// <summary>Conservative status of the determined compilation: <c>determined-insufficient</c> when any unit, whole or part, is not covered.</summary>
    public GuideCompilationStatus Status { get; }

    /// <summary>Every guide the audit searched, in the order the Context holds them.</summary>
    public IReadOnlyList<GuideSummary> Guides { get; }

    /// <summary>Number of lexical nominations.</summary>
    public int NominationCount { get; }

    /// <summary>Number of nominations the author still has to answer, as <c>GuideContentEvaluation.unresolvedFindingIds</c> defines them.</summary>
    public int UnresolvedCount { get; }

    /// <summary>Number of accepted nominations.</summary>
    public int AcceptedCount { get; }

    /// <summary>Number of rejected nominations.</summary>
    public int RejectedCount { get; }

    /// <summary>Number of evidence spans.</summary>
    public int EvidenceSpanCount { get; }

    /// <summary>Determined/projected coverage for each evaluation unit.</summary>
    public IReadOnlyList<GuideUnitCoverage> UnitCoverage { get; }

    /// <summary>Whole-document requirement from accepted/manual facts.</summary>
    public GuideCompiledResult? DeterminedRequiredWhole { get; }

    /// <summary>Advisory whole-document requirement including unresolved facts.</summary>
    public GuideCompiledResult? ProjectedRequiredWhole { get; }

    /// <summary>Authored whole coverage of the determined requirement, compared on the facts its own output writes, as <c>GuideUnitCoverage</c> describes. The whole is covered only when every occurrence of it meets the requirement. Null in two cases: there is no determined requirement, or there is one and an authored whole cannot be read, so it cannot be compared with the compiled marking. A client tells them apart by <c>determinedRequiredWhole</c>, which is null in the first case, and by <c>status</c>, which is <c>not-evaluated</c> in the second.</summary>
    public CheckCoverageResult? DeterminedWholeCoverage { get; }

    /// <summary>Authored whole coverage of the projected requirement, compared as <c>determinedWholeCoverage</c> is. Null in the same two cases, judged against <c>projectedRequiredWhole</c>.</summary>
    public CheckCoverageResult? ProjectedWholeCoverage { get; }

    /// <summary>Evidence and unit detail, omitted by the summary profile.</summary>
    public GuideContentEvaluation? Evaluation { get; set; }
}

/// <summary>Marking requirements evaluated for this document. A whole is required only when its block says so; part is false under a scheme with no parts.</summary>
public sealed record DocumentMarkingRequirements
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="whole">Whether an authored document-wide marking is required.</param>
    /// <param name="part">Whether authored part markings are required for document text.</param>
    public DocumentMarkingRequirements(bool whole, bool part)
    {
        Whole = whole;
        Part = part;
    }

    /// <summary>Whether an authored document-wide marking is required.</summary>
    public bool Whole { get; }

    /// <summary>Whether authored part markings are required for document text.</summary>
    public bool Part { get; }

    /// <summary>Category ids required by the whole and document requirements that apply to this document, including categories already satisfied. Omitted when none apply.</summary>
    public IReadOnlyList<string>? WholeCategories { get; set; }
}

/// <summary>A part marking, the region it governs in UTF-8 bytes of the submitted document, and the judgment of the marking itself.</summary>
public sealed record DocumentPartAssessment
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive byte offset.</param>
    /// <param name="end">Zero-based exclusive byte offset.</param>
    /// <param name="marking">The part marking as the document writes it.</param>
    /// <param name="unitId">The unit id of the part, <c>part-</c> followed by its one-based position in the document. Guide results for the part carry the same id.</param>
    /// <param name="validation">How the part marking was judged, with the facts it states.</param>
    public DocumentPartAssessment(int start, int end, string marking, string unitId, MarkingValidation validation)
    {
        Start = start;
        End = end;
        Marking = marking ?? throw new ArgumentNullException(nameof(marking));
        UnitId = unitId ?? throw new ArgumentNullException(nameof(unitId));
        Validation = validation ?? throw new ArgumentNullException(nameof(validation));
    }

    /// <summary>Zero-based inclusive byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive byte offset.</summary>
    public int End { get; }

    /// <summary>The part marking as the document writes it.</summary>
    public string Marking { get; }

    /// <summary>The unit id of the part, <c>part-</c> followed by its one-based position in the document. Guide results for the part carry the same id.</summary>
    public string UnitId { get; }

    /// <summary>How the part marking was judged, with the facts it states.</summary>
    public MarkingValidation Validation { get; }

    /// <summary>The text the part marking governs. Omitted outside the full response profile.</summary>
    public string? Text { get; set; }
}

/// <summary>UTF-8 byte range of the full paragraphs holding the evidence in the submitted document. Findings of one rule whose passages overlap are one finding.</summary>
public sealed record DocumentPassage
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive byte offset.</param>
    /// <param name="end">Zero-based exclusive byte offset.</param>
    public DocumentPassage(int start, int end)
    {
        Start = start;
        End = end;
    }

    /// <summary>Zero-based inclusive byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive byte offset.</summary>
    public int End { get; }

    /// <summary>The passage's text, present in the standard and full response profiles.</summary>
    public string? Text { get; set; }
}

/// <summary>Counts the full, unprojected semantic result of a document operation.</summary>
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

/// <summary>Describes the explicit projection applied after full evaluation.</summary>
public sealed record DocumentResponseProjection
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="profile">Requested response detail profile.</param>
    /// <param name="detailsComplete">True only when the full profile returned every detail.</param>
    /// <param name="omittedFields">Paths to fields the profile omits, relative to the response envelope. Each path uses JSON Pointer escaping. A segment consisting of <c>*</c> matches every index of the array at that position in the path.</param>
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

    /// <summary>Paths to fields the profile omits, relative to the response envelope. Each path uses JSON Pointer escaping. A segment consisting of <c>*</c> matches every index of the array at that position in the path.</summary>
    public IReadOnlyList<string> OmittedFields { get; }

    /// <summary>Counts from the full result before projection.</summary>
    public DocumentResponseCounts Counts { get; }
}

/// <summary>A UTF-8 byte range of the submitted document that one part marking would govern, with no marking present.</summary>
public sealed record DocumentUnmarkedSpan
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive byte offset.</param>
    /// <param name="end">Zero-based exclusive byte offset.</param>
    /// <param name="unitId"><c>unmarked-</c> followed by the span's one-based position among the unmarked spans. Guide results for the span carry the same id.</param>
    public DocumentUnmarkedSpan(int start, int end, string unitId)
    {
        Start = start;
        End = end;
        UnitId = unitId ?? throw new ArgumentNullException(nameof(unitId));
    }

    /// <summary>Zero-based inclusive byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive byte offset.</summary>
    public int End { get; }

    /// <summary><c>unmarked-</c> followed by the span's one-based position among the unmarked spans. Guide results for the span carry the same id.</summary>
    public string UnitId { get; }

    /// <summary>Authored text, omitted outside the full response profile.</summary>
    public string? Text { get; set; }
}

/// <summary>A whole marking at its UTF-8 byte range in the submitted document.</summary>
public sealed record DocumentWholeOccurrence
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive byte offset.</param>
    /// <param name="end">Zero-based exclusive byte offset.</param>
    /// <param name="marking">The whole marking as the document writes it.</param>
    public DocumentWholeOccurrence(int start, int end, string marking)
    {
        Start = start;
        End = end;
        Marking = marking ?? throw new ArgumentNullException(nameof(marking));
    }

    /// <summary>Zero-based inclusive byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive byte offset.</summary>
    public int End { get; }

    /// <summary>The whole marking as the document writes it.</summary>
    public string Marking { get; }

    /// <summary>Separately located surfaces associated with this occurrence. Each has its own byte range in the original document. Omitted when empty.</summary>
    public IReadOnlyList<DocumentWholeSurface>? Surfaces { get; set; }
}

/// <summary>One surface of a whole marking at its UTF-8 byte range in the document.</summary>
public sealed record DocumentWholeSurface
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive byte offset.</param>
    /// <param name="end">Zero-based exclusive byte offset.</param>
    /// <param name="scope">Scheme scope this surface writes.</param>
    /// <param name="marking">Text of this surface as written.</param>
    public DocumentWholeSurface(int start, int end, string scope, string marking)
    {
        Start = start;
        End = end;
        Scope = scope ?? throw new ArgumentNullException(nameof(scope));
        Marking = marking ?? throw new ArgumentNullException(nameof(marking));
    }

    /// <summary>Zero-based inclusive byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive byte offset.</summary>
    public int End { get; }

    /// <summary>Scheme scope this surface writes.</summary>
    public string Scope { get; }

    /// <summary>Text of this surface as written.</summary>
    public string Marking { get; }
}

/// <summary>Affix written around every value of a field, rather than once around all of them.</summary>
public sealed record EachAffix
{
    /// <summary>Written before each value.</summary>
    public string? Prefix { get; set; }

    /// <summary>Written after each value.</summary>
    public string? Suffix { get; set; }
}

/// <summary>One way a marking can appear embedded inside free text, e.g. a parenthesized short form like "(H)" at the start of a paragraph. A scheme may declare multiple styles; all are matched during scanning.</summary>
public sealed record EmbeddedMarkingStyle
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="pattern">RegExp source (no flags) whose first capture group is the raw marking text. Example: <c>\(([^)]+)\)</c> for a marking in parentheses.</param>
    /// <param name="template">Template used when inserting a new embedded marking. Must include the literal token "{marking}" where the rendered marking is substituted. Example: "({marking}) ".</param>
    public EmbeddedMarkingStyle(string pattern, string template)
    {
        Pattern = pattern ?? throw new ArgumentNullException(nameof(pattern));
        Template = template ?? throw new ArgumentNullException(nameof(template));
    }

    /// <summary>RegExp source (no flags) whose first capture group is the raw marking text. Example: <c>\(([^)]+)\)</c> for a marking in parentheses.</summary>
    public string Pattern { get; }

    /// <summary>Template used when inserting a new embedded marking. Must include the literal token "{marking}" where the rendered marking is substituted. Example: "({marking}) ".</summary>
    public string Template { get; }

    /// <summary>"every-paragraph" when the scheme's parts lead every paragraph (<c>part.leads</c>). A host prompts on each new paragraph only when set. Document audit needs reader evidence before treating an unread wrapper as an attempted part marking.</summary>
    public string? AutoInsert { get; set; }
}

/// <summary>A request location, resource or operation-specific reason for a refusal.</summary>
public sealed record ErrorDetail
{
    /// <summary>Open set of reasons within a code. For an unfamiliar reason, use the code. A missing request member has reason <c>required</c> (400). An undeclared member or parameter has reason <c>undeclared-field</c>. A repeated JSON key or query parameter has reason <c>duplicate-key</c>. Both return 400. Use <c>field</c> for a body member and <c>parameter</c> for a query or path parameter.</summary>
    public string? Reason { get; set; }

    /// <summary>JSON Pointer into the request body. For a missing member, the pointer names where that member was required.</summary>
    public string? Field { get; set; }

    /// <summary>Name of the query or path parameter at fault.</summary>
    public string? Parameter { get; set; }

    /// <summary>Resource named by the request, when its identity may be disclosed.</summary>
    public ErrorResource? Resource { get; set; }

    /// <summary>Work ceiling reached, when known. Values include <c>input-length</c>, <c>transitions</c>, <c>lookups</c>, <c>live-states</c> and <c>sweep</c>.</summary>
    public string? Limit { get; set; }
}

/// <summary>An HTTP error. The response header <c>X-Request-Id</c> identifies this call. A refusal before routing uses a constant <c>NOT_FOUND</c> body without detail.</summary>
public sealed record ErrorResponse
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="code">Stable, open classification. Clients must accept unfamiliar codes. Current codes are <c>INVALID_INPUT</c> (400), <c>NOT_FOUND</c> (404), <c>METHOD_NOT_ALLOWED</c> (405), <c>CONFLICT</c> (409), <c>BODY_LIMIT</c> or <c>WORK_LIMIT</c> (413), <c>MISSING_COMPONENT</c> (422), <c>RATE_LIMITED</c> (429), <c>INTERNAL</c> (500), <c>UNAVAILABLE</c> (503) and <c>TIMEOUT</c> (504).</param>
    /// <param name="message">Human-readable explanation. Use <c>code</c> and <c>detail</c> for program decisions.</param>
    public ErrorResponse(string code, string message)
    {
        Code = code ?? throw new ArgumentNullException(nameof(code));
        Message = message ?? throw new ArgumentNullException(nameof(message));
    }

    /// <summary>Stable, open classification. Clients must accept unfamiliar codes. Current codes are <c>INVALID_INPUT</c> (400), <c>NOT_FOUND</c> (404), <c>METHOD_NOT_ALLOWED</c> (405), <c>CONFLICT</c> (409), <c>BODY_LIMIT</c> or <c>WORK_LIMIT</c> (413), <c>MISSING_COMPONENT</c> (422), <c>RATE_LIMITED</c> (429), <c>INTERNAL</c> (500), <c>UNAVAILABLE</c> (503) and <c>TIMEOUT</c> (504).</summary>
    public string Code { get; }

    /// <summary>Human-readable explanation. Use <c>code</c> and <c>detail</c> for program decisions.</summary>
    public string Message { get; }

    /// <summary>Structured information safe to disclose to this caller.</summary>
    public ErrorDetail? Detail { get; set; }

    /// <summary>Seconds until the rate-limit window resets. On 429 this matches <c>Retry-After</c>. Follow the header when retrying a request.</summary>
    public int? RetryAfter { get; set; }
}

/// <summary>Evaluation of the caller's selections across the named guides.</summary>
public sealed record EvaluationResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="selectedRules">The selected rules that were evaluated. Rules with a <c>when</c> condition are computed, not selected, and are not listed here.</param>
    /// <param name="activeComputedRules">The computed rules whose <c>when</c> condition the selection satisfied.</param>
    /// <param name="targets">One result per target scheme with contributions, in the order each scheme first contributes. Empty when no rule contributed a marking.</param>
    /// <param name="breakdown">One entry per evaluated rule: for each guide, its selected rules, then its computed rules.</param>
    /// <param name="contributingBreakdown">Entries in <c>breakdown</c> that contributed to a target marking.</param>
    public EvaluationResult(IReadOnlyList<GuideRule> selectedRules, IReadOnlyList<GuideRule> activeComputedRules, IReadOnlyList<GuideTargetResult> targets, IReadOnlyList<GuideBreakdownEntry> breakdown, IReadOnlyList<GuideBreakdownEntry> contributingBreakdown)
    {
        SelectedRules = selectedRules ?? throw new ArgumentNullException(nameof(selectedRules));
        ActiveComputedRules = activeComputedRules ?? throw new ArgumentNullException(nameof(activeComputedRules));
        Targets = targets ?? throw new ArgumentNullException(nameof(targets));
        Breakdown = breakdown ?? throw new ArgumentNullException(nameof(breakdown));
        ContributingBreakdown = contributingBreakdown ?? throw new ArgumentNullException(nameof(contributingBreakdown));
    }

    /// <summary>The selected rules that were evaluated. Rules with a <c>when</c> condition are computed, not selected, and are not listed here.</summary>
    public IReadOnlyList<GuideRule> SelectedRules { get; }

    /// <summary>The computed rules whose <c>when</c> condition the selection satisfied.</summary>
    public IReadOnlyList<GuideRule> ActiveComputedRules { get; }

    /// <summary>One result per target scheme with contributions, in the order each scheme first contributes. Empty when no rule contributed a marking.</summary>
    public IReadOnlyList<GuideTargetResult> Targets { get; }

    /// <summary>One entry per evaluated rule: for each guide, its selected rules, then its computed rules.</summary>
    public IReadOnlyList<GuideBreakdownEntry> Breakdown { get; }

    /// <summary>Entries in <c>breakdown</c> that contributed to a target marking.</summary>
    public IReadOnlyList<GuideBreakdownEntry> ContributingBreakdown { get; }
}

/// <summary>Full pipeline trace for one marking: parse input, repairs applied, inferences drawn, validation errors, and the final output.</summary>
public sealed record ExplanationTrace
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="input">The marking text the explanation was asked for, as given.</param>
    /// <param name="schemeId">The id of the scheme the marking was read against.</param>
    /// <param name="entries">Every step the pipeline took, in the order it took them.</param>
    /// <param name="repairs">Each repair rule that rewrote the input, in the order applied.</param>
    /// <param name="validationErrors">The constraints the settled marking violates.</param>
    /// <param name="inferences">Each concept an inference rule added, in the order added.</param>
    /// <param name="finalAssertions">The assertions the pipeline settled on, listed in print order as a validate result's <c>assertions</c> are.</param>
    /// <param name="rendered">The settled marking, written in the output format.</param>
    public ExplanationTrace(string input, string schemeId, IReadOnlyList<TraceEntry> entries, IReadOnlyList<TraceRepair> repairs, IReadOnlyList<TraceValidationIssue> validationErrors, IReadOnlyList<TraceInference> inferences, IReadOnlyList<Assertion> finalAssertions, string rendered)
    {
        Input = input ?? throw new ArgumentNullException(nameof(input));
        SchemeId = schemeId ?? throw new ArgumentNullException(nameof(schemeId));
        Entries = entries ?? throw new ArgumentNullException(nameof(entries));
        Repairs = repairs ?? throw new ArgumentNullException(nameof(repairs));
        ValidationErrors = validationErrors ?? throw new ArgumentNullException(nameof(validationErrors));
        Inferences = inferences ?? throw new ArgumentNullException(nameof(inferences));
        FinalAssertions = finalAssertions ?? throw new ArgumentNullException(nameof(finalAssertions));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
    }

    /// <summary>The marking text the explanation was asked for, as given.</summary>
    public string Input { get; }

    /// <summary>The id of the scheme the marking was read against.</summary>
    public string SchemeId { get; }

    /// <summary>Every step the pipeline took, in the order it took them.</summary>
    public IReadOnlyList<TraceEntry> Entries { get; }

    /// <summary>Each repair rule that rewrote the input, in the order applied.</summary>
    public IReadOnlyList<TraceRepair> Repairs { get; }

    /// <summary>The constraints the settled marking violates.</summary>
    public IReadOnlyList<TraceValidationIssue> ValidationErrors { get; }

    /// <summary>Each concept an inference rule added, in the order added.</summary>
    public IReadOnlyList<TraceInference> Inferences { get; }

    /// <summary>The assertions the pipeline settled on, listed in print order as a validate result's <c>assertions</c> are.</summary>
    public IReadOnlyList<Assertion> FinalAssertions { get; }

    /// <summary>The settled marking, written in the output format.</summary>
    public string Rendered { get; }

    /// <summary>How <c>document.parts</c> combined for comparison with the whole. Omitted when the engine made no rollup decisions for those parts.</summary>
    public IReadOnlyList<AggregateExplanation>? Explanations { get; set; }

    /// <summary>Resolved color of the settled marking, when available.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>A whole marking the engine has proven clears the errors in <c>resolves</c> and adds none. The engine reads the replacement back and judges it the same way as the original. The marking becomes valid when the fix clears every error. A fix may leave errors for the author to address.</summary>
public sealed record Fix
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="message">What this fix does, in words.</param>
    /// <param name="rendered">The complete corrected marking, verified by reading it back. For a wrapped scan occurrence this replaces the inner text only.</param>
    /// <param name="keeps">Concepts of the author's marking this fix keeps.</param>
    /// <param name="adds">Concepts introduced by the correction.</param>
    /// <param name="removes">Concepts of the author's marking this fix removes because an error names them.</param>
    /// <param name="resolves">The <c>ValidationError.id</c> of each error this fix clears, in report order. Read these ids against the originating report. For a scan match that is its nested validation, and for an unread mark it is the mark itself. An error left standing by this fix can still have a fix of its own.</param>
    public Fix(string message, string rendered, IReadOnlyList<AssertionReference> keeps, IReadOnlyList<AssertionReference> adds, IReadOnlyList<AssertionReference> removes, IReadOnlyList<string> resolves)
    {
        Message = message ?? throw new ArgumentNullException(nameof(message));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Keeps = keeps ?? throw new ArgumentNullException(nameof(keeps));
        Adds = adds ?? throw new ArgumentNullException(nameof(adds));
        Removes = removes ?? throw new ArgumentNullException(nameof(removes));
        Resolves = resolves ?? throw new ArgumentNullException(nameof(resolves));
    }

    /// <summary>What this fix does, in words.</summary>
    public string Message { get; }

    /// <summary>The complete corrected marking, verified by reading it back. For a wrapped scan occurrence this replaces the inner text only.</summary>
    public string Rendered { get; }

    /// <summary>Concepts of the author's marking this fix keeps.</summary>
    public IReadOnlyList<AssertionReference> Keeps { get; }

    /// <summary>Concepts introduced by the correction.</summary>
    public IReadOnlyList<AssertionReference> Adds { get; }

    /// <summary>Concepts of the author's marking this fix removes because an error names them.</summary>
    public IReadOnlyList<AssertionReference> Removes { get; }

    /// <summary>The <c>ValidationError.id</c> of each error this fix clears, in report order. Read these ids against the originating report. For a scan match that is its nested validation, and for an unread mark it is the mark itself. An error left standing by this fix can still have a fix of its own.</summary>
    public IReadOnlyList<string> Resolves { get; }

    /// <summary>Resolved color of the proposed marking, when the scheme supplies one.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>A concept that heads the values of another category, resolved to the list it heads.</summary>
public sealed record FormatHeaderAssociation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="concept">The concept written as the heading.</param>
    /// <param name="headerCategory">The category the heading concept is asserted in.</param>
    /// <param name="category">The category whose values the heading introduces.</param>
    /// <param name="position">Whether the heading is written before or after the values it heads.</param>
    public FormatHeaderAssociation(string concept, string headerCategory, string category, FormatHeaderPosition position)
    {
        Concept = concept ?? throw new ArgumentNullException(nameof(concept));
        HeaderCategory = headerCategory ?? throw new ArgumentNullException(nameof(headerCategory));
        Category = category ?? throw new ArgumentNullException(nameof(category));
        Position = position;
    }

    /// <summary>The concept written as the heading.</summary>
    public string Concept { get; }

    /// <summary>The category the heading concept is asserted in.</summary>
    public string HeaderCategory { get; }

    /// <summary>The category whose values the heading introduces.</summary>
    public string Category { get; }

    /// <summary>Whether the heading is written before or after the values it heads.</summary>
    public FormatHeaderPosition Position { get; }
}

/// <summary>Several values a format writes together that have a name or a written form of their own, with the text the format writes for them.</summary>
public sealed record FormatPhrase
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="text">What this format writes for the values, whether or not it is irregular.</param>
    /// <param name="concepts">The concepts the text stands for, each with its category, in the order the format writes them.</param>
    public FormatPhrase(string text, IReadOnlyList<AssertionReference> concepts)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
        Concepts = concepts ?? throw new ArgumentNullException(nameof(concepts));
    }

    /// <summary>What this format writes for the values, whether or not it is irregular.</summary>
    public string Text { get; }

    /// <summary>The concepts the text stands for, each with its category, in the order the format writes them.</summary>
    public IReadOnlyList<AssertionReference> Concepts { get; }

    /// <summary>Human-readable name of the phrase.</summary>
    public string? Name { get; set; }

    /// <summary>Human-readable definition of the phrase from its governing authority.</summary>
    public string? Definition { get; set; }

    /// <summary>Usage guidance for when and how to apply the phrase.</summary>
    public string? Guidance { get; set; }

    /// <summary>Where in the governing document the phrase was read from.</summary>
    public string? Citation { get; set; }
}

/// <summary>A format's encoding: which framing it uses, and nothing about the settings that framing takes, which are authoring content.</summary>
public sealed record FormatSyntax
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="type">The framing this format writes its text in.</param>
    public FormatSyntax(FormatSyntaxType type)
    {
        Type = type;
    }

    /// <summary>The framing this format writes its text in.</summary>
    public FormatSyntaxType Type { get; }
}

/// <summary>A format as the server describes it: what it writes and how it lays a marking out, not how it is built.</summary>
public sealed record FormatView
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">The output this entry describes, named by callers choosing an output format. For a scheme without <c>render.surfaces</c> it is a format id, which callers also name as an input format.</param>
    /// <param name="surface">Render surface this output writes. Its id names the corresponding scheme scope.</param>
    /// <param name="mode">Layout: <c>inline</c> runs the fields together, <c>block</c> puts each on its own line.</param>
    /// <param name="categoryOrder">The categories this format writes, in the order it writes them.</param>
    public FormatView(string id, string surface, RenderFormatMode mode, IReadOnlyList<string> categoryOrder)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Surface = surface ?? throw new ArgumentNullException(nameof(surface));
        Mode = mode;
        CategoryOrder = categoryOrder ?? throw new ArgumentNullException(nameof(categoryOrder));
    }

    /// <summary>The output this entry describes, named by callers choosing an output format. For a scheme without <c>render.surfaces</c> it is a format id, which callers also name as an input format.</summary>
    public string Id { get; }

    /// <summary>Render surface this output writes. Its id names the corresponding scheme scope.</summary>
    public string Surface { get; }

    /// <summary>Layout: <c>inline</c> runs the fields together, <c>block</c> puts each on its own line.</summary>
    public RenderFormatMode Mode { get; }

    /// <summary>The categories this format writes, in the order it writes them.</summary>
    public IReadOnlyList<string> CategoryOrder { get; }

    /// <summary>The view part of <c>id</c>, for a scheme that declares <c>render.surfaces</c>. It holds the plain view id, not the percent-encoded form <c>id</c> carries. Not a concept spelling view; that is <c>view</c>. Absent for a scheme whose formats are its outputs.</summary>
    public string? OutputView { get; set; }

    /// <summary>For a scheme that declares <c>render.surfaces</c>, the roles this view is its surface's default for: the roles a marking is written in this view for when a request names none. A surface whose <c>default</c> is one view id lists both roles on that view. A surface with a default per role lists <c>whole</c> on the whole's view and <c>part</c> on the part's, both on one view when they are the same. Empty on the surface's other views, so a picker filling a part field finds the part default on any surface. Absent for a scheme whose formats are its outputs, which has one default, <c>defaultOutputFormat</c>.</summary>
    public IReadOnlyList<ProcessingRole>? DefaultFor { get; set; }

    /// <summary>For a scheme that declares <c>render.surfaces</c>, the role of the markings this view is a view of, as the view declares it. Text read as this view is a marking of this role. Absent for a view with no role, and for a scheme whose formats are its outputs.</summary>
    public ProcessingRole? Role { get; set; }

    /// <summary>Default concept view for fields that do not name one.</summary>
    public string? View { get; set; }

    /// <summary>Written once before the nonempty whole, when it is written unconditionally.</summary>
    public string? Prefix { get; set; }

    /// <summary>Written once after the nonempty whole, when it is written unconditionally.</summary>
    public string? Suffix { get; set; }

    /// <summary>What this format writes between two adjacent categories by default.</summary>
    public string? Separator { get; set; }

    /// <summary>What is written between two values of one category, keyed by category id. A category absent from the map writes its values with no separator.</summary>
    public IReadOnlyDictionary<string, string>? CategorySeparators { get; set; }

    /// <summary>What is written immediately before a category, keyed by category id, with the format's per-boundary joins already applied. The first category in <c>categoryOrder</c> has nothing before it and is absent.</summary>
    public IReadOnlyDictionary<string, string>? SeparatorBefore { get; set; }

    /// <summary>The concept view a category is written in, keyed by category id, where it differs from the format's own <c>view</c>.</summary>
    public IReadOnlyDictionary<string, string>? CategoryViews { get; set; }

    /// <summary>How a category's tiered concepts compose into one token, keyed by category id, outermost tier first.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<TierComposition>>? CategoryTiers { get; set; }

    /// <summary>What is written around every single value of a category, keyed by category id, as opposed to once around all of them.</summary>
    public IReadOnlyDictionary<string, EachAffix>? CategoryEach { get; set; }

    /// <summary>Headings this format writes, paired with the lists they head.</summary>
    public IReadOnlyList<FormatHeaderAssociation>? Headers { get; set; }

    /// <summary>Phrases the scheme declares a written form for, in any format, that this format writes, each with the text this format writes for it.</summary>
    public IReadOnlyList<FormatPhrase>? Phrases { get; set; }

    /// <summary>Encoding. Absent means plain text.</summary>
    public FormatSyntax? Syntax { get; set; }
}

/// <summary>The person the host identified as applying guidance. The host takes it from its sign-in; it is never typed into the document. The runtime does not verify it: it is the person as the host identified them, and the runtime's own audit entry for a decision also binds the authenticated caller.</summary>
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

/// <summary>One basis a marking rests on, and the rule that supplied it.</summary>
public sealed record GuideBasis
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="citation">The rule as a marking cites it: the guide's citation, then its word for a rule and the rule's reference when the rule has one.</param>
    /// <param name="rule">The rule the basis came from.</param>
    public GuideBasis(string citation, RuleReference rule)
    {
        Citation = citation ?? throw new ArgumentNullException(nameof(citation));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
    }

    /// <summary>The rule as a marking cites it: the guide's citation, then its word for a rule and the rule's reference when the rule has one.</summary>
    public string Citation { get; }

    /// <summary>The rule the basis came from.</summary>
    public RuleReference Rule { get; }
}

/// <summary>Per-rule breakdown in a guide evaluation result.</summary>
public sealed record GuideBreakdownEntry
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rule">Qualified rule whose outcome was evaluated.</param>
    /// <param name="outcome">Rule outcome evaluated by the guide engine.</param>
    /// <param name="isComputed">Whether the rule was activated from other guide facts.</param>
    /// <param name="wasOverridden">Whether an active rule replaced this rule's outcome.</param>
    public GuideBreakdownEntry(RuleReference rule, GuideRuleOutcome outcome, bool isComputed, bool wasOverridden)
    {
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Outcome = outcome ?? throw new ArgumentNullException(nameof(outcome));
        IsComputed = isComputed;
        WasOverridden = wasOverridden;
    }

    /// <summary>Qualified rule whose outcome was evaluated.</summary>
    public RuleReference Rule { get; }

    /// <summary>Rule outcome evaluated by the guide engine.</summary>
    public GuideRuleOutcome Outcome { get; }

    /// <summary>Whether the rule was activated from other guide facts.</summary>
    public bool IsComputed { get; }

    /// <summary>Whether an active rule replaced this rule's outcome.</summary>
    public bool WasOverridden { get; }

    /// <summary>Qualified overriding rule when this outcome was replaced.</summary>
    public RuleReference? OverriddenBy { get; set; }
}

/// <summary>Full guide and scheme breakdown retained by the full response profile.</summary>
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

/// <summary>Deterministic guide compilation for one authority basis and unit.</summary>
public sealed record GuideCompiledResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="assertions">Effective compiled assertions, listed in print order as a validate result's are. They cover every surface, so they are marked <c>refused</c> when the marking does not stand on any of them, even where <c>valid</c> says its own text does.</param>
    /// <param name="rendered">The marking's own text: the facts its own output writes. For a scheme that declares <c>render.surfaces</c>, the own output is the default scope's surface in the view the marking's role takes there, which writes the facts of that scope its formats bind. For a scheme that declares one format for every marking, it is that format, which writes every category it binds, whatever the category's scope. A view's case writes only where it holds for the marking's facts. Facts another declared output writes are in <c>surfaces</c>; a fact the guidance or the record states that no declared output writes is reported as the limitation <c>fact-not-written</c>. Empty when the own output writes none of the marking's facts.</param>
    /// <param name="valid">Whether the marking's own text stands: no entry of <c>errors</c> is an error, as <c>ValidateResult.valid</c> defines it. Each entry of <c>surfaces</c> carries its own, so a host can tell an output that stands from one that does not. <c>detail.process</c> judges every fact and keeps every error.</param>
    /// <param name="errors">The errors about what the marking's own output writes: an error whose category is one it writes, that names a concept of such a category, or that breaks a scheme rule whose condition or action names such a category, and an error that names no category and no concept. An error that no entry of <c>surfaces</c> reports is reported here too, so every error of the judgment stands against some output.</param>
    /// <param name="warnings">Non-fatal scheme-processing warnings.</param>
    /// <param name="surfaces">Each other scope whose output writes a fact of the marking, such as a record of authority, written and judged as that scope, in scheme order. For a scheme that declares <c>render.surfaces</c>, a scope's output is its surface in its default view. For a scheme that declares one format for every marking, it is the first other format whose surfaces name the scope and leave out the default scope. A category default the scheme fills there counts, as the scheme's own rendering writes it.</param>
    /// <param name="basis">Each accepted rule the marking rests on, one entry for each rule, ordered by guide id and version and then by the rule's place in its guide. Empty when the scheme records no basis. What the marking itself records is the scheme's: see <c>SchemeProvenanceBasisDoc</c>.</param>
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

    /// <summary>Effective compiled assertions, listed in print order as a validate result's are. They cover every surface, so they are marked <c>refused</c> when the marking does not stand on any of them, even where <c>valid</c> says its own text does.</summary>
    public IReadOnlyList<Assertion> Assertions { get; }

    /// <summary>The marking's own text: the facts its own output writes. For a scheme that declares <c>render.surfaces</c>, the own output is the default scope's surface in the view the marking's role takes there, which writes the facts of that scope its formats bind. For a scheme that declares one format for every marking, it is that format, which writes every category it binds, whatever the category's scope. A view's case writes only where it holds for the marking's facts. Facts another declared output writes are in <c>surfaces</c>; a fact the guidance or the record states that no declared output writes is reported as the limitation <c>fact-not-written</c>. Empty when the own output writes none of the marking's facts.</summary>
    public string Rendered { get; }

    /// <summary>Whether the marking's own text stands: no entry of <c>errors</c> is an error, as <c>ValidateResult.valid</c> defines it. Each entry of <c>surfaces</c> carries its own, so a host can tell an output that stands from one that does not. <c>detail.process</c> judges every fact and keeps every error.</summary>
    public bool Valid { get; }

    /// <summary>The errors about what the marking's own output writes: an error whose category is one it writes, that names a concept of such a category, or that breaks a scheme rule whose condition or action names such a category, and an error that names no category and no concept. An error that no entry of <c>surfaces</c> reports is reported here too, so every error of the judgment stands against some output.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Non-fatal scheme-processing warnings.</summary>
    public IReadOnlyList<Warning> Warnings { get; }

    /// <summary>Each other scope whose output writes a fact of the marking, such as a record of authority, written and judged as that scope, in scheme order. For a scheme that declares <c>render.surfaces</c>, a scope's output is its surface in its default view. For a scheme that declares one format for every marking, it is the first other format whose surfaces name the scope and leave out the default scope. A category default the scheme fills there counts, as the scheme's own rendering writes it.</summary>
    public IReadOnlyList<RenderedSurface> Surfaces { get; }

    /// <summary>Each accepted rule the marking rests on, one entry for each rule, ordered by guide id and version and then by the rule's place in its guide. Empty when the scheme records no basis. What the marking itself records is the scheme's: see <c>SchemeProvenanceBasisDoc</c>.</summary>
    public IReadOnlyList<GuideBasis> Basis { get; }

    /// <summary>Direct rules contributing to the result.</summary>
    public IReadOnlyList<RuleReference> DirectRules { get; }

    /// <summary>The computed rules the decided rules activated, and which ones activated each.</summary>
    public IReadOnlyList<GuideComputedRule> ComputedRules { get; }

    /// <summary>Rules replaced by active overrides.</summary>
    public IReadOnlyList<RuleReference> OverriddenRules { get; }

    /// <summary>References into the evaluation support catalog.</summary>
    public IReadOnlyList<string> SupportIds { get; }

    /// <summary>Explanations of the combined result in scheme order.</summary>
    public IReadOnlyList<AggregateExplanation>? Explanations { get; set; }

    /// <summary>Resolved color when the scheme supplies one.</summary>
    public ConceptColor? DisplayColor { get; set; }

    /// <summary>Complete evaluation and process breakdown for the full profile.</summary>
    public GuideCompiledDetail? Detail { get; set; }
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

/// <summary>Complete evidence and compilation result for document guide evaluation.</summary>
public sealed record GuideContentEvaluation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="documentDigest">Digest of the exact evaluated document bytes.</param>
    /// <param name="nominations">Canonically ordered lexical nominations.</param>
    /// <param name="determinations">The analyst decisions applied. One naming a finding the document no longer holds is not listed, so a host prunes by comparing.</param>
    /// <param name="manualSelections">Validated qualified manual selections.</param>
    /// <param name="unresolvedFindingIds">Nomination IDs the author still has to answer: those with no decision whose unit's marking does not already cover them. A covered nomination without a decision is in none of the accepted, rejected and unresolved lists.</param>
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

    /// <summary>The analyst decisions applied. One naming a finding the document no longer holds is not listed, so a host prunes by comparing.</summary>
    public IReadOnlyList<GuideFindingDetermination> Determinations { get; }

    /// <summary>Validated qualified manual selections.</summary>
    public IReadOnlyList<ManualGuideSelection> ManualSelections { get; }

    /// <summary>Nomination IDs the author still has to answer: those with no decision whose unit's marking does not already cover them. A covered nomination without a decision is in none of the accepted, rejected and unresolved lists.</summary>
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

/// <summary>What a decision on a guide finding was, as the runtime keeps it.</summary>
public sealed record GuideDecisionRecord
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="decisionDigest">Digest of the decision and what it was decided about: <c>findingId</c>, <c>decision</c>, <c>proposalOrigin</c>, <c>guide</c>, <c>rule</c>, <c>ruleName</c>, <c>reference</c>, <c>passageText</c>, <c>passageTruncated</c>, <c>evidence</c>, <c>documentDate</c> and <c>documentDigest</c>. It does not cover the time, the person, the person's <c>reason</c> or the <c>result</c>.</param>
    /// <param name="decidedAt">When the runtime answered, as an ISO 8601 timestamp.</param>
    /// <param name="actor">The person who decided, as the host identified them. The runtime does not verify it; its own audit entry for the decision also binds the authenticated caller.</param>
    /// <param name="findingId">The finding decided on.</param>
    /// <param name="decision">The decision.</param>
    /// <param name="guide">The guide the rule belongs to.</param>
    /// <param name="rule">The rule decided on.</param>
    /// <param name="ruleName">The rule's name.</param>
    /// <param name="passageText">The passage the finding was found in, cut on a character boundary at 8 KiB: 8192 bytes of UTF-8.</param>
    /// <param name="passageTruncated">True when <c>passageText</c> was cut.</param>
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

    /// <summary>Digest of the decision and what it was decided about: <c>findingId</c>, <c>decision</c>, <c>proposalOrigin</c>, <c>guide</c>, <c>rule</c>, <c>ruleName</c>, <c>reference</c>, <c>passageText</c>, <c>passageTruncated</c>, <c>evidence</c>, <c>documentDate</c> and <c>documentDigest</c>. It does not cover the time, the person, the person's <c>reason</c> or the <c>result</c>.</summary>
    public string DecisionDigest { get; }

    /// <summary>When the runtime answered, as an ISO 8601 timestamp.</summary>
    public string DecidedAt { get; }

    /// <summary>The person who decided, as the host identified them. The runtime does not verify it; its own audit entry for the decision also binds the authenticated caller.</summary>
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

    /// <summary>True when <c>passageText</c> was cut.</summary>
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

    /// <summary>The document's date, when the request gave one: a real calendar date, as YYYY-MM-DD.</summary>
    public string? DocumentDate { get; set; }
}

/// <summary>The whole marking a decision led to.</summary>
public sealed record GuideDecisionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rendered">The marking's own text, as <c>GuideCompiledResult.rendered</c> defines it.</param>
    /// <param name="assertions">The facts the marking states.</param>
    /// <param name="surfaces">The marking's other surfaces that hold facts, as <c>GuideCompiledResult.surfaces</c> defines them.</param>
    /// <param name="basis">Each basis the marking rests on.</param>
    public GuideDecisionResult(string rendered, IReadOnlyList<AssertionReference> assertions, IReadOnlyList<RenderedSurface> surfaces, IReadOnlyList<GuideBasis> basis)
    {
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Surfaces = surfaces ?? throw new ArgumentNullException(nameof(surfaces));
        Basis = basis ?? throw new ArgumentNullException(nameof(basis));
    }

    /// <summary>The marking's own text, as <c>GuideCompiledResult.rendered</c> defines it.</summary>
    public string Rendered { get; }

    /// <summary>The facts the marking states.</summary>
    public IReadOnlyList<AssertionReference> Assertions { get; }

    /// <summary>The marking's other surfaces that hold facts, as <c>GuideCompiledResult.surfaces</c> defines them.</summary>
    public IReadOnlyList<RenderedSurface> Surfaces { get; }

    /// <summary>Each basis the marking rests on.</summary>
    public IReadOnlyList<GuideBasis> Basis { get; }

    /// <summary>Resolved color when the scheme supplies one.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>Set-semantic analyst input supplied to guide evaluation.</summary>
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

/// <summary>How long a rule's outcome lasts, as the guide states it. Exactly one member is present.</summary>
public sealed record GuideDuration
{
    /// <summary>Whole years, counted from the date of the document the rule is applied to, never from the guide's date.</summary>
    public int? Years { get; set; }

    /// <summary>A fixed date, a real calendar date as YYYY-MM-DD.</summary>
    public string? Until { get; set; }

    /// <summary>An event, in the guide's words.</summary>
    public string? Event { get; set; }
}

/// <summary>Joins assertion support to the guide fact that supplied its authority.</summary>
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

/// <summary>Records an explicit analyst decision about one lexical nomination.</summary>
public sealed record GuideFindingDetermination
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="findingId">The nominated occurrence decided on. Its identifier is the content address of the rule and the passage it was found in. It depends on the rule and the passage's words only, so it stays the same while that passage reads the same, wherever it moves, and a decision carries across revisions of the scheme and the composition. Identical passages of one rule are told apart by their order in the document. It changes, and the finding is asked about again, when the rule itself or the passage's words change. Markings in the passage do not count. The audit ignores a determination naming a finding the document does not hold; the decision route refuses a decision on one with <c>unknown-finding</c>.</param>
    /// <param name="decision">Analyst decision for the nominated occurrence.</param>
    public GuideFindingDetermination(string findingId, GuideFindingDecision decision)
    {
        FindingId = findingId ?? throw new ArgumentNullException(nameof(findingId));
        Decision = decision;
    }

    /// <summary>The nominated occurrence decided on. Its identifier is the content address of the rule and the passage it was found in. It depends on the rule and the passage's words only, so it stays the same while that passage reads the same, wherever it moves, and a decision carries across revisions of the scheme and the composition. Identical passages of one rule are told apart by their order in the document. It changes, and the finding is asked about again, when the rule itself or the passage's words change. Markings in the passage do not count. The audit ignores a determination naming a finding the document does not hold; the decision route refuses a decision on one with <c>unknown-finding</c>.</summary>
    public string FindingId { get; }

    /// <summary>Analyst decision for the nominated occurrence.</summary>
    public GuideFindingDecision Decision { get; }

    /// <summary>Optional note from the analyst on the decision. It may run to several lines. The runtime refuses a reason that contains a control character other than a line break or a tab, with 400 <c>INVALID_INPUT</c> and <c>detail.reason</c> set to <c>invalid-reason</c>. It sets no limit on its length beyond the deployment's request body limit.</summary>
    public string? Reason { get; set; }

    /// <summary>Optional provenance for how the decision proposal was drafted.</summary>
    public DecisionProposalOrigin? ProposalOrigin { get; set; }
}

/// <summary>Evidence-preserving lexical nomination requiring analyst review.</summary>
public sealed record GuideNomination
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="findingId">Deterministic identity of this finding: the content address of the rule and the passage it was found in. It depends on the rule and the passage's words only, so it stays the same while that passage reads the same, wherever it moves, and a decision carries across revisions of the scheme and the composition. Identical passages of one rule are told apart by their order in the document. It changes, and the finding is asked about again, when the rule itself or the passage's words change. Markings in the passage do not count.</param>
    /// <param name="origin">Nomination source; lexical evidence is never authoritative itself.</param>
    /// <param name="rule">Qualified rule nominated by the evidence.</param>
    /// <param name="ruleName">The rule's name.</param>
    /// <param name="passage">The passage the evidence was found in: what the author is asked about.</param>
    /// <param name="evidence">Evidence occurrences supporting the nomination.</param>
    /// <param name="proposedAssertions">Assertions the rule would propose if accepted.</param>
    /// <param name="proposedRendered">What the rule's outcome reads as in the scheme, for display. A rule that states a marking shows it as stated. Facts the rule names are written as a marking's own text is, as <c>GuideCompiledResult.rendered</c> describes.</param>
    /// <param name="unitId">The id of the unit the finding is about: the part or unmarked span that holds all of its evidence, else <c>document</c>. A nomination whose evidence spans more than one unit belongs to <c>document</c>.</param>
    /// <param name="covered">Whether the authored marking of the finding's unit already meets what its rule calls for there. A covered finding is not a question; accepting it cites the rule.</param>
    public GuideNomination(string findingId, string origin, RuleReference rule, string ruleName, DocumentPassage passage, IReadOnlyList<ContentEvidenceSpan> evidence, IReadOnlyList<AssertionReference> proposedAssertions, string proposedRendered, string unitId, bool covered)
    {
        FindingId = findingId ?? throw new ArgumentNullException(nameof(findingId));
        Origin = origin ?? throw new ArgumentNullException(nameof(origin));
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        RuleName = ruleName ?? throw new ArgumentNullException(nameof(ruleName));
        Passage = passage ?? throw new ArgumentNullException(nameof(passage));
        Evidence = evidence ?? throw new ArgumentNullException(nameof(evidence));
        ProposedAssertions = proposedAssertions ?? throw new ArgumentNullException(nameof(proposedAssertions));
        ProposedRendered = proposedRendered ?? throw new ArgumentNullException(nameof(proposedRendered));
        UnitId = unitId ?? throw new ArgumentNullException(nameof(unitId));
        Covered = covered;
    }

    /// <summary>Deterministic identity of this finding: the content address of the rule and the passage it was found in. It depends on the rule and the passage's words only, so it stays the same while that passage reads the same, wherever it moves, and a decision carries across revisions of the scheme and the composition. Identical passages of one rule are told apart by their order in the document. It changes, and the finding is asked about again, when the rule itself or the passage's words change. Markings in the passage do not count.</summary>
    public string FindingId { get; }

    /// <summary>Nomination source; lexical evidence is never authoritative itself.</summary>
    public string Origin { get; }

    /// <summary>Qualified rule nominated by the evidence.</summary>
    public RuleReference Rule { get; }

    /// <summary>The rule's name.</summary>
    public string RuleName { get; }

    /// <summary>The passage the evidence was found in: what the author is asked about.</summary>
    public DocumentPassage Passage { get; }

    /// <summary>Evidence occurrences supporting the nomination.</summary>
    public IReadOnlyList<ContentEvidenceSpan> Evidence { get; }

    /// <summary>Assertions the rule would propose if accepted.</summary>
    public IReadOnlyList<AssertionReference> ProposedAssertions { get; }

    /// <summary>What the rule's outcome reads as in the scheme, for display. A rule that states a marking shows it as stated. Facts the rule names are written as a marking's own text is, as <c>GuideCompiledResult.rendered</c> describes.</summary>
    public string ProposedRendered { get; }

    /// <summary>The id of the unit the finding is about: the part or unmarked span that holds all of its evidence, else <c>document</c>. A nomination whose evidence spans more than one unit belongs to <c>document</c>.</summary>
    public string UnitId { get; }

    /// <summary>Whether the authored marking of the finding's unit already meets what its rule calls for there. A covered finding is not a question; accepting it cites the rule.</summary>
    public bool Covered { get; }

    /// <summary>The rule's reference in its guide, such as an item number.</summary>
    public string? Reference { get; set; }

    /// <summary>The rule's text, as written.</summary>
    public string? Description { get; set; }

    /// <summary>The rule's remarks, as written.</summary>
    public string? Rationale { get; set; }

    /// <summary>How long the rule's outcome lasts, as the guide states it.</summary>
    public GuideDuration? Duration { get; set; }

    /// <summary>Color of the proposed marking when the scheme supplies one.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>A rule in a marking guide as a client sees it: what the rule covers and what it contributes to the marking when active.</summary>
public sealed record GuideRule
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rule">Identity of the rule in the guide or layer that supplied it.</param>
    /// <param name="name">Human-readable display name.</param>
    /// <param name="outcome">What this rule contributes when active. At least one of rendered or concepts must be set.</param>
    public GuideRule(RuleReference rule, string name, GuideRuleOutcome outcome)
    {
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Outcome = outcome ?? throw new ArgumentNullException(nameof(outcome));
    }

    /// <summary>Identity of the rule in the guide or layer that supplied it.</summary>
    public RuleReference Rule { get; }

    /// <summary>Human-readable display name.</summary>
    public string Name { get; }

    /// <summary>What this rule contributes when active. At least one of rendered or concepts must be set.</summary>
    public GuideRuleOutcome Outcome { get; }

    /// <summary>The rule's own reference in its guide, such as an item number. Shown with the guide's name when the rule may apply.</summary>
    public string? Reference { get; set; }

    /// <summary>Description of the data element this rule covers.</summary>
    public string? Description { get; set; }

    /// <summary>Guide category ID for grouping in the UI.</summary>
    public string? Category { get; set; }

    /// <summary>Explanation of why this outcome applies.</summary>
    public string? Rationale { get; set; }

    /// <summary>How long the rule's outcome lasts, as the guide states it.</summary>
    public GuideDuration? Duration { get; set; }

    /// <summary>Qualified rules whose outcomes this rule replaces when active.</summary>
    public IReadOnlyList<RuleReference>? Overrides { get; set; }
}

/// <summary>A related guide rule with its display name and qualified identity.</summary>
public sealed record GuideRuleLink
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rule">Rule identified in the same guide.</param>
    /// <param name="name">Resolved display name.</param>
    public GuideRuleLink(RuleReference rule, string name)
    {
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    /// <summary>Rule identified in the same guide.</summary>
    public RuleReference Rule { get; }

    /// <summary>Resolved display name.</summary>
    public string Name { get; }
}

/// <summary>The marking or resolved facts a guide rule contributes when active.</summary>
public sealed record GuideRuleOutcome
{
    /// <summary>Marking text supplied by the rule, when the rule states text.</summary>
    public string? Rendered { get; set; }

    /// <summary>Display color of the marking when the target scheme supplies one.</summary>
    public ConceptColor? DisplayColor { get; set; }

    /// <summary>Direct facts with their categories resolved in the target scheme.</summary>
    public IReadOnlyList<AssertionReference>? Concepts { get; set; }
}

/// <summary>Item row rendered by the Guidebook / GuideChecklist (one per rule in a guide).</summary>
public sealed record GuideRuleView
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rule">Identity of the rule in the guide or layer that supplied it. A selection pairs its ruleId with the enclosing guide's id.</param>
    /// <param name="name">The rule's display name.</param>
    /// <param name="outcomeText">The rule's outcome for display: its rendered marking, or its concept ids listed in order when it has none. Empty when the outcome carries neither.</param>
    /// <param name="isComputed">True when the rule has a <c>when</c> condition and is activated by it.</param>
    /// <param name="matcherLabels">Labels the author supplied for the rule's top-level match entries, in declaration order. Skip entries with no label. Empty when none have a label.</param>
    /// <param name="dependsOn">Rules this compound rule references, in display order.</param>
    /// <param name="overrides">Rules this compound rule overrides when it fires.</param>
    public GuideRuleView(RuleReference rule, string name, string outcomeText, bool isComputed, IReadOnlyList<string> matcherLabels, IReadOnlyList<GuideRuleLink> dependsOn, IReadOnlyList<GuideRuleLink> overrides)
    {
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        OutcomeText = outcomeText ?? throw new ArgumentNullException(nameof(outcomeText));
        IsComputed = isComputed;
        MatcherLabels = matcherLabels ?? throw new ArgumentNullException(nameof(matcherLabels));
        DependsOn = dependsOn ?? throw new ArgumentNullException(nameof(dependsOn));
        Overrides = overrides ?? throw new ArgumentNullException(nameof(overrides));
    }

    /// <summary>Identity of the rule in the guide or layer that supplied it. A selection pairs its ruleId with the enclosing guide's id.</summary>
    public RuleReference Rule { get; }

    /// <summary>The rule's display name.</summary>
    public string Name { get; }

    /// <summary>The rule's outcome for display: its rendered marking, or its concept ids listed in order when it has none. Empty when the outcome carries neither.</summary>
    public string OutcomeText { get; }

    /// <summary>True when the rule has a <c>when</c> condition and is activated by it.</summary>
    public bool IsComputed { get; }

    /// <summary>Labels the author supplied for the rule's top-level match entries, in declaration order. Skip entries with no label. Empty when none have a label.</summary>
    public IReadOnlyList<string> MatcherLabels { get; }

    /// <summary>Rules this compound rule references, in display order.</summary>
    public IReadOnlyList<GuideRuleLink> DependsOn { get; }

    /// <summary>Rules this compound rule overrides when it fires.</summary>
    public IReadOnlyList<GuideRuleLink> Overrides { get; }

    /// <summary>The rule's own reference in its guide, such as an item number.</summary>
    public string? Reference { get; set; }

    /// <summary>The rule's description, when it declares one.</summary>
    public string? Description { get; set; }

    /// <summary>Optional rationale text from the rule definition.</summary>
    public string? Rationale { get; set; }

    /// <summary>How long the rule's outcome lasts, as the guide states it.</summary>
    public GuideDuration? Duration { get; set; }
}

/// <summary>A guide rule matched by text scanning, with every span where the rule's keywords or matchers fired. Returned by the engine's <c>scanGuides</c> and the standalone <c>scanTextForRules</c> / <c>scanMultipleGuides</c> helpers.</summary>
public sealed record GuideScanResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rule">Identity of the rule in the guide or layer that supplied it.</param>
    /// <param name="name">Human-readable display name.</param>
    /// <param name="outcome">What this rule contributes when active. At least one of rendered or concepts must be set.</param>
    /// <param name="guideId">The guide to name in a selection built from this hit. A rule may originate in a layer, so the guide id can differ from <c>rule.artifact.id</c>.</param>
    /// <param name="matchedKeywords">Matched keywords and author-supplied labels, once each, in first-match order.</param>
    /// <param name="spans">Every place in the text where the rule fired, in the order found.</param>
    public GuideScanResult(RuleReference rule, string name, GuideRuleOutcome outcome, string guideId, IReadOnlyList<string> matchedKeywords, IReadOnlyList<GuideScanSpan> spans)
    {
        Rule = rule ?? throw new ArgumentNullException(nameof(rule));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Outcome = outcome ?? throw new ArgumentNullException(nameof(outcome));
        GuideId = guideId ?? throw new ArgumentNullException(nameof(guideId));
        MatchedKeywords = matchedKeywords ?? throw new ArgumentNullException(nameof(matchedKeywords));
        Spans = spans ?? throw new ArgumentNullException(nameof(spans));
    }

    /// <summary>Identity of the rule in the guide or layer that supplied it.</summary>
    public RuleReference Rule { get; }

    /// <summary>Human-readable display name.</summary>
    public string Name { get; }

    /// <summary>What this rule contributes when active. At least one of rendered or concepts must be set.</summary>
    public GuideRuleOutcome Outcome { get; }

    /// <summary>The guide to name in a selection built from this hit. A rule may originate in a layer, so the guide id can differ from <c>rule.artifact.id</c>.</summary>
    public string GuideId { get; }

    /// <summary>Matched keywords and author-supplied labels, once each, in first-match order.</summary>
    public IReadOnlyList<string> MatchedKeywords { get; }

    /// <summary>Every place in the text where the rule fired, in the order found.</summary>
    public IReadOnlyList<GuideScanSpan> Spans { get; }

    /// <summary>The rule's own reference in its guide, such as an item number. Shown with the guide's name when the rule may apply.</summary>
    public string? Reference { get; set; }

    /// <summary>Description of the data element this rule covers.</summary>
    public string? Description { get; set; }

    /// <summary>Guide category ID for grouping in the UI.</summary>
    public string? Category { get; set; }

    /// <summary>Explanation of why this outcome applies.</summary>
    public string? Rationale { get; set; }

    /// <summary>How long the rule's outcome lasts, as the guide states it.</summary>
    public GuideDuration? Duration { get; set; }

    /// <summary>Qualified rules whose outcomes this rule replaces when active.</summary>
    public IReadOnlyList<RuleReference>? Overrides { get; set; }
}

/// <summary>One match in the exact document text supplied to a guide scan.</summary>
public sealed record GuideScanSpan
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="span">Half-open range in UTF-8 bytes of the scanned text.</param>
    public GuideScanSpan(TextSpan span)
    {
        Span = span ?? throw new ArgumentNullException(nameof(span));
    }

    /// <summary>Half-open range in UTF-8 bytes of the scanned text.</summary>
    public TextSpan Span { get; }

    /// <summary>Matched keyword or author-supplied label. Omitted for a match with no display label. The span itself identifies the matching source text.</summary>
    public string? Label { get; set; }
}

/// <summary>The rules a caller selected within one guide. A guide may appear once in a request. An empty list explicitly evaluates that guide with no selected rules. The same rule id in another guide names a different rule.</summary>
public sealed record GuideSelection
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="guideId">The guide to evaluate in this Context.</param>
    /// <param name="ruleIds">Selected rule ids local to this guide.</param>
    public GuideSelection(string guideId, IReadOnlyList<string> ruleIds)
    {
        GuideId = guideId ?? throw new ArgumentNullException(nameof(guideId));
        RuleIds = ruleIds ?? throw new ArgumentNullException(nameof(ruleIds));
    }

    /// <summary>The guide to evaluate in this Context.</summary>
    public string GuideId { get; }

    /// <summary>Selected rule ids local to this guide.</summary>
    public IReadOnlyList<string> RuleIds { get; }
}

/// <summary>Render-ready Guidebook tree for a guide: its rules grouped under the guide's categories, with every compound rule in one <c>_compound</c> category at the end.</summary>
public sealed record GuideStructuralView
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">The guide id.</param>
    /// <param name="name">The guide's display name.</param>
    /// <param name="description">The guide's description. Empty when the guide declares none.</param>
    /// <param name="categories">The guide's categories in declared order, each with its checkable rules, followed by the <c>_compound</c> category that holds every rule with a <c>when</c> condition. A category with no rules is left out.</param>
    /// <param name="uncategorized">Checkable rules that name no category, or a category the guide does not declare.</param>
    public GuideStructuralView(string id, string name, string description, IReadOnlyList<GuideViewCategory> categories, IReadOnlyList<GuideRuleView> uncategorized)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Categories = categories ?? throw new ArgumentNullException(nameof(categories));
        Uncategorized = uncategorized ?? throw new ArgumentNullException(nameof(uncategorized));
    }

    /// <summary>The guide id.</summary>
    public string Id { get; }

    /// <summary>The guide's display name.</summary>
    public string Name { get; }

    /// <summary>The guide's description. Empty when the guide declares none.</summary>
    public string Description { get; }

    /// <summary>The guide's categories in declared order, each with its checkable rules, followed by the <c>_compound</c> category that holds every rule with a <c>when</c> condition. A category with no rules is left out.</summary>
    public IReadOnlyList<GuideViewCategory> Categories { get; }

    /// <summary>Checkable rules that name no category, or a category the guide does not declare.</summary>
    public IReadOnlyList<GuideRuleView> Uncategorized { get; }

    /// <summary>The guide document's own overall marking, exactly as its <c>guide.marking</c> writes it. Display only: never interpreted. Absent when the document declares none.</summary>
    public string? Marking { get; set; }

    /// <summary>Display-term overrides the guide declares, unresolved.</summary>
    public IReadOnlyDictionary<string, Term>? Vocabulary { get; set; }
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

    /// <summary>The date the guide was issued or last reviewed, a real calendar date as YYYY-MM-DD.</summary>
    public string? Issued { get; set; }

    /// <summary>Whom to ask about the guide. Shown only: nothing is ever sent to it.</summary>
    public string? Contact { get; set; }

    /// <summary>The guide's display words, such as what it calls a rule.</summary>
    public IReadOnlyDictionary<string, Term>? Vocabulary { get; set; }
}

/// <summary>Marking contributed by all active guide rules targeting one scheme.</summary>
public sealed record GuideTargetResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="scheme">The exact scheme that combined the contributions.</param>
    /// <param name="effectiveMarkings">Nonempty markings contributed to this scheme by rules that survived overrides. Preserve evaluation order and repeated contributions.</param>
    /// <param name="rendered">The marking rendered by this scheme, possibly empty.</param>
    public GuideTargetResult(ArtifactReference scheme, IReadOnlyList<string> effectiveMarkings, string rendered)
    {
        Scheme = scheme ?? throw new ArgumentNullException(nameof(scheme));
        EffectiveMarkings = effectiveMarkings ?? throw new ArgumentNullException(nameof(effectiveMarkings));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
    }

    /// <summary>The exact scheme that combined the contributions.</summary>
    public ArtifactReference Scheme { get; }

    /// <summary>Nonempty markings contributed to this scheme by rules that survived overrides. Preserve evaluation order and repeated contributions.</summary>
    public IReadOnlyList<string> EffectiveMarkings { get; }

    /// <summary>The marking rendered by this scheme, possibly empty.</summary>
    public string Rendered { get; }

    /// <summary>Resolved color when the scheme supplies one.</summary>
    public ConceptColor? DisplayColor { get; set; }

    /// <summary>Explanations of this scheme's combined marking. A compiled result carries its explanations directly.</summary>
    public IReadOnlyList<AggregateExplanation>? Explanations { get; set; }
}

/// <summary>Coverage of one unit against determined and projected requirements. Each report compares the authored marking with the facts the compiled marking's own output writes, as <c>GuideCompiledResult.rendered</c> describes, and its <c>rendered</c> is that compiled marking's own text. A category default the scheme fills is no part of what the compiled marking requires. With no authored marking, every other such fact is missing, whether or not the compiled marking stands on its own, and the unit is covered only when there are none. Either way <c>missingLabels</c> are spelled as the output writes them, and each fact in <c>missing</c> carries the source the compiled marking gives it: <c>guide</c> for what the guidance states.</summary>
public sealed record GuideUnitCoverage
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="unitId">Identifier of the evaluated document unit.</param>
    /// <param name="determinedCoverage">Coverage against currently accepted/manual facts.</param>
    /// <param name="projectedCoverage">Advisory coverage assuming unresolved nominations are accepted.</param>
    public GuideUnitCoverage(string unitId, CheckCoverageResult? determinedCoverage, CheckCoverageResult? projectedCoverage)
    {
        UnitId = unitId ?? throw new ArgumentNullException(nameof(unitId));
        DeterminedCoverage = determinedCoverage;
        ProjectedCoverage = projectedCoverage;
    }

    /// <summary>Identifier of the evaluated document unit.</summary>
    public string UnitId { get; }

    /// <summary>Coverage against currently accepted/manual facts.</summary>
    public CheckCoverageResult? DeterminedCoverage { get; }

    /// <summary>Advisory coverage assuming unresolved nominations are accepted.</summary>
    public CheckCoverageResult? ProjectedCoverage { get; }
}

/// <summary>Determined and projected compilation for one document unit.</summary>
public sealed record GuideUnitEvaluation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive byte offset.</param>
    /// <param name="end">Zero-based exclusive byte offset.</param>
    /// <param name="unitId">Opaque document unit identifier.</param>
    /// <param name="determined">Compilation over accepted findings and manual selections.</param>
    /// <param name="projected">Advisory compilation additionally assuming unresolved nominations.</param>
    public GuideUnitEvaluation(int start, int end, string unitId, GuideCompiledResult? determined, GuideCompiledResult? projected)
    {
        Start = start;
        End = end;
        UnitId = unitId ?? throw new ArgumentNullException(nameof(unitId));
        Determined = determined;
        Projected = projected;
    }

    /// <summary>Zero-based inclusive byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive byte offset.</summary>
    public int End { get; }

    /// <summary>Opaque document unit identifier.</summary>
    public string UnitId { get; }

    /// <summary>Compilation over accepted findings and manual selections.</summary>
    public GuideCompiledResult? Determined { get; }

    /// <summary>Advisory compilation additionally assuming unresolved nominations.</summary>
    public GuideCompiledResult? Projected { get; }
}

/// <summary>Response body for GET /v1/health</summary>
public sealed record Health
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">Always <c>"ok"</c> while the server is running.</param>
    /// <param name="engineVersion">Engine package version exposed to clients.</param>
    /// <param name="openapiVersion">OpenAPI spec version from info.version in openapi.yaml. SDKs compare this against their vendored spec.</param>
    /// <param name="abiVersion">Version of the wire interface this server speaks, fixed at <c>v1</c>. A client can compare it against the version it was built for before making calls.</param>
    public Health(string status, string engineVersion, string openapiVersion, string abiVersion)
    {
        Status = status ?? throw new ArgumentNullException(nameof(status));
        EngineVersion = engineVersion ?? throw new ArgumentNullException(nameof(engineVersion));
        OpenapiVersion = openapiVersion ?? throw new ArgumentNullException(nameof(openapiVersion));
        AbiVersion = abiVersion ?? throw new ArgumentNullException(nameof(abiVersion));
    }

    /// <summary>Always <c>"ok"</c> while the server is running.</summary>
    public string Status { get; }

    /// <summary>Engine package version exposed to clients.</summary>
    public string EngineVersion { get; }

    /// <summary>OpenAPI spec version from info.version in openapi.yaml. SDKs compare this against their vendored spec.</summary>
    public string OpenapiVersion { get; }

    /// <summary>Version of the wire interface this server speaks, fixed at <c>v1</c>. A client can compare it against the version it was built for before making calls.</summary>
    public string AbiVersion { get; }
}

/// <summary>One span of the input, by offset and text.</summary>
public sealed record InputSpan
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="span">UTF-8 byte range in the submitted marking. In a scan use the matched <c>marking</c> including its wrapper. In an audit use the part's <c>marking</c> or the report's combined <c>whole</c>.</param>
    /// <param name="text">The text at that span.</param>
    public InputSpan(TextSpan span, string text)
    {
        Span = span ?? throw new ArgumentNullException(nameof(span));
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

    /// <summary>UTF-8 byte range in the submitted marking. In a scan use the matched <c>marking</c> including its wrapper. In an audit use the part's <c>marking</c> or the report's combined <c>whole</c>.</summary>
    public TextSpan Span { get; }

    /// <summary>The text at that span.</summary>
    public string Text { get; }
}

/// <summary>A named shortcut marking, name only: the marking it stands for stays server-side and is expanded by <c>applyPreset</c>.</summary>
public sealed record LabelPresetView
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Preset id, which <c>applyPreset</c> takes.</param>
    /// <param name="label">Display label for the preset.</param>
    public LabelPresetView(string id, string label)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Label = label ?? throw new ArgumentNullException(nameof(label));
    }

    /// <summary>Preset id, which <c>applyPreset</c> takes.</summary>
    public string Id { get; }

    /// <summary>Display label for the preset.</summary>
    public string Label { get; }

    /// <summary>Longer explanation of when to use the preset.</summary>
    public string? Description { get; set; }

    /// <summary>Id of the scope the preset belongs to. A preset without one belongs to the scheme's <c>defaultScope</c>.</summary>
    public string? Scope { get; set; }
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

/// <summary>Input for an analyst-selected rule that lexical scanning missed.</summary>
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

/// <summary>Other markings in the same document. The request's role describes the marking under judgment. A scheme without parts refuses these relationships.</summary>
public sealed record MarkingDocument
{
    /// <summary>The containing whole of a part. Supplied assertions take precedence over its text because the rendered view may omit facts.</summary>
    public MarkingInput? Whole { get; set; }

    /// <summary>Parts to read and compare against the whole being judged. An empty array requests document judgment with no parts. Omit the field to judge a standalone whole.</summary>
    public IReadOnlyList<string>? Parts { get; set; }
}

/// <summary>One marking supplied as text, assertions or both. Supply at least one source. Each operation specifies whether its text and facts may coexist. A containing whole uses the assertions as its complete state whenever supplied, even when the text shows just one scope.</summary>
public sealed record MarkingInput
{
    /// <summary>Text of the marking as written.</summary>
    public string? Marking { get; set; }

    /// <summary>Facts of the marking, with their values and provenance.</summary>
    public IReadOnlyList<Assertion>? Assertions { get; set; }
}

/// <summary>How an audit judged one authored marking, whole or part.</summary>
public sealed record MarkingValidation
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="assertions">The facts the marking states, settled and listed in print order as a validate result's <c>assertions</c> are, in the role the marking has in this document.</param>
    /// <param name="recognition">UTF-8 byte positions within <c>DocumentPartAssessment.marking</c> including its wrapper, or within <c>DocumentAuditReport.whole</c> for a whole. The combined whole may join separate surfaces at different document positions.</param>
    /// <param name="valid">Whether the marking stands once settled, as <c>ValidateResult.valid</c>.</param>
    /// <param name="inputWasValid">Whether the marking needed no change as written, as <c>ValidateResult.inputWasValid</c>.</param>
    /// <param name="errors">What the scheme's rules find wrong with the settled marking.</param>
    /// <param name="proposedFixes">The proven fixes for the marking's errors, each clearing the errors it names by id in this judgment's <c>errors</c>, as in <c>ProcessResult.proposedFixes</c>.</param>
    /// <param name="appliedFixes">Every change the engine made while settling the marking, as <c>ValidateResult.appliedFixes</c>. Empty when it made none, so a false <c>inputWasValid</c> is always explained here or in <c>errors</c>.</param>
    /// <param name="rendered">The settled marking, written as validate writes it when the request names no output: in the scheme's default format, or for a scheme that declares <c>render.surfaces</c>, in the defaults for the role the marking has in this document that the rule the scheme's <c>render.surfaces</c> states for an unnamed output selects.</param>
    public MarkingValidation(IReadOnlyList<Assertion> assertions, RecognitionResult recognition, bool valid, bool inputWasValid, IReadOnlyList<ValidationError> errors, IReadOnlyList<Fix> proposedFixes, IReadOnlyList<Change> appliedFixes, string rendered)
    {
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Recognition = recognition ?? throw new ArgumentNullException(nameof(recognition));
        Valid = valid;
        InputWasValid = inputWasValid;
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
        ProposedFixes = proposedFixes ?? throw new ArgumentNullException(nameof(proposedFixes));
        AppliedFixes = appliedFixes ?? throw new ArgumentNullException(nameof(appliedFixes));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
    }

    /// <summary>The facts the marking states, settled and listed in print order as a validate result's <c>assertions</c> are, in the role the marking has in this document.</summary>
    public IReadOnlyList<Assertion> Assertions { get; }

    /// <summary>UTF-8 byte positions within <c>DocumentPartAssessment.marking</c> including its wrapper, or within <c>DocumentAuditReport.whole</c> for a whole. The combined whole may join separate surfaces at different document positions.</summary>
    public RecognitionResult Recognition { get; }

    /// <summary>Whether the marking stands once settled, as <c>ValidateResult.valid</c>.</summary>
    public bool Valid { get; }

    /// <summary>Whether the marking needed no change as written, as <c>ValidateResult.inputWasValid</c>.</summary>
    public bool InputWasValid { get; }

    /// <summary>What the scheme's rules find wrong with the settled marking.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>The proven fixes for the marking's errors, each clearing the errors it names by id in this judgment's <c>errors</c>, as in <c>ProcessResult.proposedFixes</c>.</summary>
    public IReadOnlyList<Fix> ProposedFixes { get; }

    /// <summary>Every change the engine made while settling the marking, as <c>ValidateResult.appliedFixes</c>. Empty when it made none, so a false <c>inputWasValid</c> is always explained here or in <c>errors</c>.</summary>
    public IReadOnlyList<Change> AppliedFixes { get; }

    /// <summary>The settled marking, written as validate writes it when the request names no output: in the scheme's default format, or for a scheme that declares <c>render.surfaces</c>, in the defaults for the role the marking has in this document that the rule the scheme's <c>render.surfaces</c> states for an unnamed output selects.</summary>
    public string Rendered { get; }

    /// <summary>Portable scheme-derived display color for the settled marking. Embedding hosts may override this presentation default.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>A notice that applies to this marking. The scheme declares it on a concept. Processing, validation, aggregation and <c>collectNotices</c> return the notices that apply to the settled assertions. Show the full text of each required notice before accepting the marking.</summary>
public sealed record Notice
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="conceptId">The concept the notice is attached to.</param>
    /// <param name="conceptName">The concept's display name, for showing beside the notice.</param>
    /// <param name="type">What kind of notice this is.</param>
    /// <param name="text">The notice text the marking requires.</param>
    /// <param name="required">Whether the notice must be shown. A host surfaces a required notice before the marking is accepted.</param>
    public Notice(string conceptId, string conceptName, ConceptNoticeType type, string text, bool required)
    {
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
        ConceptName = conceptName ?? throw new ArgumentNullException(nameof(conceptName));
        Type = type;
        Text = text ?? throw new ArgumentNullException(nameof(text));
        Required = required;
    }

    /// <summary>The concept the notice is attached to.</summary>
    public string ConceptId { get; }

    /// <summary>The concept's display name, for showing beside the notice.</summary>
    public string ConceptName { get; }

    /// <summary>What kind of notice this is.</summary>
    public ConceptNoticeType Type { get; }

    /// <summary>The notice text the marking requires.</summary>
    public string Text { get; }

    /// <summary>Whether the notice must be shown. A host surfaces a required notice before the marking is accepted.</summary>
    public bool Required { get; }

    /// <summary>Registered notice types by view. For structured output, use the value registered for the selected view. Absent when the notice has no registration.</summary>
    public IReadOnlyDictionary<string, string>? Views { get; set; }
}

/// <summary>A shortcut the caller applies by passing <c>presetId</c> to <c>applyPreset</c>.</summary>
public sealed record PresetSuggestion : Suggestion
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">A named label preset.</param>
    /// <param name="presetId">The id assigned by the scheme.</param>
    /// <param name="label">The preset marking as displayed in the picker.</param>
    /// <param name="name">Human-readable preset name.</param>
    /// <param name="description">Supplementary text for the picker.</param>
    /// <param name="group">Display label of the group in which the shortcut appears.</param>
    public PresetSuggestion(string kind, string presetId, string label, string name, string description, string group)
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        PresetId = presetId ?? throw new ArgumentNullException(nameof(presetId));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Group = group ?? throw new ArgumentNullException(nameof(group));
    }

    /// <summary>A named label preset.</summary>
    public string Kind { get; }

    /// <summary>The id assigned by the scheme.</summary>
    public string PresetId { get; }

    /// <summary>The preset marking as displayed in the picker.</summary>
    public string Label { get; }

    /// <summary>Human-readable preset name.</summary>
    public string Name { get; }

    /// <summary>Supplementary text for the picker.</summary>
    public string Description { get; }

    /// <summary>Display label of the group in which the shortcut appears.</summary>
    public string Group { get; }

    /// <summary>Resolved color of the preset marking, when available.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>What process answers: everything validate answers, plus what an author needs to correct and finish the marking.</summary>
public sealed record ProcessResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="assertions">The facts the marking states, as the engine settled them.</param>
    /// <param name="valid">True when the marking stands once the engine has settled it: read, repaired, completed by what the scheme's rules imply, and judged with no error left.</param>
    /// <param name="inputWasValid">True when the text or facts as given needed no change to stand.</param>
    /// <param name="errors">What the scheme's rules find wrong with the settled marking. Any entry makes <c>valid</c> false.</param>
    /// <param name="warnings">Advisories that do not affect <c>valid</c>, such as a deprecated concept.</param>
    /// <param name="appliedFixes">Every change the engine actually made while settling the marking: a departure from canonical spelling or order that recognition read through, a repair, a fact a rule required, a handed-in fact settling removed, or text read in the other role from the one the request names. A removed fact is named with the reason it was removed, including a fact handed in with a derived source label that the run does not derive again. A requirement that conflicts with an existing concept is not added and appears in errors and proposed fixes, with no applied change. Repair never removes an author-stated concept. These are the reasons a marking can be <c>valid</c> while <c>inputWasValid</c> is false.</param>
    /// <param name="rendered">The settled marking, in one string.</param>
    /// <param name="assessment">The assessment of <c>rendered</c>: what it wrote of these facts, what it left out, what collapsed into an equivalent, and what it could not write at all. When <c>rendered</c> carries more than one surface, this is the combined assessment <c>RenderResult</c> describes. Read it before treating <c>rendered</c> as a transport.</param>
    /// <param name="notices">The notices the scheme attaches to the concepts in <c>assertions</c>, collected the same way the notices operation collects them. Always present, empty when the marking carries none, so a consumer can read the field without checking that it exists.</param>
    /// <param name="proposedFixes">The proven fixes for the resulting value's errors, computed from that value after applied changes. Each is a whole marking the engine has read back before offering it, clears the errors it names in <c>resolves</c>, and brings no error the value did not already have. Fixes that make the value valid come first. Empty when the marking is valid, or when no change the engine could prove clears an error.</param>
    /// <param name="renders">The outputs the request named in <c>outputs</c>, one entry each, keyed by output address. Empty when the request named none.</param>
    public ProcessResult(IReadOnlyList<Assertion> assertions, bool valid, bool inputWasValid, IReadOnlyList<ValidationError> errors, IReadOnlyList<Warning> warnings, IReadOnlyList<Change> appliedFixes, string rendered, RenderAssessment assessment, IReadOnlyList<Notice> notices, IReadOnlyList<Fix> proposedFixes, IReadOnlyDictionary<string, RenderResult> renders)
    {
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Valid = valid;
        InputWasValid = inputWasValid;
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
        Warnings = warnings ?? throw new ArgumentNullException(nameof(warnings));
        AppliedFixes = appliedFixes ?? throw new ArgumentNullException(nameof(appliedFixes));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Assessment = assessment ?? throw new ArgumentNullException(nameof(assessment));
        Notices = notices ?? throw new ArgumentNullException(nameof(notices));
        ProposedFixes = proposedFixes ?? throw new ArgumentNullException(nameof(proposedFixes));
        Renders = renders ?? throw new ArgumentNullException(nameof(renders));
    }

    /// <summary>The facts the marking states, as the engine settled them.</summary>
    public IReadOnlyList<Assertion> Assertions { get; }

    /// <summary>True when the marking stands once the engine has settled it: read, repaired, completed by what the scheme's rules imply, and judged with no error left.</summary>
    public bool Valid { get; }

    /// <summary>True when the text or facts as given needed no change to stand.</summary>
    public bool InputWasValid { get; }

    /// <summary>What the scheme's rules find wrong with the settled marking. Any entry makes <c>valid</c> false.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Advisories that do not affect <c>valid</c>, such as a deprecated concept.</summary>
    public IReadOnlyList<Warning> Warnings { get; }

    /// <summary>Every change the engine actually made while settling the marking: a departure from canonical spelling or order that recognition read through, a repair, a fact a rule required, a handed-in fact settling removed, or text read in the other role from the one the request names. A removed fact is named with the reason it was removed, including a fact handed in with a derived source label that the run does not derive again. A requirement that conflicts with an existing concept is not added and appears in errors and proposed fixes, with no applied change. Repair never removes an author-stated concept. These are the reasons a marking can be <c>valid</c> while <c>inputWasValid</c> is false.</summary>
    public IReadOnlyList<Change> AppliedFixes { get; }

    /// <summary>The settled marking, in one string.</summary>
    public string Rendered { get; }

    /// <summary>The assessment of <c>rendered</c>: what it wrote of these facts, what it left out, what collapsed into an equivalent, and what it could not write at all. When <c>rendered</c> carries more than one surface, this is the combined assessment <c>RenderResult</c> describes. Read it before treating <c>rendered</c> as a transport.</summary>
    public RenderAssessment Assessment { get; }

    /// <summary>The notices the scheme attaches to the concepts in <c>assertions</c>, collected the same way the notices operation collects them. Always present, empty when the marking carries none, so a consumer can read the field without checking that it exists.</summary>
    public IReadOnlyList<Notice> Notices { get; }

    /// <summary>The proven fixes for the resulting value's errors, computed from that value after applied changes. Each is a whole marking the engine has read back before offering it, clears the errors it names in <c>resolves</c>, and brings no error the value did not already have. Fixes that make the value valid come first. Empty when the marking is valid, or when no change the engine could prove clears an error.</summary>
    public IReadOnlyList<Fix> ProposedFixes { get; }

    /// <summary>The outputs the request named in <c>outputs</c>, one entry each, keyed by output address. Empty when the request named none.</summary>
    public IReadOnlyDictionary<string, RenderResult> Renders { get; }

    /// <summary>How <c>document.parts</c> combined for comparison with the whole. Omitted when the engine made no rollup decisions for those parts.</summary>
    public IReadOnlyList<AggregateExplanation>? Explanations { get; set; }

    /// <summary>What recognition made of the text, with the corrections that turn it into canonical text. Present exactly when there was text to recognize.</summary>
    public RecognitionWithCorrections? Recognition { get; set; }

    /// <summary>Portable scheme-derived display color for the settled marking. Embedding hosts may override this presentation default.</summary>
    public ConceptColor? DisplayColor { get; set; }

    /// <summary>One result per requested name in request order, including repeated names.</summary>
    public IReadOnlyList<ConditionResult>? ConditionResults { get; set; }

    /// <summary>The options for each category the request named in <c>suggestFor</c>, answered against these settled facts exactly as <c>suggestForCategories</c> answers them, in the request's output format and scope.</summary>
    public IReadOnlyDictionary<string, SuggestResult>? SuggestionsFor { get; set; }
}

/// <summary>Response body for GET /v1/ready</summary>
public sealed record Readiness
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">Replica readiness state; see <c>ReadyStatus</c>.</param>
    public Readiness(ReadyStatus status)
    {
        Status = status;
    }

    /// <summary>Replica readiness state; see <c>ReadyStatus</c>.</summary>
    public ReadyStatus Status { get; }

    /// <summary>Degraded conditions an operator should act on, in a stable order. Absent when there are none. A warning never changes <c>status</c>: a ready replica that carries one stays ready. Present only for an authenticated caller.</summary>
    public IReadOnlyList<ReadinessWarning>? Warnings { get; set; }
}

/// <summary>One span recognition rewrote, with what it was and what it became.</summary>
public sealed record RecognitionCorrection
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="span">UTF-8 byte range in the submitted marking. In a scan use the matched <c>marking</c> including its wrapper. In an audit use the part's <c>marking</c> or the report's combined <c>whole</c>.</param>
    /// <param name="original">The text as supplied.</param>
    /// <param name="replacement">The canonical text it was read as.</param>
    /// <param name="reason">What kind of departure from canonical this was.</param>
    public RecognitionCorrection(TextSpan span, string original, string replacement, RecognitionCorrectionReason reason)
    {
        Span = span ?? throw new ArgumentNullException(nameof(span));
        Original = original ?? throw new ArgumentNullException(nameof(original));
        Replacement = replacement ?? throw new ArgumentNullException(nameof(replacement));
        Reason = reason;
    }

    /// <summary>UTF-8 byte range in the submitted marking. In a scan use the matched <c>marking</c> including its wrapper. In an audit use the part's <c>marking</c> or the report's combined <c>whole</c>.</summary>
    public TextSpan Span { get; }

    /// <summary>The text as supplied.</summary>
    public string Original { get; }

    /// <summary>The canonical text it was read as.</summary>
    public string Replacement { get; }

    /// <summary>What kind of departure from canonical this was.</summary>
    public RecognitionCorrectionReason Reason { get; }
}

/// <summary>What recognition made of an input string: how far it got, what it read, and what it could not account for.</summary>
public sealed record RecognitionResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">How far recognition got.</param>
    /// <param name="unmatched">Input not accounted for as content, syntax, or permitted whitespace.</param>
    public RecognitionResult(RecognitionStatus status, IReadOnlyList<InputSpan> unmatched)
    {
        Status = status;
        Unmatched = unmatched ?? throw new ArgumentNullException(nameof(unmatched));
    }

    /// <summary>How far recognition got.</summary>
    public RecognitionStatus Status { get; }

    /// <summary>Input not accounted for as content, syntax, or permitted whitespace.</summary>
    public IReadOnlyList<InputSpan> Unmatched { get; }

    /// <summary>What the text was read as, when that is decided.</summary>
    public string? InputFormat { get; set; }

    /// <summary>Whether the text is spelled as a whole or a part marking: the role of the view it was read as, or, when no one view is decided, the role the scheme's <c>render.surfaces</c> decides for it.</summary>
    public ProcessingRole? Role { get; set; }

    /// <summary>Scheme scope the caller requested, or the one the recognized input identifies. Absent when neither supplies a unique scope.</summary>
    public string? Scope { get; set; }
}

/// <summary>What recognition made of an input string, with the corrections that turn it into canonical text.</summary>
public sealed record RecognitionWithCorrections
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">How far recognition got.</param>
    /// <param name="unmatched">Input not accounted for as content, syntax, or permitted whitespace.</param>
    /// <param name="corrections">Departures from canonical that recognition read through.</param>
    public RecognitionWithCorrections(RecognitionStatus status, IReadOnlyList<InputSpan> unmatched, IReadOnlyList<RecognitionCorrection> corrections)
    {
        Status = status;
        Unmatched = unmatched ?? throw new ArgumentNullException(nameof(unmatched));
        Corrections = corrections ?? throw new ArgumentNullException(nameof(corrections));
    }

    /// <summary>How far recognition got.</summary>
    public RecognitionStatus Status { get; }

    /// <summary>Input not accounted for as content, syntax, or permitted whitespace.</summary>
    public IReadOnlyList<InputSpan> Unmatched { get; }

    /// <summary>Departures from canonical that recognition read through.</summary>
    public IReadOnlyList<RecognitionCorrection> Corrections { get; }

    /// <summary>What the text was read as, when that is decided.</summary>
    public string? InputFormat { get; set; }

    /// <summary>Whether the text is spelled as a whole or a part marking: the role of the view it was read as, or, when no one view is decided, the role the scheme's <c>render.surfaces</c> decides for it.</summary>
    public ProcessingRole? Role { get; set; }

    /// <summary>Scheme scope the caller requested, or the one the recognized input identifies. Absent when neither supplies a unique scope.</summary>
    public string? Scope { get; set; }
}

/// <summary>Singular and plural labels for a Handbook, Guidebook or Access Handbook. The engine supplies defaults for terms the artifact leaves unspecified.</summary>
public sealed record ReferenceSurfaceLabel
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="singular">The noun for one, such as <c>Handbook</c>.</param>
    /// <param name="plural">The noun for more than one, such as <c>Handbooks</c>.</param>
    public ReferenceSurfaceLabel(string singular, string plural)
    {
        Singular = singular ?? throw new ArgumentNullException(nameof(singular));
        Plural = plural ?? throw new ArgumentNullException(nameof(plural));
    }

    /// <summary>The noun for one, such as <c>Handbook</c>.</summary>
    public string Singular { get; }

    /// <summary>The noun for more than one, such as <c>Handbooks</c>.</summary>
    public string Plural { get; }
}

/// <summary>What a render did to the state it was given, bound to that state and that format.</summary>
public sealed record RenderAssessment
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="emitted">Facts this render wrote.</param>
    /// <param name="omitted">Facts this render did not write.</param>
    /// <param name="collapsed">Facts written as one, in lists: a concept with a broader one its text already implies, or a group with the members only its expansion added. A member the author stated is written, so it is not listed here.</param>
    /// <param name="conflicts">Fields that two assertions both claim.</param>
    /// <param name="unrepresentable">Facts that cannot be written in this format at all, and outputs refused whole.</param>
    public RenderAssessment(IReadOnlyList<AssertionReference> emitted, IReadOnlyList<AssertionReference> omitted, IReadOnlyList<IReadOnlyList<AssertionReference>> collapsed, IReadOnlyList<RenderFieldConflict> conflicts, IReadOnlyList<UnrepresentableValue> unrepresentable)
    {
        Emitted = emitted ?? throw new ArgumentNullException(nameof(emitted));
        Omitted = omitted ?? throw new ArgumentNullException(nameof(omitted));
        Collapsed = collapsed ?? throw new ArgumentNullException(nameof(collapsed));
        Conflicts = conflicts ?? throw new ArgumentNullException(nameof(conflicts));
        Unrepresentable = unrepresentable ?? throw new ArgumentNullException(nameof(unrepresentable));
    }

    /// <summary>Facts this render wrote.</summary>
    public IReadOnlyList<AssertionReference> Emitted { get; }

    /// <summary>Facts this render did not write.</summary>
    public IReadOnlyList<AssertionReference> Omitted { get; }

    /// <summary>Facts written as one, in lists: a concept with a broader one its text already implies, or a group with the members only its expansion added. A member the author stated is written, so it is not listed here.</summary>
    public IReadOnlyList<IReadOnlyList<AssertionReference>> Collapsed { get; }

    /// <summary>Fields that two assertions both claim.</summary>
    public IReadOnlyList<RenderFieldConflict> Conflicts { get; }

    /// <summary>Facts that cannot be written in this format at all, and outputs refused whole.</summary>
    public IReadOnlyList<UnrepresentableValue> Unrepresentable { get; }
}

/// <summary>Two fields of one format that both claim the same assertion.</summary>
public sealed record RenderFieldConflict
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="field">The field, by <c>name</c> or category id.</param>
    /// <param name="assertions">The assertions in conflict.</param>
    public RenderFieldConflict(string field, IReadOnlyList<AssertionReference> assertions)
    {
        Field = field ?? throw new ArgumentNullException(nameof(field));
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
    }

    /// <summary>The field, by <c>name</c> or category id.</summary>
    public string Field { get; }

    /// <summary>The assertions in conflict.</summary>
    public IReadOnlyList<AssertionReference> Assertions { get; }
}

/// <summary>The output of a render: the string, and what producing it did to the state.</summary>
public sealed record RenderResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="rendered">The rendered marking.</param>
    /// <param name="assessment">What this render did to the state it was given.</param>
    public RenderResult(string rendered, RenderAssessment assessment)
    {
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Assessment = assessment ?? throw new ArgumentNullException(nameof(assessment));
    }

    /// <summary>The rendered marking.</summary>
    public string Rendered { get; }

    /// <summary>What this render did to the state it was given.</summary>
    public RenderAssessment Assessment { get; }

    /// <summary>Portable scheme-derived display color for the settled marking. Embedding hosts may override this presentation default.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>One surface of a marking other than its default, with the facts it holds.</summary>
public sealed record RenderedSurface
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="scope">Scheme scope this surface writes.</param>
    /// <param name="label">The surface's display label.</param>
    /// <param name="rendered">The surface rendered in its default view.</param>
    /// <param name="valid">Whether the surface stands once settled: no entry of <c>errors</c> is an error, as <c>ValidateResult.valid</c> defines it. A surface that writes a category the scheme's <c>provenance.duration</c> records into is not valid while a duration limitation of the audit stands.</param>
    /// <param name="errors">The errors about what the surface writes, chosen as <c>GuideCompiledResult.errors</c> describes, and, for each duration limitation that stands against a category it writes, an error with <c>kind</c> <c>duration-not-recorded</c> whose message is the limitation's reason.</param>
    public RenderedSurface(string scope, string label, string rendered, bool valid, IReadOnlyList<ValidationError> errors)
    {
        Scope = scope ?? throw new ArgumentNullException(nameof(scope));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Valid = valid;
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
    }

    /// <summary>Scheme scope this surface writes.</summary>
    public string Scope { get; }

    /// <summary>The surface's display label.</summary>
    public string Label { get; }

    /// <summary>The surface rendered in its default view.</summary>
    public string Rendered { get; }

    /// <summary>Whether the surface stands once settled: no entry of <c>errors</c> is an error, as <c>ValidateResult.valid</c> defines it. A surface that writes a category the scheme's <c>provenance.duration</c> records into is not valid while a duration limitation of the audit stands.</summary>
    public bool Valid { get; }

    /// <summary>The errors about what the surface writes, chosen as <c>GuideCompiledResult.errors</c> describes, and, for each duration limitation that stands against a category it writes, an error with <c>kind</c> <c>duration-not-recorded</c> whose message is the limitation's reason.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Resolved color when the scheme supplies one.</summary>
    public ConceptColor? DisplayColor { get; set; }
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

/// <summary>The markings a document carries outside the text a scan reads.</summary>
public sealed record ScanDocumentMarkings
{
    /// <summary>The whole outside the scanned text. When judging whether parts are required, supplied assertions take precedence over a scoped rendering. Omit when the document has no whole outside this text.</summary>
    public MarkingInput? Whole { get; set; }

    /// <summary>Part markings the document holds outside the scanned text, such as those in other fields. Each entry is a marking in one of the scheme's part formats, or any format the scheme reads. Empty or absent, the document holds no part outside the scanned text.</summary>
    public IReadOnlyList<string>? Parts { get; set; }
}

/// <summary>How far a scan got, and what stopped it.</summary>
public sealed record ScanLimits
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="status">Whether the document was read to the end, and if not, why not.</param>
    /// <param name="regionsFound">Candidate regions the scan considered.</param>
    public ScanLimits(ScanStatus status, int regionsFound)
    {
        Status = status;
        RegionsFound = regionsFound;
    }

    /// <summary>Whether the document was read to the end, and if not, why not.</summary>
    public ScanStatus Status { get; }

    /// <summary>Candidate regions the scan considered.</summary>
    public int RegionsFound { get; }

    /// <summary>The ceiling that stopped the scan, when one did.</summary>
    public RecognitionLimit? LimitHit { get; set; }
}

/// <summary>What <c>scan</c> returns: the markings it found, the wrapped marks it could not read, and how far it got.</summary>
public sealed record ScanOutcome
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="results">The markings the scan found, in document order.</param>
    /// <param name="unread">Failed part marking reads with recognition evidence, in document order. Delimiters alone do not qualify. Text beyond a stopped scan is absent.</param>
    /// <param name="unmarked">The spans of the text that no part marking governs, in document order, listed only where the scheme requires a part marking for the document the text and <c>ScanOptions.document</c> form together. Empty when the scheme has no parts, requires none, or its requirement does not hold for that document. Text beyond a stopped scan is absent: when <c>limits.status</c> is <c>resource-limit</c>, the spans cover only the text the scan read.</param>
    /// <param name="limits">How far the scan got, and what stopped it.</param>
    public ScanOutcome(IReadOnlyList<ScanResult> results, IReadOnlyList<UnreadMark> unread, IReadOnlyList<TextSpan> unmarked, ScanLimits limits)
    {
        Results = results ?? throw new ArgumentNullException(nameof(results));
        Unread = unread ?? throw new ArgumentNullException(nameof(unread));
        Unmarked = unmarked ?? throw new ArgumentNullException(nameof(unmarked));
        Limits = limits ?? throw new ArgumentNullException(nameof(limits));
    }

    /// <summary>The markings the scan found, in document order.</summary>
    public IReadOnlyList<ScanResult> Results { get; }

    /// <summary>Failed part marking reads with recognition evidence, in document order. Delimiters alone do not qualify. Text beyond a stopped scan is absent.</summary>
    public IReadOnlyList<UnreadMark> Unread { get; }

    /// <summary>The spans of the text that no part marking governs, in document order, listed only where the scheme requires a part marking for the document the text and <c>ScanOptions.document</c> form together. Empty when the scheme has no parts, requires none, or its requirement does not hold for that document. Text beyond a stopped scan is absent: when <c>limits.status</c> is <c>resource-limit</c>, the spans cover only the text the scan read.</summary>
    public IReadOnlyList<TextSpan> Unmarked { get; }

    /// <summary>How far the scan got, and what stopped it.</summary>
    public ScanLimits Limits { get; }
}

/// <summary>A single marking found during a scheme scan of free text.</summary>
public sealed record ScanResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="marking">The matched marking string (as found in the document)</param>
    /// <param name="span">UTF-8 byte range in the original scan text, including any wrapper.</param>
    /// <param name="validation">What validate answers for this marking, read where it was found and in the role <c>role</c> names. All recognition spans are UTF-8 byte ranges within this result's <c>marking</c>, including any wrapper, even when the reader recognized only <c>inner</c>. Add <c>span.start</c> to locate them in the original scan text.</param>
    /// <param name="proposedFixes">A verified correction to a spelling or a missing separator for this occurrence, when available. The original text, validation and offsets still describe the input. For a wrapped mark, the replacement applies to its inner text. Each fix refers to error ids in this occurrence's validation.errors.</param>
    /// <param name="defaultOutputFormat">The output this marking is written in when the scan names no output format: <c>validation.rendered</c> is written in it.</param>
    /// <param name="wrapped">Whether the marking was found inside a wrapper pattern (e.g., parentheses)</param>
    /// <param name="role">Scheme-resolved structural role of this marking: <c>'whole'</c> (a document-wide marking: a page-top marking, a TLP document tag) or <c>'part'</c> (a per-region marking: a paragraph mark, a segment, a tag).</param>
    public ScanResult(string marking, TextSpan span, ValidateResult validation, IReadOnlyList<Fix> proposedFixes, string defaultOutputFormat, bool wrapped, ProcessingRole role)
    {
        Marking = marking ?? throw new ArgumentNullException(nameof(marking));
        Span = span ?? throw new ArgumentNullException(nameof(span));
        Validation = validation ?? throw new ArgumentNullException(nameof(validation));
        ProposedFixes = proposedFixes ?? throw new ArgumentNullException(nameof(proposedFixes));
        DefaultOutputFormat = defaultOutputFormat ?? throw new ArgumentNullException(nameof(defaultOutputFormat));
        Wrapped = wrapped;
        Role = role;
    }

    /// <summary>The matched marking string (as found in the document)</summary>
    public string Marking { get; }

    /// <summary>UTF-8 byte range in the original scan text, including any wrapper.</summary>
    public TextSpan Span { get; }

    /// <summary>What validate answers for this marking, read where it was found and in the role <c>role</c> names. All recognition spans are UTF-8 byte ranges within this result's <c>marking</c>, including any wrapper, even when the reader recognized only <c>inner</c>. Add <c>span.start</c> to locate them in the original scan text.</summary>
    public ValidateResult Validation { get; }

    /// <summary>A verified correction to a spelling or a missing separator for this occurrence, when available. The original text, validation and offsets still describe the input. For a wrapped mark, the replacement applies to its inner text. Each fix refers to error ids in this occurrence's validation.errors.</summary>
    public IReadOnlyList<Fix> ProposedFixes { get; }

    /// <summary>The output this marking is written in when the scan names no output format: <c>validation.rendered</c> is written in it.</summary>
    public string DefaultOutputFormat { get; }

    /// <summary>Whether the marking was found inside a wrapper pattern (e.g., parentheses)</summary>
    public bool Wrapped { get; }

    /// <summary>Scheme-resolved structural role of this marking: <c>'whole'</c> (a document-wide marking: a page-top marking, a TLP document tag) or <c>'part'</c> (a per-region marking: a paragraph mark, a segment, a tag).</summary>
    public ProcessingRole Role { get; }

    /// <summary>The marking text inside the wrapper: the capture group of the scheme's <c>embeddedMarking</c> pattern. Present only when <c>wrapped</c> is true. Consumers that need to re-process the marking must use this rather than stripping delimiters from <c>marking</c>, because the wrapper shape is scheme-declared and is not always a pair of parentheses.</summary>
    public string? Inner { get; set; }
}

/// <summary>One scope a scheme declares, as the scopes resource lists it.</summary>
public sealed record SchemeScope
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Scope identifier, referenced by <c>scopes</c> on concepts and categories.</param>
    /// <param name="label">Display label for the scope selector.</param>
    public SchemeScope(string id, string label)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Label = label ?? throw new ArgumentNullException(nameof(label));
    }

    /// <summary>Scope identifier, referenced by <c>scopes</c> on concepts and categories.</summary>
    public string Id { get; }

    /// <summary>Display label for the scope selector.</summary>
    public string Label { get; }
}

/// <summary>Render-ready Handbook tree for a scheme: its concepts grouped under the scheme's categories.</summary>
public sealed record SchemeStructuralView
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">The scheme id.</param>
    /// <param name="name">The scheme's display name.</param>
    /// <param name="description">The scheme's description. Empty when the scheme declares none.</param>
    /// <param name="categories">The scheme's categories in declared order, each with the concepts that belong to it. A category with no concepts is left out.</param>
    /// <param name="uncategorized">Concepts that belong to none of the scheme's loaded categories. Usually empty.</param>
    public SchemeStructuralView(string id, string name, string description, IReadOnlyList<SchemeViewCategory> categories, IReadOnlyList<ConceptView> uncategorized)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Categories = categories ?? throw new ArgumentNullException(nameof(categories));
        Uncategorized = uncategorized ?? throw new ArgumentNullException(nameof(uncategorized));
    }

    /// <summary>The scheme id.</summary>
    public string Id { get; }

    /// <summary>The scheme's display name.</summary>
    public string Name { get; }

    /// <summary>The scheme's description. Empty when the scheme declares none.</summary>
    public string Description { get; }

    /// <summary>The scheme's categories in declared order, each with the concepts that belong to it. A category with no concepts is left out.</summary>
    public IReadOnlyList<SchemeViewCategory> Categories { get; }

    /// <summary>Concepts that belong to none of the scheme's loaded categories. Usually empty.</summary>
    public IReadOnlyList<ConceptView> Uncategorized { get; }

    /// <summary>The scheme document's own overall marking, exactly as its <c>scheme.marking</c> writes it. Display only: never interpreted. Absent when the document declares none.</summary>
    public string? Marking { get; set; }

    /// <summary>Display-term overrides the scheme declares, unresolved.</summary>
    public IReadOnlyDictionary<string, Term>? Vocabulary { get; set; }
}

/// <summary>Context scheme summary response.</summary>
public sealed record SchemeSummary
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Scheme identifier from the scheme metadata.</param>
    /// <param name="version">Scheme semantic version.</param>
    /// <param name="name">Display name from the scheme metadata.</param>
    /// <param name="hasParts">Whether the scheme declares parts. False: nothing is read as a part, no part is required, and a request that names the part role is refused.</param>
    /// <param name="hasWholeCategoryRequirements">True if the scheme declares category requirements for a whole or a document. A whole's rendered text may omit facts in another scope.</param>
    /// <param name="referenceSurfaceLabel">Display label for this scheme's own reference component, the Handbook: the scheme's override or the generic "Handbook" / "Handbooks" when it declares none. Always populated.</param>
    public SchemeSummary(string id, string version, string name, bool hasParts, bool hasWholeCategoryRequirements, ReferenceSurfaceLabel referenceSurfaceLabel)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Version = version ?? throw new ArgumentNullException(nameof(version));
        Name = name ?? throw new ArgumentNullException(nameof(name));
        HasParts = hasParts;
        HasWholeCategoryRequirements = hasWholeCategoryRequirements;
        ReferenceSurfaceLabel = referenceSurfaceLabel ?? throw new ArgumentNullException(nameof(referenceSurfaceLabel));
    }

    /// <summary>Scheme identifier from the scheme metadata.</summary>
    public string Id { get; }

    /// <summary>Scheme semantic version.</summary>
    public string Version { get; }

    /// <summary>Display name from the scheme metadata.</summary>
    public string Name { get; }

    /// <summary>Whether the scheme declares parts. False: nothing is read as a part, no part is required, and a request that names the part role is refused.</summary>
    public bool HasParts { get; }

    /// <summary>True if the scheme declares category requirements for a whole or a document. A whole's rendered text may omit facts in another scope.</summary>
    public bool HasWholeCategoryRequirements { get; }

    /// <summary>Display label for this scheme's own reference component, the Handbook: the scheme's override or the generic "Handbook" / "Handbooks" when it declares none. Always populated.</summary>
    public ReferenceSurfaceLabel ReferenceSurfaceLabel { get; }

    /// <summary>Free-text description from the scheme metadata. Omitted when the scheme has none.</summary>
    public string? Description { get; set; }

    /// <summary>Human-readable definition of the scheme, for tooltips and about panels.</summary>
    public string? Definition { get; set; }

    /// <summary>Usage guidance for the scheme, shown in reference views.</summary>
    public string? Guidance { get; set; }

    /// <summary>The scheme document's own overall marking, exactly as its <c>scheme.marking</c> writes it. Display only: never interpreted. Omitted when the document declares none.</summary>
    public string? Marking { get; set; }

    /// <summary>Single-category scheme-default color source, when category mode is used.</summary>
    public string? ColorFrom { get; set; }

    /// <summary>Whether a part is read with its whole (<c>part.read_with_whole</c>). Omitted or false for a scheme without parts.</summary>
    public bool? RoleAware { get; set; }

    /// <summary>Display vocabulary: the scheme's <c>vocabulary</c> terms, followed by <c>whole</c> and <c>part</c> from <c>whole.called</c> and <c>part.called</c> when stated.</summary>
    public IReadOnlyDictionary<string, Term>? Vocabulary { get; set; }

    /// <summary>Render format IDs grouped by role. For a scheme without <c>render.surfaces</c>, <c>whole.read_in</c> and <c>part.read_in</c>, which the scanner reads a marking's role from. For a scheme with them, the scanner takes the role from the view a marking was read as, and these lists are derived from the views for a caller that picks a format per role: each role lists the forms of the views that state it, <c>format</c>, case formats and <c>also_read_in</c> in that order, surfaces and views in declared order and each format once.</summary>
    public SchemeRoleFormats? RoleFormats { get; set; }

    /// <summary>Ways a marking may appear embedded in free text. Omitted when the scheme declares none, which is how a client tells that inline marking is off.</summary>
    public IReadOnlyList<EmbeddedMarkingStyle>? EmbeddedMarking { get; set; }

    /// <summary>Default scope id applied when a marking asserts no scope explicitly. Present exactly when the scheme declares scopes. Pairs with the per-category <c>scopes</c> lists on the categories sub-resource so a remote adapter can reconstruct which categories a scope-only assertion set targets: the metadata the assertion-set aggregate path needs to render scoped categories that the whole-marking format would otherwise drop.</summary>
    public string? DefaultScope { get; set; }

    /// <summary>Display label for the scope selector shown in UIs. Omitted when the scheme declares none. Carried here so <c>getSchemeMeta</c> answers the same for a remote adapter as it does for a local one; without it the selector is labeled from the scheme document in one mode and left unlabeled in the other.</summary>
    public string? ScopeLabel { get; set; }

    /// <summary>The resolved output when the caller specifies neither a role nor a format.</summary>
    public string? DefaultOutputFormat { get; set; }

    /// <summary>Resolved default output for a part. Absent if the scheme has no parts. A scheme with render surfaces returns a <c>surface/view</c> address.</summary>
    public string? DefaultPartOutputFormat { get; set; }

    /// <summary>Resolved default output for a whole. A scheme with render surfaces returns a <c>surface/view</c> address. <c>roleFormats</c> lists readable formats.</summary>
    public string? DefaultWholeOutputFormat { get; set; }
}

/// <summary>Choices a picker may offer. Omit the scope to ask about the complete marking. A named scope limits the answer to that scope.</summary>
public sealed record SuggestResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="suggestions">The concepts and label presets on offer, in display order.</param>
    /// <param name="warnings">Advisories raised while building the options, such as a concept source that could not answer in full. Empty when there were none. Advisories about the marking itself belong to validate and process.</param>
    public SuggestResult(IReadOnlyList<Suggestion> suggestions, IReadOnlyList<Warning> warnings)
    {
        Suggestions = suggestions ?? throw new ArgumentNullException(nameof(suggestions));
        Warnings = warnings ?? throw new ArgumentNullException(nameof(warnings));
    }

    /// <summary>The concepts and label presets on offer, in display order.</summary>
    public IReadOnlyList<Suggestion> Suggestions { get; }

    /// <summary>Advisories raised while building the options, such as a concept source that could not answer in full. Empty when there were none. Advisories about the marking itself belong to validate and process.</summary>
    public IReadOnlyList<Warning> Warnings { get; }
}

/// <summary>A picker row. Its kind identifies the operation that applies the choice.</summary>
public abstract record Suggestion
{
    private protected Suggestion() { }
}

/// <summary>A concept the choice would require and the spelling to show for it.</summary>
public sealed record SuggestionRequirement
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="conceptId">Required concept, before the author chooses where to state it.</param>
    /// <param name="display">Operational display in the requested marking view.</param>
    public SuggestionRequirement(string conceptId, string display)
    {
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
        Display = display ?? throw new ArgumentNullException(nameof(display));
    }

    /// <summary>Required concept, before the author chooses where to state it.</summary>
    public string ConceptId { get; }

    /// <summary>Operational display in the requested marking view.</summary>
    public string Display { get; }
}

/// <summary>A singular/plural display-word pair.</summary>
public sealed record Term
{
    /// <summary>The word for one, such as <c>rule</c>.</summary>
    public string? Singular { get; set; }

    /// <summary>The word for more than one, such as <c>rules</c>.</summary>
    public string? Plural { get; set; }
}

/// <summary>Half-open byte range in the UTF-8 string named by the enclosing field, counted as sent without normalization. Offsets must be Unicode scalar boundaries in ascending order within the source. Equal offsets denote an empty range.</summary>
public sealed record TextSpan
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="start">Zero-based inclusive byte offset.</param>
    /// <param name="end">Zero-based exclusive byte offset.</param>
    public TextSpan(int start, int end)
    {
        Start = start;
        End = end;
    }

    /// <summary>Zero-based inclusive byte offset.</summary>
    public int Start { get; }

    /// <summary>Zero-based exclusive byte offset.</summary>
    public int End { get; }
}

/// <summary>A free-text value stored exactly as supplied.</summary>
public sealed record TextValueEncoding : ValueEncoding
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="type">Plain text, stored exactly as supplied.</param>
    public TextValueEncoding(string type)
    {
        Type = type ?? throw new ArgumentNullException(nameof(type));
    }

    /// <summary>Plain text, stored exactly as supplied.</summary>
    public string Type { get; }

    /// <summary>Reject a value longer than this many characters.</summary>
    public int? MaxLength { get; set; }
}

/// <summary>How a tiered concept composes inside one field: what attaches a tier level to the one above it, and the view each half of the composed token is written in.</summary>
public sealed record TierComposition
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="tier">The tier label this entry governs.</param>
    /// <param name="attachedBy">What attaches this tier level to the one it composes with.</param>
    public TierComposition(string tier, string attachedBy)
    {
        Tier = tier ?? throw new ArgumentNullException(nameof(tier));
        AttachedBy = attachedBy ?? throw new ArgumentNullException(nameof(attachedBy));
    }

    /// <summary>The tier label this entry governs.</summary>
    public string Tier { get; }

    /// <summary>What attaches this tier level to the one it composes with.</summary>
    public string AttachedBy { get; }

    /// <summary>View for the composed token's child; falls back to the field's view.</summary>
    public string? View { get; set; }

    /// <summary>View for the composed token's head; falls back to the field's view.</summary>
    public string? HeadView { get; set; }
}

/// <summary>One step in the engine's explanation trace: which stage acted, what it did, and which concept/rule was involved.</summary>
public sealed record TraceEntry
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="stage">The pipeline stage that acted, such as <c>parse</c>, <c>normalize</c>, <c>repair</c>, <c>infer</c>, <c>validate</c>, <c>render</c>, <c>aggregate</c> or <c>whole</c>. The latter records a value a part took from its whole. The set is open.</param>
    /// <param name="action">What the stage did, as a short machine-readable token, such as <c>asserted</c>, <c>inferred</c>, <c>removed</c> or <c>unmatched</c>. An open string.</param>
    /// <param name="detail">A sentence describing the step for a person. It is prose and must not be parsed; the structured fields carry the ids.</param>
    public TraceEntry(string stage, string action, string detail)
    {
        Stage = stage ?? throw new ArgumentNullException(nameof(stage));
        Action = action ?? throw new ArgumentNullException(nameof(action));
        Detail = detail ?? throw new ArgumentNullException(nameof(detail));
    }

    /// <summary>The pipeline stage that acted, such as <c>parse</c>, <c>normalize</c>, <c>repair</c>, <c>infer</c>, <c>validate</c>, <c>render</c>, <c>aggregate</c> or <c>whole</c>. The latter records a value a part took from its whole. The set is open.</summary>
    public string Stage { get; }

    /// <summary>What the stage did, as a short machine-readable token, such as <c>asserted</c>, <c>inferred</c>, <c>removed</c> or <c>unmatched</c>. An open string.</summary>
    public string Action { get; }

    /// <summary>A sentence describing the step for a person. It is prose and must not be parsed; the structured fields carry the ids.</summary>
    public string Detail { get; }

    /// <summary>The concept the step acted on, when it acted on one.</summary>
    public string? ConceptId { get; set; }

    /// <summary>Resolved operational display for <c>conceptId</c> (the concept's rendered marking view), so a "why" breakdown UI can show the marking rather than the raw id. <c>conceptId</c> stays as the machine key.</summary>
    public string? ConceptName { get; set; }

    /// <summary>Category the action landed in, when the acting rule declared one. This is the structured channel for the category: <c>detail</c> is human-facing prose and must never be parsed to recover it.</summary>
    public string? CategoryId { get; set; }

    /// <summary>The scheme rule that drove the step, when one did.</summary>
    public string? RuleId { get; set; }

    /// <summary>Concept IDs that triggered the rule producing this entry.</summary>
    public IReadOnlyList<string>? TriggerConceptIds { get; set; }
}

/// <summary>Inference recorded in an explanation trace.</summary>
public sealed record TraceInference
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="ruleId">The id of the inference rule that fired.</param>
    /// <param name="conceptId">The concept the rule added.</param>
    /// <param name="explanation">Why the rule added the concept, in words.</param>
    public TraceInference(string ruleId, string conceptId, string explanation)
    {
        RuleId = ruleId ?? throw new ArgumentNullException(nameof(ruleId));
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
        Explanation = explanation ?? throw new ArgumentNullException(nameof(explanation));
    }

    /// <summary>The id of the inference rule that fired.</summary>
    public string RuleId { get; }

    /// <summary>The concept the rule added.</summary>
    public string ConceptId { get; }

    /// <summary>Why the rule added the concept, in words.</summary>
    public string Explanation { get; }

    /// <summary>Resolved operational display for <c>conceptId</c> (the concept's rendered marking view), so a "why" breakdown UI can show the inferred marking rather than the raw id. <c>conceptId</c> stays as the machine key.</summary>
    public string? ConceptName { get; set; }
}

/// <summary>Repair recorded in an explanation trace.</summary>
public sealed record TraceRepair
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="ruleId">The id of the repair rule that fired.</param>
    /// <param name="description">What the repair does, as the scheme describes it.</param>
    /// <param name="before">The text before the repair.</param>
    /// <param name="after">The text after the repair.</param>
    public TraceRepair(string ruleId, string description, string before, string after)
    {
        RuleId = ruleId ?? throw new ArgumentNullException(nameof(ruleId));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Before = before ?? throw new ArgumentNullException(nameof(before));
        After = after ?? throw new ArgumentNullException(nameof(after));
    }

    /// <summary>The id of the repair rule that fired.</summary>
    public string RuleId { get; }

    /// <summary>What the repair does, as the scheme describes it.</summary>
    public string Description { get; }

    /// <summary>The text before the repair.</summary>
    public string Before { get; }

    /// <summary>The text after the repair.</summary>
    public string After { get; }

    /// <summary>True when the repair changed only formatting and left the assertions as they were.</summary>
    public bool? Cosmetic { get; set; }
}

/// <summary>Validation issue recorded in an explanation trace: the constraint that failed and its message, and nothing else. The category, severity and concepts of the error it came from belong to the error, which a validate or process result reports in <c>errors</c>.</summary>
public sealed record TraceValidationIssue
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">The same open classification as <c>ValidationError.kind</c>.</param>
    /// <param name="message">What is wrong, in words.</param>
    public TraceValidationIssue(string kind, string message)
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        Message = message ?? throw new ArgumentNullException(nameof(message));
    }

    /// <summary>The same open classification as <c>ValidationError.kind</c>.</summary>
    public string Kind { get; }

    /// <summary>What is wrong, in words.</summary>
    public string Message { get; }

    /// <summary>The authored rule's id, present only for a rule failure.</summary>
    public string? RuleId { get; set; }
}

/// <summary>A wrapped mark a scan found but could not read.</summary>
public sealed record UnreadMark
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="text">The wrapped text as found in the document, wrapper included.</param>
    /// <param name="span">UTF-8 byte range in the original scan text, including any wrapper.</param>
    /// <param name="inner">The text inside the wrapper: the capture group of the scheme's <c>embeddedMarking</c> pattern.</param>
    /// <param name="proposedFixes">Fixes for the inner text. Keep the wrapper when applying a fix. Each fix names ids in this mark's <c>errors</c>. Empty when <c>errors</c> is omitted or no fix was proven.</param>
    /// <param name="leading">Whether the mark stands where a part mark goes: at the start of its paragraph. Both of these hold for a leading mark.</param>
    public UnreadMark(string text, TextSpan span, string inner, IReadOnlyList<Fix> proposedFixes, bool leading)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
        Span = span ?? throw new ArgumentNullException(nameof(span));
        Inner = inner ?? throw new ArgumentNullException(nameof(inner));
        ProposedFixes = proposedFixes ?? throw new ArgumentNullException(nameof(proposedFixes));
        Leading = leading;
    }

    /// <summary>The wrapped text as found in the document, wrapper included.</summary>
    public string Text { get; }

    /// <summary>UTF-8 byte range in the original scan text, including any wrapper.</summary>
    public TextSpan Span { get; }

    /// <summary>The text inside the wrapper: the capture group of the scheme's <c>embeddedMarking</c> pattern.</summary>
    public string Inner { get; }

    /// <summary>Fixes for the inner text. Keep the wrapper when applying a fix. Each fix names ids in this mark's <c>errors</c>. Empty when <c>errors</c> is omitted or no fix was proven.</summary>
    public IReadOnlyList<Fix> ProposedFixes { get; }

    /// <summary>Whether the mark stands where a part mark goes: at the start of its paragraph. Both of these hold for a leading mark.</summary>
    public bool Leading { get; }

    /// <summary>Findings for the inner marking. Omitted when the scan reached a work limit before evaluation completed. An empty list is a completed check.</summary>
    public IReadOnlyList<ValidationError>? Errors { get; set; }
}

/// <summary>A fact this format has no way to write.</summary>
public sealed record UnrepresentableFact : UnrepresentableValue
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="categoryId">Category containing the asserted concept.</param>
    /// <param name="conceptId">Asserted concept identifier.</param>
    /// <param name="reason">Why this format cannot write it.</param>
    public UnrepresentableFact(string categoryId, string conceptId, UnrepresentableFactReason reason)
    {
        CategoryId = categoryId ?? throw new ArgumentNullException(nameof(categoryId));
        ConceptId = conceptId ?? throw new ArgumentNullException(nameof(conceptId));
        Reason = reason;
    }

    /// <summary>Category containing the asserted concept.</summary>
    public string CategoryId { get; }

    /// <summary>Asserted concept identifier.</summary>
    public string ConceptId { get; }

    /// <summary>Why this format cannot write it.</summary>
    public UnrepresentableFactReason Reason { get; }

    /// <summary>Captured value for value-bearing concepts.</summary>
    public string? Value { get; set; }

    /// <summary>Human-readable detail, for a message rather than a branch.</summary>
    public string? Detail { get; set; }
}

/// <summary>An output refused whole. Only a scheme that declares <c>render.surfaces</c> refuses one, because only its views choose a format by condition, and a choice that cannot be made is not a fact some format failed to write.</summary>
public sealed record UnrepresentableOutput : UnrepresentableValue
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="output">The output refused, by its <c>surface/view</c> address.</param>
    /// <param name="reason">Why it was refused.</param>
    public UnrepresentableOutput(string output, UnrepresentableOutputReason reason)
    {
        Output = output ?? throw new ArgumentNullException(nameof(output));
        Reason = reason;
    }

    /// <summary>The output refused, by its <c>surface/view</c> address.</summary>
    public string Output { get; }

    /// <summary>Why it was refused.</summary>
    public UnrepresentableOutputReason Reason { get; }

    /// <summary>Human-readable detail, for a message rather than a branch.</summary>
    public string? Detail { get; set; }
}

/// <summary>Something a render could not write: one fact, or a whole output. <c>reason</c> tells the two apart, and only a fact carries a <c>conceptId</c>.</summary>
public abstract record UnrepresentableValue
{
    private protected UnrepresentableValue() { }
}

/// <summary>What validate answers about one marking: the facts it states once settled, whether they stand, and what a reader needs to show why not.</summary>
public sealed record ValidateResult
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="assertions">The facts the marking states, as the engine settled them.</param>
    /// <param name="valid">True when the marking stands once the engine has settled it: read, repaired, completed by what the scheme's rules imply, and judged with no error left.</param>
    /// <param name="inputWasValid">True when the text or facts as given needed no change to stand.</param>
    /// <param name="errors">What the scheme's rules find wrong with the settled marking. Any entry makes <c>valid</c> false.</param>
    /// <param name="warnings">Advisories that do not affect <c>valid</c>, such as a deprecated concept.</param>
    /// <param name="appliedFixes">Every change the engine actually made while settling the marking: a departure from canonical spelling or order that recognition read through, a repair, a fact a rule required, a handed-in fact settling removed, or text read in the other role from the one the request names. A removed fact is named with the reason it was removed, including a fact handed in with a derived source label that the run does not derive again. A requirement that conflicts with an existing concept is not added and appears in errors and proposed fixes, with no applied change. Repair never removes an author-stated concept. These are the reasons a marking can be <c>valid</c> while <c>inputWasValid</c> is false.</param>
    /// <param name="rendered">The settled marking, in one string.</param>
    /// <param name="assessment">The assessment of <c>rendered</c>: what it wrote of these facts, what it left out, what collapsed into an equivalent, and what it could not write at all. When <c>rendered</c> carries more than one surface, this is the combined assessment <c>RenderResult</c> describes. Read it before treating <c>rendered</c> as a transport.</param>
    /// <param name="notices">The notices the scheme attaches to the concepts in <c>assertions</c>, collected the same way the notices operation collects them. Always present, empty when the marking carries none, so a consumer can read the field without checking that it exists.</param>
    public ValidateResult(IReadOnlyList<Assertion> assertions, bool valid, bool inputWasValid, IReadOnlyList<ValidationError> errors, IReadOnlyList<Warning> warnings, IReadOnlyList<Change> appliedFixes, string rendered, RenderAssessment assessment, IReadOnlyList<Notice> notices)
    {
        Assertions = assertions ?? throw new ArgumentNullException(nameof(assertions));
        Valid = valid;
        InputWasValid = inputWasValid;
        Errors = errors ?? throw new ArgumentNullException(nameof(errors));
        Warnings = warnings ?? throw new ArgumentNullException(nameof(warnings));
        AppliedFixes = appliedFixes ?? throw new ArgumentNullException(nameof(appliedFixes));
        Rendered = rendered ?? throw new ArgumentNullException(nameof(rendered));
        Assessment = assessment ?? throw new ArgumentNullException(nameof(assessment));
        Notices = notices ?? throw new ArgumentNullException(nameof(notices));
    }

    /// <summary>The facts the marking states, as the engine settled them.</summary>
    public IReadOnlyList<Assertion> Assertions { get; }

    /// <summary>True when the marking stands once the engine has settled it: read, repaired, completed by what the scheme's rules imply, and judged with no error left.</summary>
    public bool Valid { get; }

    /// <summary>True when the text or facts as given needed no change to stand.</summary>
    public bool InputWasValid { get; }

    /// <summary>What the scheme's rules find wrong with the settled marking. Any entry makes <c>valid</c> false.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Advisories that do not affect <c>valid</c>, such as a deprecated concept.</summary>
    public IReadOnlyList<Warning> Warnings { get; }

    /// <summary>Every change the engine actually made while settling the marking: a departure from canonical spelling or order that recognition read through, a repair, a fact a rule required, a handed-in fact settling removed, or text read in the other role from the one the request names. A removed fact is named with the reason it was removed, including a fact handed in with a derived source label that the run does not derive again. A requirement that conflicts with an existing concept is not added and appears in errors and proposed fixes, with no applied change. Repair never removes an author-stated concept. These are the reasons a marking can be <c>valid</c> while <c>inputWasValid</c> is false.</summary>
    public IReadOnlyList<Change> AppliedFixes { get; }

    /// <summary>The settled marking, in one string.</summary>
    public string Rendered { get; }

    /// <summary>The assessment of <c>rendered</c>: what it wrote of these facts, what it left out, what collapsed into an equivalent, and what it could not write at all. When <c>rendered</c> carries more than one surface, this is the combined assessment <c>RenderResult</c> describes. Read it before treating <c>rendered</c> as a transport.</summary>
    public RenderAssessment Assessment { get; }

    /// <summary>The notices the scheme attaches to the concepts in <c>assertions</c>, collected the same way the notices operation collects them. Always present, empty when the marking carries none, so a consumer can read the field without checking that it exists.</summary>
    public IReadOnlyList<Notice> Notices { get; }

    /// <summary>How <c>document.parts</c> combined for comparison with the whole. Omitted when the engine made no rollup decisions for those parts.</summary>
    public IReadOnlyList<AggregateExplanation>? Explanations { get; set; }

    /// <summary>What recognition made of the text: how far it got, what it read the text as, and what it could not account for.</summary>
    public RecognitionResult? Recognition { get; set; }

    /// <summary>Portable scheme-derived display color for the settled marking. Embedding hosts may override this presentation default.</summary>
    public ConceptColor? DisplayColor { get; set; }
}

/// <summary>One error that makes the marking invalid. Use <c>kind</c> to classify it, <c>id</c> to relate it to fixes and <c>message</c> for display.</summary>
public sealed record ValidationError
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">Opaque identifier unique within this report's errors. Deterministic for an identical report. Never use it to join separate calls.</param>
    /// <param name="kind">Classifies the error. A rule failure has kind <c>rule</c>. A missing category or an unmet group has kind <c>required-category</c>. Both carry the authored id in <c>ruleId</c>. Other kinds include <c>single-category</c>, <c>part-coverage</c>, <c>part-excess</c>, <c>invalid-part</c>, <c>exceeds-whole</c>, <c>stand-in-requires-whole</c>, <c>unmatched-token</c>, <c>refused-assertion</c>, <c>missing-assertion-value</c> and <c>invalid-assertion-value</c>. The set is open. Display <c>message</c> for an unfamiliar kind.</param>
    /// <param name="message">What is wrong, in words a person can act on.</param>
    public ValidationError(string id, string kind, string message)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        Message = message ?? throw new ArgumentNullException(nameof(message));
    }

    /// <summary>Opaque identifier unique within this report's errors. Deterministic for an identical report. Never use it to join separate calls.</summary>
    public string Id { get; }

    /// <summary>Classifies the error. A rule failure has kind <c>rule</c>. A missing category or an unmet group has kind <c>required-category</c>. Both carry the authored id in <c>ruleId</c>. Other kinds include <c>single-category</c>, <c>part-coverage</c>, <c>part-excess</c>, <c>invalid-part</c>, <c>exceeds-whole</c>, <c>stand-in-requires-whole</c>, <c>unmatched-token</c>, <c>refused-assertion</c>, <c>missing-assertion-value</c> and <c>invalid-assertion-value</c>. The set is open. Display <c>message</c> for an unfamiliar kind.</summary>
    public string Kind { get; }

    /// <summary>What is wrong, in words a person can act on.</summary>
    public string Message { get; }

    /// <summary>Id of the authored rule or category requirement. Use <c>id</c> to identify this error.</summary>
    public string? RuleId { get; set; }

    /// <summary>Zero-based position in the supplied parts when the error concerns one part in particular. Empty parts retain their positions.</summary>
    public int? PartIndex { get; set; }

    /// <summary>Zero-based position in the request's <c>assertions</c> array for a rejected supplied value. Counts every submitted entry before filtering or deduplication. Omitted for errors in text or a different input.</summary>
    public int? AssertionIndex { get; set; }

    /// <summary>Category the error concerns. Each missing category in <c>all_of</c> has its own error. A single error for an <c>any_of</c> group omits this field and <c>affectedConcepts</c>.</summary>
    public string? CategoryId { get; set; }

    /// <summary>Facts involved, qualified by category and value. An <c>invalid-assertion-value</c> or <c>missing-assertion-value</c> error identifies exactly one submitted fact. Its value is the exact string supplied, even if empty. Omit the value only when the caller omitted it.</summary>
    public IReadOnlyList<AssertionReference>? AffectedConcepts { get; set; }

    /// <summary>The concepts the unread token was likely meant as. Never empty. <c>message</c> gives the same hint in words, naming the spellings.</summary>
    public IReadOnlyList<AssertionReference>? DidYouMean { get; set; }
}

/// <summary>How a free-text value is spelled and stored: the resolved codec.</summary>
public abstract record ValueEncoding
{
    private protected ValueEncoding() { }
}

/// <summary>A non-blocking informational signal surfaced in a result's <c>warnings</c>.</summary>
public sealed record Warning
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">Warning kind: 'deprecation' for a deprecated concept, 'rule' for a scheme's authored <c>warn</c> rule, 'notice' for the engine's own notice.</param>
    /// <param name="message">Human-readable message</param>
    public Warning(WarningKind kind, string message)
    {
        Kind = kind;
        Message = message ?? throw new ArgumentNullException(nameof(message));
    }

    /// <summary>Warning kind: 'deprecation' for a deprecated concept, 'rule' for a scheme's authored <c>warn</c> rule, 'notice' for the engine's own notice.</summary>
    public WarningKind Kind { get; }

    /// <summary>Human-readable message</summary>
    public string Message { get; }

    /// <summary>Authored rule id for a rule warning.</summary>
    public string? RuleId { get; set; }

    /// <summary>Open engine code for a notice, when one is available.</summary>
    public string? Code { get; set; }

    /// <summary>Concept this warning relates to (when applicable). A rule warning names one when the rule's <c>when</c> names exactly one concept the marking holds.</summary>
    public string? ConceptId { get; set; }

    /// <summary>Resolved operational display for <c>conceptId</c> (the concept's rendered marking view), for a consumer that shows the warning next to the concept. <c>conceptId</c> stays as the machine key; this is the human-visible string.</summary>
    public string? ConceptName { get; set; }

    /// <summary>Category this warning relates to (when applicable)</summary>
    public string? CategoryId { get; set; }

    /// <summary>When kind=deprecation, the suggested replacement concept id (if any)</summary>
    public string? Replacement { get; set; }

    /// <summary>When kind=deprecation, the resolved operational display for <c>replacement</c> (the successor concept's rendered marking view). <c>replacement</c> stays as the machine key; this is the human-visible string.</summary>
    public string? ReplacementName { get; set; }
}

/// <summary>Text-input configuration for free-text concepts.</summary>
public sealed record ConceptTextInput
{
    /// <summary>Hint text shown in the empty input.</summary>
    public string? Placeholder { get; set; }

    /// <summary>Label shown with the input.</summary>
    public string? Label { get; set; }

    /// <summary>Whether a value must be provided. Defaults to true.</summary>
    public bool? Required { get; set; }

    /// <summary>How the value is spelled and stored. Absent means plain text.</summary>
    public ValueEncoding? Encoding { get; set; }
}

/// <summary>Resource named by the request, when its identity may be disclosed.</summary>
public sealed record ErrorResource
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="kind">Kind of resource, such as <c>scheme</c>, <c>guide</c> or <c>concept</c>.</param>
    /// <param name="id">The identifier or selector the caller supplied.</param>
    public ErrorResource(string kind, string id)
    {
        Kind = kind ?? throw new ArgumentNullException(nameof(kind));
        Id = id ?? throw new ArgumentNullException(nameof(id));
    }

    /// <summary>Kind of resource, such as <c>scheme</c>, <c>guide</c> or <c>concept</c>.</summary>
    public string Kind { get; }

    /// <summary>The identifier or selector the caller supplied.</summary>
    public string Id { get; }
}

/// <summary>The guide's categories in declared order, each with its checkable rules, followed by the <c>_compound</c> category that holds every rule with a <c>when</c> condition. A category with no rules is left out.</summary>
public sealed record GuideViewCategory
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">The category id, or <c>_compound</c> for the compound rules.</param>
    /// <param name="label">The category's display label.</param>
    /// <param name="items">The category's rules, in declared order.</param>
    public GuideViewCategory(string id, string label, IReadOnlyList<GuideRuleView> items)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }

    /// <summary>The category id, or <c>_compound</c> for the compound rules.</summary>
    public string Id { get; }

    /// <summary>The category's display label.</summary>
    public string Label { get; }

    /// <summary>The category's rules, in declared order.</summary>
    public IReadOnlyList<GuideRuleView> Items { get; }
}

/// <summary>The scheme's categories in declared order, each with the concepts that belong to it. A category with no concepts is left out.</summary>
public sealed record SchemeViewCategory
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="id">The category id.</param>
    /// <param name="label">The category's display label.</param>
    /// <param name="items">The category's concepts, in declared order.</param>
    public SchemeViewCategory(string id, string label, IReadOnlyList<ConceptView> items)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Label = label ?? throw new ArgumentNullException(nameof(label));
        Items = items ?? throw new ArgumentNullException(nameof(items));
    }

    /// <summary>The category id.</summary>
    public string Id { get; }

    /// <summary>The category's display label.</summary>
    public string Label { get; }

    /// <summary>The category's concepts, in declared order.</summary>
    public IReadOnlyList<ConceptView> Items { get; }
}

/// <summary>Render format IDs grouped by role. For a scheme without <c>render.surfaces</c>, <c>whole.read_in</c> and <c>part.read_in</c>, which the scanner reads a marking's role from. For a scheme with them, the scanner takes the role from the view a marking was read as, and these lists are derived from the views for a caller that picks a format per role: each role lists the forms of the views that state it, <c>format</c>, case formats and <c>also_read_in</c> in that order, surfaces and views in declared order and each format once.</summary>
public sealed record SchemeRoleFormats
{
    /// <summary>Creates the record from the members it requires.</summary>
    /// <param name="whole">Format ids a whole marking is read in.</param>
    /// <param name="part">Format ids a part marking is read in.</param>
    public SchemeRoleFormats(IReadOnlyList<string> whole, IReadOnlyList<string> part)
    {
        Whole = whole ?? throw new ArgumentNullException(nameof(whole));
        Part = part ?? throw new ArgumentNullException(nameof(part));
    }

    /// <summary>Format ids a whole marking is read in.</summary>
    public IReadOnlyList<string> Whole { get; }

    /// <summary>Format ids a part marking is read in.</summary>
    public IReadOnlyList<string> Part { get; }
}

/// <summary>The rest of the document when the contributors are parts.</summary>
public sealed record AggregateDocument
{
    /// <summary>The containing whole. If assertions accompany its rendered text, the assertions supply the complete facts.</summary>
    public MarkingInput? Whole { get; set; }
}

internal static class WireReader
{
    internal static AccessDecision ReadAccessDecision(JsonElement value)
    {
        JsonRead.RequireObject(value, "AccessDecision");
        return new AccessDecision(
            granted: JsonRead.Boolean(value.GetProperty("granted")),
            rules: JsonRead.ElementList(value.GetProperty("rules"), item0 => ReadAccessRuleResult(item0)),
            warnings: JsonRead.ElementList(value.GetProperty("warnings"), item0 => ReadWarning(item0)));
    }

    internal static AccessRequirementsDescription ReadAccessRequirementsDescription(JsonElement value)
    {
        JsonRead.RequireObject(value, "AccessRequirementsDescription");
        return new AccessRequirementsDescription(
            assertions: JsonRead.ElementList(value.GetProperty("assertions"), item0 => ReadDisplayedAssertion(item0)),
            access: ReadArtifactReference(value.GetProperty("access")),
            scheme: ReadArtifactReference(value.GetProperty("scheme")),
            appliedRules: JsonRead.ElementList(value.GetProperty("appliedRules"), item0 => ReadRuleReference(item0)),
            rules: JsonRead.ElementList(value.GetProperty("rules"), item0 => ReadAccessRuleDescription(item0)),
            combinedAttributesNeeded: JsonRead.ElementList(value.GetProperty("combinedAttributesNeeded"), item0 => JsonRead.String(item0)))
        {
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static AccessRuleDescription ReadAccessRuleDescription(JsonElement value)
    {
        JsonRead.RequireObject(value, "AccessRuleDescription");
        return new AccessRuleDescription(
            rule: ReadRuleReference(value.GetProperty("rule")),
            access: ReadArtifactReference(value.GetProperty("access")),
            scheme: ReadArtifactReference(value.GetProperty("scheme")),
            name: JsonRead.String(value.GetProperty("name")),
            attributesNeeded: JsonRead.ElementList(value.GetProperty("attributesNeeded"), item0 => JsonRead.String(item0)),
            dependsOn: JsonRead.ElementList(value.GetProperty("dependsOn"), item0 => ReadRuleReference(item0)),
            overrides: JsonRead.ElementList(value.GetProperty("overrides"), item0 => ReadRuleReference(item0)))
        {
            Description = JsonRead.Present(value, "description", out var vDescription) ? JsonRead.String(vDescription) : null,
        };
    }

    internal static AccessRuleResult ReadAccessRuleResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "AccessRuleResult");
        JsonRead.RequireDenialReason(value);
        return new AccessRuleResult(
            outcome: new AccessRuleOutcome(JsonRead.String(value.GetProperty("outcome"))),
            rule: ReadRuleReference(value.GetProperty("rule")),
            name: JsonRead.String(value.GetProperty("name")))
        {
            Reason = JsonRead.Present(value, "reason", out var vReason) ? JsonRead.String(vReason) : null,
            ModernizedFrom = JsonRead.Present(value, "modernizedFrom", out var vModernizedFrom) ? JsonRead.ElementList(vModernizedFrom, item0 => ReadConceptModernization(item0)) : null,
        };
    }

    internal static AccessRules ReadAccessRules(JsonElement value)
    {
        JsonRead.RequireObject(value, "AccessRules");
        return new AccessRules(
            rules: JsonRead.ElementList(value.GetProperty("rules"), item0 => ReadAccessRuleDescription(item0)))
        {
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
        };
    }

    internal static AggregateExplanation ReadAggregateExplanation(JsonElement value)
    {
        JsonRead.RequireObject(value, "AggregateExplanation");
        return new AggregateExplanation(
            categoryId: JsonRead.String(value.GetProperty("categoryId")),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            Concepts = JsonRead.Present(value, "concepts", out var vConcepts) ? JsonRead.ElementList(vConcepts, item0 => JsonRead.String(item0)) : null,
            LeftOut = JsonRead.Present(value, "leftOut", out var vLeftOut) ? JsonRead.ElementList(vLeftOut, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static AggregateResult ReadAggregateResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "AggregateResult");
        return new AggregateResult(
            assertions: JsonRead.ElementList(value.GetProperty("assertions"), item0 => ReadAssertion(item0)),
            rendered: JsonRead.String(value.GetProperty("rendered")),
            valid: JsonRead.Boolean(value.GetProperty("valid")),
            errors: JsonRead.ElementList(value.GetProperty("errors"), item0 => ReadValidationError(item0)),
            warnings: JsonRead.ElementList(value.GetProperty("warnings"), item0 => ReadWarning(item0)),
            appliedFixes: JsonRead.ElementList(value.GetProperty("appliedFixes"), item0 => ReadChange(item0)),
            notices: JsonRead.ElementList(value.GetProperty("notices"), item0 => ReadNotice(item0)))
        {
            Explanations = JsonRead.Present(value, "explanations", out var vExplanations) ? JsonRead.ElementList(vExplanations, item0 => ReadAggregateExplanation(item0)) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static ArtifactReference ReadArtifactReference(JsonElement value)
    {
        JsonRead.RequireObject(value, "ArtifactReference");
        return new ArtifactReference(
            kind: new ArtifactKind(JsonRead.String(value.GetProperty("kind"))),
            id: JsonRead.String(value.GetProperty("id")),
            version: JsonRead.String(value.GetProperty("version")))
        {
            Digest = JsonRead.Present(value, "digest", out var vDigest) ? JsonRead.String(vDigest) : null,
        };
    }

    internal static Assertion ReadAssertion(JsonElement value)
    {
        JsonRead.RequireObject(value, "Assertion");
        return new Assertion(
            categoryId: JsonRead.String(value.GetProperty("categoryId")),
            conceptId: JsonRead.String(value.GetProperty("conceptId")),
            confidence: new AssertionConfidence(JsonRead.String(value.GetProperty("confidence"))),
            source: JsonRead.String(value.GetProperty("source")))
        {
            SourceRule = JsonRead.Present(value, "sourceRule", out var vSourceRule) ? JsonRead.String(vSourceRule) : null,
            SourceCode = JsonRead.Present(value, "sourceCode", out var vSourceCode) ? JsonRead.String(vSourceCode) : null,
            Value = JsonRead.Present(value, "value", out var vValue) ? JsonRead.String(vValue) : null,
            ReplacedConceptId = JsonRead.Present(value, "replacedConceptId", out var vReplacedConceptId) ? JsonRead.String(vReplacedConceptId) : null,
            Refused = JsonRead.Present(value, "refused", out var vRefused) ? JsonRead.Boolean(vRefused) : null,
        };
    }

    internal static AssertionReference ReadAssertionReference(JsonElement value)
    {
        JsonRead.RequireObject(value, "AssertionReference");
        return new AssertionReference(
            categoryId: JsonRead.String(value.GetProperty("categoryId")),
            conceptId: JsonRead.String(value.GetProperty("conceptId")))
        {
            Value = JsonRead.Present(value, "value", out var vValue) ? JsonRead.String(vValue) : null,
        };
    }

    internal static AssertionSupport ReadAssertionSupport(JsonElement value)
    {
        JsonRead.RequireObject(value, "AssertionSupport");
        return new AssertionSupport(
            supportId: JsonRead.String(value.GetProperty("supportId")),
            assertion: ReadAssertionReference(value.GetProperty("assertion")),
            rules: JsonRead.ElementList(value.GetProperty("rules"), item0 => ReadRuleReference(item0)),
            evidence: JsonRead.ElementList(value.GetProperty("evidence"), item0 => ReadContentEvidenceSpan(item0)),
            factReferences: JsonRead.ElementList(value.GetProperty("factReferences"), item0 => ReadGuideFactReference(item0)));
    }

    internal static AssessmentLimitation ReadAssessmentLimitation(JsonElement value)
    {
        JsonRead.RequireObject(value, "AssessmentLimitation");
        return new AssessmentLimitation(
            code: JsonRead.String(value.GetProperty("code")),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            Scope = JsonRead.Present(value, "scope", out var vScope) ? JsonRead.String(vScope) : null,
        };
    }

    internal static CalendarDateValueEncoding ReadCalendarDateValueEncoding(JsonElement value)
    {
        JsonRead.RequireObject(value, "CalendarDateValueEncoding");
        return new CalendarDateValueEncoding(
            type: JsonRead.String(value.GetProperty("type")),
            canonical: JsonRead.String(value.GetProperty("canonical")),
            accepts: JsonRead.ElementList(value.GetProperty("accepts"), item0 => new CalendarDateSpelling(JsonRead.String(item0))))
        {
            Views = JsonRead.Present(value, "views", out var vViews) ? JsonRead.Map(vViews, item0 => new CalendarDateSpelling(JsonRead.String(item0))) : null,
        };
    }

    internal static CategoryView ReadCategoryView(JsonElement value)
    {
        JsonRead.RequireObject(value, "CategoryView");
        return new CategoryView(
            id: JsonRead.String(value.GetProperty("id")),
            label: JsonRead.String(value.GetProperty("label")),
            required: JsonRead.Boolean(value.GetProperty("required")))
        {
            Single = JsonRead.Present(value, "single", out var vSingle) ? JsonRead.Boolean(vSingle) : null,
            Sort = JsonRead.Present(value, "sort", out var vSort) ? JsonRead.ElementList(vSort, item0 => new SortType(JsonRead.String(item0))) : null,
            PositionOverrides = JsonRead.Present(value, "positionOverrides", out var vPositionOverrides) ? JsonRead.Map(vPositionOverrides, item0 => JsonRead.Number(item0)) : null,
            Scopes = JsonRead.Present(value, "scopes", out var vScopes) ? JsonRead.ElementList(vScopes, item0 => JsonRead.String(item0)) : null,
            Position = JsonRead.Present(value, "position", out var vPosition) ? JsonRead.Number(vPosition) : null,
            HierarchyRoot = JsonRead.Present(value, "hierarchyRoot", out var vHierarchyRoot) ? JsonRead.Boolean(vHierarchyRoot) : null,
            DefaultConcept = JsonRead.Present(value, "defaultConcept", out var vDefaultConcept) ? JsonRead.String(vDefaultConcept) : null,
        };
    }

    internal static Change ReadChange(JsonElement value)
    {
        JsonRead.RequireObject(value, "Change");
        return new Change(
            kind: JsonRead.String(value.GetProperty("kind")),
            action: new ChangeAction(JsonRead.String(value.GetProperty("action"))),
            message: JsonRead.String(value.GetProperty("message")))
        {
            RuleId = JsonRead.Present(value, "ruleId", out var vRuleId) ? JsonRead.String(vRuleId) : null,
            Adds = JsonRead.Present(value, "adds", out var vAdds) ? JsonRead.ElementList(vAdds, item0 => ReadAssertionReference(item0)) : null,
            Removes = JsonRead.Present(value, "removes", out var vRemoves) ? JsonRead.ElementList(vRemoves, item0 => ReadAssertionReference(item0)) : null,
            TriggerConceptIds = JsonRead.Present(value, "triggerConceptIds", out var vTriggerConceptIds) ? JsonRead.ElementList(vTriggerConceptIds, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static CheckCoverageResult ReadCheckCoverageResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "CheckCoverageResult");
        return new CheckCoverageResult(
            covered: JsonRead.Boolean(value.GetProperty("covered")),
            missing: JsonRead.ElementList(value.GetProperty("missing"), item0 => ReadAssertion(item0)),
            missingLabels: JsonRead.ElementList(value.GetProperty("missingLabels"), item0 => JsonRead.String(item0)),
            excess: JsonRead.ElementList(value.GetProperty("excess"), item0 => ReadAssertion(item0)),
            excessLabels: JsonRead.ElementList(value.GetProperty("excessLabels"), item0 => JsonRead.String(item0)),
            rendered: JsonRead.String(value.GetProperty("rendered")))
        {
            Explanations = JsonRead.Present(value, "explanations", out var vExplanations) ? JsonRead.ElementList(vExplanations, item0 => ReadAggregateExplanation(item0)) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
            Refusals = JsonRead.Present(value, "refusals", out var vRefusals) ? JsonRead.ElementList(vRefusals, item0 => ReadValidationError(item0)) : null,
        };
    }

    internal static CompositeEncodingField ReadCompositeEncodingField(JsonElement value)
    {
        JsonRead.RequireObject(value, "CompositeEncodingField");
        return new CompositeEncodingField(
            name: JsonRead.String(value.GetProperty("name")),
            type: new CompositeEncodingFieldType(JsonRead.String(value.GetProperty("type"))))
        {
            Required = JsonRead.Present(value, "required", out var vRequired) ? JsonRead.Boolean(vRequired) : null,
            Prefix = JsonRead.Present(value, "prefix", out var vPrefix) ? JsonRead.String(vPrefix) : null,
            Suffix = JsonRead.Present(value, "suffix", out var vSuffix) ? JsonRead.String(vSuffix) : null,
            Concepts = JsonRead.Present(value, "concepts", out var vConcepts) ? JsonRead.ElementList(vConcepts, item0 => JsonRead.String(item0)) : null,
            View = JsonRead.Present(value, "view", out var vView) ? JsonRead.String(vView) : null,
        };
    }

    internal static CompositeValueEncoding ReadCompositeValueEncoding(JsonElement value)
    {
        JsonRead.RequireObject(value, "CompositeValueEncoding");
        return new CompositeValueEncoding(
            type: JsonRead.String(value.GetProperty("type")),
            fields: JsonRead.ElementList(value.GetProperty("fields"), item0 => ReadCompositeEncodingField(item0)))
        {
            Separator = JsonRead.Present(value, "separator", out var vSeparator) ? JsonRead.String(vSeparator) : null,
        };
    }

    internal static ConceptColor ReadConceptColor(JsonElement value)
    {
        JsonRead.RequireObject(value, "ConceptColor");
        return new ConceptColor(
            background: JsonRead.String(value.GetProperty("background")),
            text: JsonRead.String(value.GetProperty("text")));
    }

    internal static ConceptDescription ReadConceptDescription(JsonElement value)
    {
        JsonRead.RequireObject(value, "ConceptDescription");
        return new ConceptDescription(
            conceptId: JsonRead.String(value.GetProperty("conceptId")),
            categoryId: JsonRead.String(value.GetProperty("categoryId")),
            name: JsonRead.String(value.GetProperty("name")),
            lines: JsonRead.ElementList(value.GetProperty("lines"), item0 => JsonRead.String(item0)))
        {
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
            ViewsMarking = JsonRead.Present(value, "viewsMarking", out var vViewsMarking) ? JsonRead.String(vViewsMarking) : null,
            MembersMarking = JsonRead.Present(value, "membersMarking", out var vMembersMarking) ? JsonRead.String(vMembersMarking) : null,
            Definition = JsonRead.Present(value, "definition", out var vDefinition) ? JsonRead.String(vDefinition) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Rules = JsonRead.Present(value, "rules", out var vRules) ? JsonRead.ElementList(vRules, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static ConceptModernization ReadConceptModernization(JsonElement value)
    {
        JsonRead.RequireObject(value, "ConceptModernization");
        return new ConceptModernization(
            conceptId: JsonRead.String(value.GetProperty("conceptId")),
            replacedConceptId: JsonRead.String(value.GetProperty("replacedConceptId")),
            conceptDisplay: JsonRead.String(value.GetProperty("conceptDisplay")),
            replacedConceptDisplay: JsonRead.String(value.GetProperty("replacedConceptDisplay")));
    }

    internal static ConceptNotice ReadConceptNotice(JsonElement value)
    {
        JsonRead.RequireObject(value, "ConceptNotice");
        return new ConceptNotice(
            type: new ConceptNoticeType(JsonRead.String(value.GetProperty("type"))),
            required: JsonRead.Boolean(value.GetProperty("required")),
            text: JsonRead.String(value.GetProperty("text")))
        {
            Views = JsonRead.Present(value, "views", out var vViews) ? JsonRead.Map(vViews, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static ConceptSuggestion ReadConceptSuggestion(JsonElement value)
    {
        JsonRead.RequireObject(value, "ConceptSuggestion");
        return new ConceptSuggestion(
            kind: JsonRead.String(value.GetProperty("kind")),
            conceptId: JsonRead.String(value.GetProperty("conceptId")),
            categoryId: JsonRead.String(value.GetProperty("categoryId")),
            label: JsonRead.String(value.GetProperty("label")),
            description: JsonRead.String(value.GetProperty("description")),
            name: JsonRead.String(value.GetProperty("name")),
            views: JsonRead.Map(value.GetProperty("views"), item0 => JsonRead.String(item0)),
            group: JsonRead.String(value.GetProperty("group")),
            selected: JsonRead.Boolean(value.GetProperty("selected")),
            order: JsonRead.Integer(value.GetProperty("order")))
        {
            Depth = JsonRead.Present(value, "depth", out var vDepth) ? JsonRead.Integer(vDepth) : null,
            Source = JsonRead.Present(value, "source", out var vSource) ? new SuggestionSource(JsonRead.String(vSource)) : null,
            Gated = JsonRead.Present(value, "gated", out var vGated) ? JsonRead.Boolean(vGated) : null,
            Requires = JsonRead.Present(value, "requires", out var vRequires) ? JsonRead.ElementList(vRequires, item0 => ReadSuggestionRequirement(item0)) : null,
        };
    }

    internal static ConceptView ReadConceptView(JsonElement value)
    {
        JsonRead.RequireObject(value, "ConceptView");
        return new ConceptView(
            id: JsonRead.String(value.GetProperty("id")),
            name: JsonRead.String(value.GetProperty("name")),
            views: JsonRead.Map(value.GetProperty("views"), item0 => JsonRead.String(item0)),
            aliases: JsonRead.ElementList(value.GetProperty("aliases"), item0 => JsonRead.String(item0)),
            categories: JsonRead.ElementList(value.GetProperty("categories"), item0 => JsonRead.String(item0)),
            parents: JsonRead.ElementList(value.GetProperty("parents"), item0 => JsonRead.String(item0)),
            position: JsonRead.Number(value.GetProperty("position")))
        {
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
            ViewsMarking = JsonRead.Present(value, "viewsMarking", out var vViewsMarking) ? JsonRead.String(vViewsMarking) : null,
            MembersMarking = JsonRead.Present(value, "membersMarking", out var vMembersMarking) ? JsonRead.String(vMembersMarking) : null,
            Color = JsonRead.Present(value, "color", out var vColor) ? ReadConceptColor(vColor) : null,
            Rank = JsonRead.Present(value, "rank", out var vRank) ? JsonRead.Number(vRank) : null,
            Tier = JsonRead.Present(value, "tier", out var vTier) ? JsonRead.String(vTier) : null,
            Members = JsonRead.Present(value, "members", out var vMembers) ? JsonRead.ElementList(vMembers, item0 => JsonRead.String(item0)) : null,
            Scopes = JsonRead.Present(value, "scopes", out var vScopes) ? JsonRead.ElementList(vScopes, item0 => JsonRead.String(item0)) : null,
            Deprecated = JsonRead.Present(value, "deprecated", out var vDeprecated) ? JsonRead.Boolean(vDeprecated) : null,
            DeprecatedMessage = JsonRead.Present(value, "deprecatedMessage", out var vDeprecatedMessage) ? JsonRead.String(vDeprecatedMessage) : null,
            DeprecatedReplacement = JsonRead.Present(value, "deprecatedReplacement", out var vDeprecatedReplacement) ? JsonRead.String(vDeprecatedReplacement) : null,
            Definition = JsonRead.Present(value, "definition", out var vDefinition) ? JsonRead.String(vDefinition) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Notices = JsonRead.Present(value, "notices", out var vNotices) ? JsonRead.ElementList(vNotices, item0 => ReadConceptNotice(item0)) : null,
            RulesReferencing = JsonRead.Present(value, "rulesReferencing", out var vRulesReferencing) ? JsonRead.ElementList(vRulesReferencing, item0 => JsonRead.String(item0)) : null,
            TextInput = JsonRead.Present(value, "textInput", out var vTextInput) ? ReadConceptTextInput(vTextInput) : null,
        };
    }

    internal static ConditionResult ReadConditionResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ConditionResult");
        return new ConditionResult(
            name: JsonRead.String(value.GetProperty("name")),
            outcome: new ConditionOutcome(JsonRead.String(value.GetProperty("outcome"))));
    }

    internal static ContentEvidenceSpan ReadContentEvidenceSpan(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContentEvidenceSpan");
        return new ContentEvidenceSpan(
            start: JsonRead.Integer(value.GetProperty("start")),
            end: JsonRead.Integer(value.GetProperty("end")),
            offsetEncoding: JsonRead.String(value.GetProperty("offsetEncoding")),
            rule: ReadRuleReference(value.GetProperty("rule")))
        {
            Matched = JsonRead.Present(value, "matched", out var vMatched) ? JsonRead.String(vMatched) : null,
        };
    }

    internal static ContextAccessDecisionResult ReadContextAccessDecisionResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextAccessDecisionResult");
        return new ContextAccessDecisionResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadAccessDecision(value.GetProperty("result")));
    }

    internal static ContextAccessRequirementsResult ReadContextAccessRequirementsResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextAccessRequirementsResult");
        return new ContextAccessRequirementsResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadAccessRequirementsDescription(value.GetProperty("result")));
    }

    internal static ContextComponentDescriptor ReadContextComponentDescriptor(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextComponentDescriptor");
        return new ContextComponentDescriptor(
            id: JsonRead.String(value.GetProperty("id")),
            version: JsonRead.String(value.GetProperty("version")),
            resolvedVersion: JsonRead.String(value.GetProperty("resolvedVersion")))
        {
            Layers = JsonRead.Present(value, "layers", out var vLayers) ? JsonRead.ElementList(vLayers, item0 => ReadContextComponentDescriptor(item0)) : null,
        };
    }

    internal static ContextCrosswalkCandidate ReadContextCrosswalkCandidate(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextCrosswalkCandidate");
        return new ContextCrosswalkCandidate(
            id: JsonRead.String(value.GetProperty("id")),
            disposition: new CrosswalkDisposition(JsonRead.String(value.GetProperty("disposition"))),
            trigger: JsonRead.String(value.GetProperty("trigger")),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            Mappings = JsonRead.Present(value, "mappings", out var vMappings) ? JsonRead.ElementList(vMappings, item0 => ReadCrosswalkMapping(item0)) : null,
            Targets = JsonRead.Present(value, "targets", out var vTargets) ? JsonRead.ElementList(vTargets, item0 => JsonRead.String(item0)) : null,
            Authority = JsonRead.Present(value, "authority", out var vAuthority) ? JsonRead.String(vAuthority) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
        };
    }

    internal static ContextCrosswalkDescriptor ReadContextCrosswalkDescriptor(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextCrosswalkDescriptor");
        return new ContextCrosswalkDescriptor(
            id: JsonRead.String(value.GetProperty("id")),
            version: JsonRead.String(value.GetProperty("version")),
            name: JsonRead.String(value.GetProperty("name")),
            source: JsonRead.String(value.GetProperty("source")),
            target: JsonRead.String(value.GetProperty("target")),
            mappings: JsonRead.ElementList(value.GetProperty("mappings"), item0 => ReadCrosswalkMapping(item0)),
            selections: JsonRead.ElementList(value.GetProperty("selections"), item0 => ReadContextCrosswalkSelection(item0)))
        {
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
        };
    }

    internal static ContextCrosswalkSelection ReadContextCrosswalkSelection(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextCrosswalkSelection");
        return new ContextCrosswalkSelection(
            id: JsonRead.String(value.GetProperty("id")),
            strategy: new CrosswalkSelectionStrategy(JsonRead.String(value.GetProperty("strategy"))),
            candidates: JsonRead.ElementList(value.GetProperty("candidates"), item0 => ReadContextCrosswalkCandidate(item0)));
    }

    internal static ContextCrosswalkTranslationResult ReadContextCrosswalkTranslationResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextCrosswalkTranslationResult");
        return new ContextCrosswalkTranslationResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadCrosswalkTranslationResult(value.GetProperty("result")));
    }

    internal static ContextDescription ReadContextDescription(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextDescription");
        return new ContextDescription(
            id: JsonRead.String(value.GetProperty("id")),
            version: JsonRead.String(value.GetProperty("version")),
            scheme: ReadContextComponentDescriptor(value.GetProperty("scheme")),
            schemes: JsonRead.ElementList(value.GetProperty("schemes"), item0 => ReadContextSchemeDescriptor(item0)))
        {
            Description = JsonRead.Present(value, "description", out var vDescription) ? JsonRead.String(vDescription) : null,
            Guides = JsonRead.Present(value, "guides", out var vGuides) ? JsonRead.ElementList(vGuides, item0 => ReadContextComponentDescriptor(item0)) : null,
            Access = JsonRead.Present(value, "access", out var vAccess) ? ReadContextComponentDescriptor(vAccess) : null,
            Crosswalks = JsonRead.Present(value, "crosswalks", out var vCrosswalks) ? JsonRead.ElementList(vCrosswalks, item0 => ReadContextComponentDescriptor(item0)) : null,
        };
    }

    internal static ContextDocumentAuditResult ReadContextDocumentAuditResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextDocumentAuditResult");
        return new ContextDocumentAuditResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadDocumentAuditReport(value.GetProperty("result")),
            responseProjection: ReadDocumentResponseProjection(value.GetProperty("responseProjection")));
    }

    internal static ContextDocumentDecisionResult ReadContextDocumentDecisionResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextDocumentDecisionResult");
        return new ContextDocumentDecisionResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadDocumentDecisionResult(value.GetProperty("result")),
            responseProjection: ReadDocumentResponseProjection(value.GetProperty("responseProjection")));
    }

    internal static ContextGuideEvaluationResult ReadContextGuideEvaluationResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextGuideEvaluationResult");
        return new ContextGuideEvaluationResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadEvaluationResult(value.GetProperty("result")));
    }

    internal static ContextGuideScanResult ReadContextGuideScanResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextGuideScanResult");
        return new ContextGuideScanResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: JsonRead.ElementList(value.GetProperty("result"), item0 => ReadGuideScanResult(item0)));
    }

    internal static ContextGuideViewResult ReadContextGuideViewResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextGuideViewResult");
        return new ContextGuideViewResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadGuideStructuralView(value.GetProperty("result")));
    }

    internal static ContextList ReadContextList(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextList");
        return new ContextList(
            contexts: JsonRead.ElementList(value.GetProperty("contexts"), item0 => JsonRead.String(item0)));
    }

    internal static ContextResolution ReadContextResolution(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextResolution");
        return new ContextResolution(
            contextId: JsonRead.String(value.GetProperty("contextId")),
            resolvedVersion: JsonRead.String(value.GetProperty("resolvedVersion")),
            artifacts: JsonRead.ElementList(value.GetProperty("artifacts"), item0 => ReadArtifactReference(item0)))
        {
            RequestedVersion = JsonRead.Present(value, "requestedVersion", out var vRequestedVersion) ? JsonRead.String(vRequestedVersion) : null,
        };
    }

    internal static ContextSchemeAggregateResult ReadContextSchemeAggregateResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeAggregateResult");
        return new ContextSchemeAggregateResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadAggregateResult(value.GetProperty("result")));
    }

    internal static ContextSchemeConceptDescriptionResult ReadContextSchemeConceptDescriptionResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeConceptDescriptionResult");
        return new ContextSchemeConceptDescriptionResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadConceptDescription(value.GetProperty("result")));
    }

    internal static ContextSchemeCoverageResult ReadContextSchemeCoverageResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeCoverageResult");
        return new ContextSchemeCoverageResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadCheckCoverageResult(value.GetProperty("result")));
    }

    internal static ContextSchemeDescriptor ReadContextSchemeDescriptor(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeDescriptor");
        JsonRead.RequireRoles(value);
        return new ContextSchemeDescriptor(
            selector: JsonRead.String(value.GetProperty("selector")),
            id: JsonRead.String(value.GetProperty("id")),
            version: JsonRead.String(value.GetProperty("version")),
            roles: JsonRead.ElementList(value.GetProperty("roles"), item0 => new ContextSchemeRole(JsonRead.String(item0))));
    }

    internal static ContextSchemeDiffResult ReadContextSchemeDiffResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeDiffResult");
        return new ContextSchemeDiffResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadDiffResult(value.GetProperty("result")));
    }

    internal static ContextSchemeExplainResult ReadContextSchemeExplainResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeExplainResult");
        return new ContextSchemeExplainResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadExplanationTrace(value.GetProperty("result")));
    }

    internal static ContextSchemeNoticesResult ReadContextSchemeNoticesResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeNoticesResult");
        return new ContextSchemeNoticesResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: JsonRead.ElementList(value.GetProperty("result"), item0 => ReadNotice(item0)));
    }

    internal static ContextSchemeProcessResult ReadContextSchemeProcessResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeProcessResult");
        return new ContextSchemeProcessResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadProcessResult(value.GetProperty("result")));
    }

    internal static ContextSchemeRenderResult ReadContextSchemeRenderResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeRenderResult");
        return new ContextSchemeRenderResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadRenderResult(value.GetProperty("result")));
    }

    internal static ContextSchemeScanResult ReadContextSchemeScanResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeScanResult");
        return new ContextSchemeScanResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadScanOutcome(value.GetProperty("result")));
    }

    internal static ContextSchemeSuggestForCategoriesResult ReadContextSchemeSuggestForCategoriesResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeSuggestForCategoriesResult");
        return new ContextSchemeSuggestForCategoriesResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: JsonRead.Map(value.GetProperty("result"), item0 => ReadSuggestResult(item0)));
    }

    internal static ContextSchemeSuggestResult ReadContextSchemeSuggestResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeSuggestResult");
        return new ContextSchemeSuggestResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadSuggestResult(value.GetProperty("result")));
    }

    internal static ContextSchemeValidateResult ReadContextSchemeValidateResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeValidateResult");
        return new ContextSchemeValidateResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadValidateResult(value.GetProperty("result")));
    }

    internal static ContextSchemeViewResult ReadContextSchemeViewResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextSchemeViewResult");
        return new ContextSchemeViewResult(
            resolution: ReadContextResolution(value.GetProperty("resolution")),
            result: ReadSchemeStructuralView(value.GetProperty("result")));
    }

    internal static ContextVersions ReadContextVersions(JsonElement value)
    {
        JsonRead.RequireObject(value, "ContextVersions");
        return new ContextVersions(
            id: JsonRead.String(value.GetProperty("id")),
            versions: JsonRead.ElementList(value.GetProperty("versions"), item0 => JsonRead.String(item0)));
    }

    internal static CrosswalkCompletedTranslationResult ReadCrosswalkCompletedTranslationResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "CrosswalkCompletedTranslationResult");
        return new CrosswalkCompletedTranslationResult(
            crosswalk: ReadArtifactReference(value.GetProperty("crosswalk")),
            sourceScheme: ReadArtifactReference(value.GetProperty("sourceScheme")),
            targetScheme: ReadArtifactReference(value.GetProperty("targetScheme")),
            source: ReadValidateResult(value.GetProperty("source")),
            outcomes: JsonRead.ElementList(value.GetProperty("outcomes"), item0 => ReadCrosswalkOutcome(item0)),
            selections: JsonRead.ElementList(value.GetProperty("selections"), item0 => ReadCrosswalkSelectionOutcome(item0)),
            target: ReadValidateResult(value.GetProperty("target")),
            status: new CrosswalkCompletedTranslationStatus(JsonRead.String(value.GetProperty("status"))));
    }

    internal static CrosswalkDescription ReadCrosswalkDescription(JsonElement value)
    {
        JsonRead.RequireObject(value, "CrosswalkDescription");
        return new CrosswalkDescription(
            crosswalks: JsonRead.ElementList(value.GetProperty("crosswalks"), item0 => ReadContextCrosswalkDescriptor(item0)));
    }

    internal static CrosswalkForbidMatch ReadCrosswalkForbidMatch(JsonElement value) =>
        JsonRead.String(value.GetProperty("kind")) switch
        {
            "mapping" => ReadCrosswalkMappingForbidMatch(value),
            "selection-candidate" => ReadCrosswalkSelectionForbidMatch(value),
            _ => throw new JsonException("Unexpected kind for CrosswalkForbidMatch."),
        };

    internal static CrosswalkForbiddenTranslationResult ReadCrosswalkForbiddenTranslationResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "CrosswalkForbiddenTranslationResult");
        return new CrosswalkForbiddenTranslationResult(
            crosswalk: ReadArtifactReference(value.GetProperty("crosswalk")),
            sourceScheme: ReadArtifactReference(value.GetProperty("sourceScheme")),
            targetScheme: ReadArtifactReference(value.GetProperty("targetScheme")),
            source: ReadValidateResult(value.GetProperty("source")),
            outcomes: JsonRead.ElementList(value.GetProperty("outcomes"), item0 => ReadCrosswalkOutcome(item0)),
            selections: JsonRead.ElementList(value.GetProperty("selections"), item0 => ReadCrosswalkSelectionOutcome(item0)),
            forbiddenBy: JsonRead.ElementList(value.GetProperty("forbiddenBy"), item0 => ReadCrosswalkForbidMatch(item0)),
            status: JsonRead.String(value.GetProperty("status")));
    }

    internal static CrosswalkMapping ReadCrosswalkMapping(JsonElement value)
    {
        JsonRead.RequireObject(value, "CrosswalkMapping");
        return new CrosswalkMapping(
            id: JsonRead.String(value.GetProperty("id")),
            source: JsonRead.String(value.GetProperty("source")),
            disposition: new CrosswalkDisposition(JsonRead.String(value.GetProperty("disposition"))),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            Targets = JsonRead.Present(value, "targets", out var vTargets) ? JsonRead.ElementList(vTargets, item0 => JsonRead.String(item0)) : null,
            Authority = JsonRead.Present(value, "authority", out var vAuthority) ? JsonRead.String(vAuthority) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
        };
    }

    internal static CrosswalkMappingForbidMatch ReadCrosswalkMappingForbidMatch(JsonElement value)
    {
        JsonRead.RequireObject(value, "CrosswalkMappingForbidMatch");
        return new CrosswalkMappingForbidMatch(
            kind: JsonRead.String(value.GetProperty("kind")),
            mappingId: JsonRead.String(value.GetProperty("mappingId")),
            source: ReadAssertionReference(value.GetProperty("source")),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            Authority = JsonRead.Present(value, "authority", out var vAuthority) ? JsonRead.String(vAuthority) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
        };
    }

    internal static CrosswalkOutcome ReadCrosswalkOutcome(JsonElement value)
    {
        JsonRead.RequireObject(value, "CrosswalkOutcome");
        return new CrosswalkOutcome(
            source: ReadAssertionReference(value.GetProperty("source")),
            disposition: JsonRead.String(value.GetProperty("disposition")),
            targets: JsonRead.ElementList(value.GetProperty("targets"), item0 => ReadAssertionReference(item0)),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            MappingId = JsonRead.Present(value, "mappingId", out var vMappingId) ? JsonRead.String(vMappingId) : null,
            Authority = JsonRead.Present(value, "authority", out var vAuthority) ? JsonRead.String(vAuthority) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
        };
    }

    internal static CrosswalkSelectionForbidMatch ReadCrosswalkSelectionForbidMatch(JsonElement value)
    {
        JsonRead.RequireObject(value, "CrosswalkSelectionForbidMatch");
        return new CrosswalkSelectionForbidMatch(
            kind: JsonRead.String(value.GetProperty("kind")),
            selectionId: JsonRead.String(value.GetProperty("selectionId")),
            candidateId: JsonRead.String(value.GetProperty("candidateId")),
            sources: JsonRead.ElementList(value.GetProperty("sources"), item0 => ReadAssertionReference(item0)),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            Authority = JsonRead.Present(value, "authority", out var vAuthority) ? JsonRead.String(vAuthority) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
        };
    }

    internal static CrosswalkSelectionOutcome ReadCrosswalkSelectionOutcome(JsonElement value)
    {
        JsonRead.RequireObject(value, "CrosswalkSelectionOutcome");
        return new CrosswalkSelectionOutcome(
            selectionId: JsonRead.String(value.GetProperty("selectionId")),
            candidateId: JsonRead.String(value.GetProperty("candidateId")),
            disposition: new CrosswalkDisposition(JsonRead.String(value.GetProperty("disposition"))),
            targets: JsonRead.ElementList(value.GetProperty("targets"), item0 => ReadAssertionReference(item0)),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            Authority = JsonRead.Present(value, "authority", out var vAuthority) ? JsonRead.String(vAuthority) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
        };
    }

    internal static CrosswalkTranslationResult ReadCrosswalkTranslationResult(JsonElement value) =>
        JsonRead.String(value.GetProperty("status")) switch
        {
            "complete" => ReadCrosswalkCompletedTranslationResult(value),
            "partial" => ReadCrosswalkCompletedTranslationResult(value),
            "invalid-source" => ReadCrosswalkCompletedTranslationResult(value),
            "forbidden" => ReadCrosswalkForbiddenTranslationResult(value),
            _ => throw new JsonException("Unexpected status for CrosswalkTranslationResult."),
        };

    internal static DiffResult ReadDiffResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "DiffResult");
        return new DiffResult(
            added: JsonRead.ElementList(value.GetProperty("added"), item0 => ReadAssertion(item0)),
            removed: JsonRead.ElementList(value.GetProperty("removed"), item0 => ReadAssertion(item0)),
            common: JsonRead.ElementList(value.GetProperty("common"), item0 => ReadAssertion(item0)));
    }

    internal static DisplayedAssertion ReadDisplayedAssertion(JsonElement value)
    {
        JsonRead.RequireObject(value, "DisplayedAssertion");
        return new DisplayedAssertion(
            assertion: ReadAssertion(value.GetProperty("assertion")),
            display: JsonRead.String(value.GetProperty("display")));
    }

    internal static DocumentAuditReport ReadDocumentAuditReport(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentAuditReport");
        return new DocumentAuditReport(
            markingRequirements: ReadDocumentMarkingRequirements(value.GetProperty("markingRequirements")),
            whole: JsonRead.Present(value, "whole", out var vWhole) ? JsonRead.String(vWhole) : null,
            wholes: JsonRead.ElementList(value.GetProperty("wholes"), item0 => ReadDocumentWholeOccurrence(item0)),
            wholeValidation: JsonRead.Present(value, "wholeValidation", out var vWholeValidation) ? ReadMarkingValidation(vWholeValidation) : null,
            parts: JsonRead.ElementList(value.GetProperty("parts"), item0 => ReadDocumentPartAssessment(item0)),
            wholeCoversParts: JsonRead.Present(value, "wholeCoversParts", out var vWholeCoversParts) ? ReadCheckCoverageResult(vWholeCoversParts) : null,
            unmarkedSpans: JsonRead.ElementList(value.GetProperty("unmarkedSpans"), item0 => ReadDocumentUnmarkedSpan(item0)),
            proceduralFlags: JsonRead.ElementList(value.GetProperty("proceduralFlags"), item0 => JsonRead.String(item0)),
            overallVerdict: new DocumentOverallVerdict(JsonRead.String(value.GetProperty("overallVerdict"))),
            vocabulary: JsonRead.Present(value, "vocabulary", out var vVocabulary) ? JsonRead.Map(vVocabulary, item0 => ReadTerm(item0)) : null,
            documentDigest: JsonRead.String(value.GetProperty("documentDigest")),
            guideAssessment: JsonRead.Present(value, "guideAssessment", out var vGuideAssessment) ? ReadDocumentGuideAssessment(vGuideAssessment) : null,
            limitations: JsonRead.ElementList(value.GetProperty("limitations"), item0 => ReadAssessmentLimitation(item0)));
    }

    internal static DocumentDecisionResult ReadDocumentDecisionResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentDecisionResult");
        return new DocumentDecisionResult(
            recorded: JsonRead.Boolean(value.GetProperty("recorded")),
            record: ReadGuideDecisionRecord(value.GetProperty("record")),
            report: ReadDocumentAuditReport(value.GetProperty("report")));
    }

    internal static DocumentGuideAssessment ReadDocumentGuideAssessment(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentGuideAssessment");
        return new DocumentGuideAssessment(
            status: new GuideCompilationStatus(JsonRead.String(value.GetProperty("status"))),
            guides: JsonRead.ElementList(value.GetProperty("guides"), item0 => ReadGuideSummary(item0)),
            nominationCount: JsonRead.Integer(value.GetProperty("nominationCount")),
            unresolvedCount: JsonRead.Integer(value.GetProperty("unresolvedCount")),
            acceptedCount: JsonRead.Integer(value.GetProperty("acceptedCount")),
            rejectedCount: JsonRead.Integer(value.GetProperty("rejectedCount")),
            evidenceSpanCount: JsonRead.Integer(value.GetProperty("evidenceSpanCount")),
            unitCoverage: JsonRead.ElementList(value.GetProperty("unitCoverage"), item0 => ReadGuideUnitCoverage(item0)),
            determinedRequiredWhole: JsonRead.Present(value, "determinedRequiredWhole", out var vDeterminedRequiredWhole) ? ReadGuideCompiledResult(vDeterminedRequiredWhole) : null,
            projectedRequiredWhole: JsonRead.Present(value, "projectedRequiredWhole", out var vProjectedRequiredWhole) ? ReadGuideCompiledResult(vProjectedRequiredWhole) : null,
            determinedWholeCoverage: JsonRead.Present(value, "determinedWholeCoverage", out var vDeterminedWholeCoverage) ? ReadCheckCoverageResult(vDeterminedWholeCoverage) : null,
            projectedWholeCoverage: JsonRead.Present(value, "projectedWholeCoverage", out var vProjectedWholeCoverage) ? ReadCheckCoverageResult(vProjectedWholeCoverage) : null)
        {
            Evaluation = JsonRead.Present(value, "evaluation", out var vEvaluation) ? ReadGuideContentEvaluation(vEvaluation) : null,
        };
    }

    internal static DocumentMarkingRequirements ReadDocumentMarkingRequirements(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentMarkingRequirements");
        return new DocumentMarkingRequirements(
            whole: JsonRead.Boolean(value.GetProperty("whole")),
            part: JsonRead.Boolean(value.GetProperty("part")))
        {
            WholeCategories = JsonRead.Present(value, "wholeCategories", out var vWholeCategories) ? JsonRead.ElementList(vWholeCategories, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static DocumentPartAssessment ReadDocumentPartAssessment(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentPartAssessment");
        return new DocumentPartAssessment(
            start: JsonRead.Integer(value.GetProperty("start")),
            end: JsonRead.Integer(value.GetProperty("end")),
            marking: JsonRead.String(value.GetProperty("marking")),
            unitId: JsonRead.String(value.GetProperty("unitId")),
            validation: ReadMarkingValidation(value.GetProperty("validation")))
        {
            Text = JsonRead.Present(value, "text", out var vText) ? JsonRead.String(vText) : null,
        };
    }

    internal static DocumentPassage ReadDocumentPassage(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentPassage");
        return new DocumentPassage(
            start: JsonRead.Integer(value.GetProperty("start")),
            end: JsonRead.Integer(value.GetProperty("end")))
        {
            Text = JsonRead.Present(value, "text", out var vText) ? JsonRead.String(vText) : null,
        };
    }

    internal static DocumentResponseCounts ReadDocumentResponseCounts(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentResponseCounts");
        return new DocumentResponseCounts(
            nominations: JsonRead.Integer(value.GetProperty("nominations")),
            evidenceSpans: JsonRead.Integer(value.GetProperty("evidenceSpans")),
            guideUnits: JsonRead.Integer(value.GetProperty("guideUnits")));
    }

    internal static DocumentResponseProjection ReadDocumentResponseProjection(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentResponseProjection");
        return new DocumentResponseProjection(
            profile: new DocumentResponseProfile(JsonRead.String(value.GetProperty("profile"))),
            detailsComplete: JsonRead.Boolean(value.GetProperty("detailsComplete")),
            omittedFields: JsonRead.ElementList(value.GetProperty("omittedFields"), item0 => JsonRead.String(item0)),
            counts: ReadDocumentResponseCounts(value.GetProperty("counts")));
    }

    internal static DocumentUnmarkedSpan ReadDocumentUnmarkedSpan(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentUnmarkedSpan");
        return new DocumentUnmarkedSpan(
            start: JsonRead.Integer(value.GetProperty("start")),
            end: JsonRead.Integer(value.GetProperty("end")),
            unitId: JsonRead.String(value.GetProperty("unitId")))
        {
            Text = JsonRead.Present(value, "text", out var vText) ? JsonRead.String(vText) : null,
        };
    }

    internal static DocumentWholeOccurrence ReadDocumentWholeOccurrence(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentWholeOccurrence");
        return new DocumentWholeOccurrence(
            start: JsonRead.Integer(value.GetProperty("start")),
            end: JsonRead.Integer(value.GetProperty("end")),
            marking: JsonRead.String(value.GetProperty("marking")))
        {
            Surfaces = JsonRead.Present(value, "surfaces", out var vSurfaces) ? JsonRead.ElementList(vSurfaces, item0 => ReadDocumentWholeSurface(item0)) : null,
        };
    }

    internal static DocumentWholeSurface ReadDocumentWholeSurface(JsonElement value)
    {
        JsonRead.RequireObject(value, "DocumentWholeSurface");
        return new DocumentWholeSurface(
            start: JsonRead.Integer(value.GetProperty("start")),
            end: JsonRead.Integer(value.GetProperty("end")),
            scope: JsonRead.String(value.GetProperty("scope")),
            marking: JsonRead.String(value.GetProperty("marking")));
    }

    internal static EachAffix ReadEachAffix(JsonElement value)
    {
        JsonRead.RequireObject(value, "EachAffix");
        return new EachAffix()
        {
            Prefix = JsonRead.Present(value, "prefix", out var vPrefix) ? JsonRead.String(vPrefix) : null,
            Suffix = JsonRead.Present(value, "suffix", out var vSuffix) ? JsonRead.String(vSuffix) : null,
        };
    }

    internal static EmbeddedMarkingStyle ReadEmbeddedMarkingStyle(JsonElement value)
    {
        JsonRead.RequireObject(value, "EmbeddedMarkingStyle");
        return new EmbeddedMarkingStyle(
            pattern: JsonRead.String(value.GetProperty("pattern")),
            template: JsonRead.String(value.GetProperty("template")))
        {
            AutoInsert = JsonRead.Present(value, "autoInsert", out var vAutoInsert) ? JsonRead.String(vAutoInsert) : null,
        };
    }

    internal static ErrorDetail ReadErrorDetail(JsonElement value)
    {
        JsonRead.RequireObject(value, "ErrorDetail");
        return new ErrorDetail()
        {
            Reason = JsonRead.Present(value, "reason", out var vReason) ? JsonRead.String(vReason) : null,
            Field = JsonRead.Present(value, "field", out var vField) ? JsonRead.String(vField) : null,
            Parameter = JsonRead.Present(value, "parameter", out var vParameter) ? JsonRead.String(vParameter) : null,
            Resource = JsonRead.Present(value, "resource", out var vResource) ? ReadErrorResource(vResource) : null,
            Limit = JsonRead.Present(value, "limit", out var vLimit) ? JsonRead.String(vLimit) : null,
        };
    }

    internal static ErrorResponse ReadErrorResponse(JsonElement value)
    {
        JsonRead.RequireObject(value, "ErrorResponse");
        return new ErrorResponse(
            code: JsonRead.String(value.GetProperty("code")),
            message: JsonRead.String(value.GetProperty("message")))
        {
            Detail = JsonRead.Present(value, "detail", out var vDetail) ? ReadErrorDetail(vDetail) : null,
            RetryAfter = JsonRead.Present(value, "retryAfter", out var vRetryAfter) ? JsonRead.Integer(vRetryAfter) : null,
        };
    }

    internal static EvaluationResult ReadEvaluationResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "EvaluationResult");
        return new EvaluationResult(
            selectedRules: JsonRead.ElementList(value.GetProperty("selectedRules"), item0 => ReadGuideRule(item0)),
            activeComputedRules: JsonRead.ElementList(value.GetProperty("activeComputedRules"), item0 => ReadGuideRule(item0)),
            targets: JsonRead.ElementList(value.GetProperty("targets"), item0 => ReadGuideTargetResult(item0)),
            breakdown: JsonRead.ElementList(value.GetProperty("breakdown"), item0 => ReadGuideBreakdownEntry(item0)),
            contributingBreakdown: JsonRead.ElementList(value.GetProperty("contributingBreakdown"), item0 => ReadGuideBreakdownEntry(item0)));
    }

    internal static ExplanationTrace ReadExplanationTrace(JsonElement value)
    {
        JsonRead.RequireObject(value, "ExplanationTrace");
        return new ExplanationTrace(
            input: JsonRead.String(value.GetProperty("input")),
            schemeId: JsonRead.String(value.GetProperty("schemeId")),
            entries: JsonRead.ElementList(value.GetProperty("entries"), item0 => ReadTraceEntry(item0)),
            repairs: JsonRead.ElementList(value.GetProperty("repairs"), item0 => ReadTraceRepair(item0)),
            validationErrors: JsonRead.ElementList(value.GetProperty("validationErrors"), item0 => ReadTraceValidationIssue(item0)),
            inferences: JsonRead.ElementList(value.GetProperty("inferences"), item0 => ReadTraceInference(item0)),
            finalAssertions: JsonRead.ElementList(value.GetProperty("finalAssertions"), item0 => ReadAssertion(item0)),
            rendered: JsonRead.String(value.GetProperty("rendered")))
        {
            Explanations = JsonRead.Present(value, "explanations", out var vExplanations) ? JsonRead.ElementList(vExplanations, item0 => ReadAggregateExplanation(item0)) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static Fix ReadFix(JsonElement value)
    {
        JsonRead.RequireObject(value, "Fix");
        return new Fix(
            message: JsonRead.String(value.GetProperty("message")),
            rendered: JsonRead.String(value.GetProperty("rendered")),
            keeps: JsonRead.ElementList(value.GetProperty("keeps"), item0 => ReadAssertionReference(item0)),
            adds: JsonRead.ElementList(value.GetProperty("adds"), item0 => ReadAssertionReference(item0)),
            removes: JsonRead.ElementList(value.GetProperty("removes"), item0 => ReadAssertionReference(item0)),
            resolves: JsonRead.ElementList(value.GetProperty("resolves"), item0 => JsonRead.String(item0)))
        {
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static FormatHeaderAssociation ReadFormatHeaderAssociation(JsonElement value)
    {
        JsonRead.RequireObject(value, "FormatHeaderAssociation");
        return new FormatHeaderAssociation(
            concept: JsonRead.String(value.GetProperty("concept")),
            headerCategory: JsonRead.String(value.GetProperty("headerCategory")),
            category: JsonRead.String(value.GetProperty("category")),
            position: new FormatHeaderPosition(JsonRead.String(value.GetProperty("position"))));
    }

    internal static FormatPhrase ReadFormatPhrase(JsonElement value)
    {
        JsonRead.RequireObject(value, "FormatPhrase");
        return new FormatPhrase(
            text: JsonRead.String(value.GetProperty("text")),
            concepts: JsonRead.ElementList(value.GetProperty("concepts"), item0 => ReadAssertionReference(item0)))
        {
            Name = JsonRead.Present(value, "name", out var vName) ? JsonRead.String(vName) : null,
            Definition = JsonRead.Present(value, "definition", out var vDefinition) ? JsonRead.String(vDefinition) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Citation = JsonRead.Present(value, "citation", out var vCitation) ? JsonRead.String(vCitation) : null,
        };
    }

    internal static FormatSyntax ReadFormatSyntax(JsonElement value)
    {
        JsonRead.RequireObject(value, "FormatSyntax");
        return new FormatSyntax(
            type: new FormatSyntaxType(JsonRead.String(value.GetProperty("type"))));
    }

    internal static FormatView ReadFormatView(JsonElement value)
    {
        JsonRead.RequireObject(value, "FormatView");
        return new FormatView(
            id: JsonRead.String(value.GetProperty("id")),
            surface: JsonRead.String(value.GetProperty("surface")),
            mode: new RenderFormatMode(JsonRead.String(value.GetProperty("mode"))),
            categoryOrder: JsonRead.ElementList(value.GetProperty("categoryOrder"), item0 => JsonRead.String(item0)))
        {
            OutputView = JsonRead.Present(value, "outputView", out var vOutputView) ? JsonRead.String(vOutputView) : null,
            DefaultFor = JsonRead.Present(value, "defaultFor", out var vDefaultFor) ? JsonRead.ElementList(vDefaultFor, item0 => new ProcessingRole(JsonRead.String(item0))) : null,
            Role = JsonRead.Present(value, "role", out var vRole) ? new ProcessingRole(JsonRead.String(vRole)) : null,
            View = JsonRead.Present(value, "view", out var vView) ? JsonRead.String(vView) : null,
            Prefix = JsonRead.Present(value, "prefix", out var vPrefix) ? JsonRead.String(vPrefix) : null,
            Suffix = JsonRead.Present(value, "suffix", out var vSuffix) ? JsonRead.String(vSuffix) : null,
            Separator = JsonRead.Present(value, "separator", out var vSeparator) ? JsonRead.String(vSeparator) : null,
            CategorySeparators = JsonRead.Present(value, "categorySeparators", out var vCategorySeparators) ? JsonRead.Map(vCategorySeparators, item0 => JsonRead.String(item0)) : null,
            SeparatorBefore = JsonRead.Present(value, "separatorBefore", out var vSeparatorBefore) ? JsonRead.Map(vSeparatorBefore, item0 => JsonRead.String(item0)) : null,
            CategoryViews = JsonRead.Present(value, "categoryViews", out var vCategoryViews) ? JsonRead.Map(vCategoryViews, item0 => JsonRead.String(item0)) : null,
            CategoryTiers = JsonRead.Present(value, "categoryTiers", out var vCategoryTiers) ? JsonRead.Map(vCategoryTiers, item0 => JsonRead.ElementList(item0, item1 => ReadTierComposition(item1))) : null,
            CategoryEach = JsonRead.Present(value, "categoryEach", out var vCategoryEach) ? JsonRead.Map(vCategoryEach, item0 => ReadEachAffix(item0)) : null,
            Headers = JsonRead.Present(value, "headers", out var vHeaders) ? JsonRead.ElementList(vHeaders, item0 => ReadFormatHeaderAssociation(item0)) : null,
            Phrases = JsonRead.Present(value, "phrases", out var vPhrases) ? JsonRead.ElementList(vPhrases, item0 => ReadFormatPhrase(item0)) : null,
            Syntax = JsonRead.Present(value, "syntax", out var vSyntax) ? ReadFormatSyntax(vSyntax) : null,
        };
    }

    internal static GuideActor ReadGuideActor(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideActor");
        return new GuideActor(
            id: JsonRead.String(value.GetProperty("id")),
            name: JsonRead.String(value.GetProperty("name")));
    }

    internal static GuideBasis ReadGuideBasis(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideBasis");
        return new GuideBasis(
            citation: JsonRead.String(value.GetProperty("citation")),
            rule: ReadRuleReference(value.GetProperty("rule")));
    }

    internal static GuideBreakdownEntry ReadGuideBreakdownEntry(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideBreakdownEntry");
        return new GuideBreakdownEntry(
            rule: ReadRuleReference(value.GetProperty("rule")),
            outcome: ReadGuideRuleOutcome(value.GetProperty("outcome")),
            isComputed: JsonRead.Boolean(value.GetProperty("isComputed")),
            wasOverridden: JsonRead.Boolean(value.GetProperty("wasOverridden")))
        {
            OverriddenBy = JsonRead.Present(value, "overriddenBy", out var vOverriddenBy) ? ReadRuleReference(vOverriddenBy) : null,
        };
    }

    internal static GuideCompiledDetail ReadGuideCompiledDetail(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideCompiledDetail");
        return new GuideCompiledDetail(
            evaluation: ReadEvaluationResult(value.GetProperty("evaluation")),
            process: ReadValidateResult(value.GetProperty("process")));
    }

    internal static GuideCompiledResult ReadGuideCompiledResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideCompiledResult");
        return new GuideCompiledResult(
            assertions: JsonRead.ElementList(value.GetProperty("assertions"), item0 => ReadAssertion(item0)),
            rendered: JsonRead.String(value.GetProperty("rendered")),
            valid: JsonRead.Boolean(value.GetProperty("valid")),
            errors: JsonRead.ElementList(value.GetProperty("errors"), item0 => ReadValidationError(item0)),
            warnings: JsonRead.ElementList(value.GetProperty("warnings"), item0 => ReadWarning(item0)),
            surfaces: JsonRead.ElementList(value.GetProperty("surfaces"), item0 => ReadRenderedSurface(item0)),
            basis: JsonRead.ElementList(value.GetProperty("basis"), item0 => ReadGuideBasis(item0)),
            directRules: JsonRead.ElementList(value.GetProperty("directRules"), item0 => ReadRuleReference(item0)),
            computedRules: JsonRead.ElementList(value.GetProperty("computedRules"), item0 => ReadGuideComputedRule(item0)),
            overriddenRules: JsonRead.ElementList(value.GetProperty("overriddenRules"), item0 => ReadRuleReference(item0)),
            supportIds: JsonRead.ElementList(value.GetProperty("supportIds"), item0 => JsonRead.String(item0)))
        {
            Explanations = JsonRead.Present(value, "explanations", out var vExplanations) ? JsonRead.ElementList(vExplanations, item0 => ReadAggregateExplanation(item0)) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
            Detail = JsonRead.Present(value, "detail", out var vDetail) ? ReadGuideCompiledDetail(vDetail) : null,
        };
    }

    internal static GuideComputedRule ReadGuideComputedRule(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideComputedRule");
        return new GuideComputedRule(
            rule: ReadRuleReference(value.GetProperty("rule")),
            activatedBy: JsonRead.ElementList(value.GetProperty("activatedBy"), item0 => ReadRuleReference(item0)));
    }

    internal static GuideContentEvaluation ReadGuideContentEvaluation(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideContentEvaluation");
        return new GuideContentEvaluation(
            documentDigest: JsonRead.String(value.GetProperty("documentDigest")),
            nominations: JsonRead.ElementList(value.GetProperty("nominations"), item0 => ReadGuideNomination(item0)),
            determinations: JsonRead.ElementList(value.GetProperty("determinations"), item0 => ReadGuideFindingDetermination(item0)),
            manualSelections: JsonRead.ElementList(value.GetProperty("manualSelections"), item0 => ReadManualGuideSelection(item0)),
            unresolvedFindingIds: JsonRead.ElementList(value.GetProperty("unresolvedFindingIds"), item0 => JsonRead.String(item0)),
            acceptedFindingIds: JsonRead.ElementList(value.GetProperty("acceptedFindingIds"), item0 => JsonRead.String(item0)),
            rejectedFindingIds: JsonRead.ElementList(value.GetProperty("rejectedFindingIds"), item0 => JsonRead.String(item0)),
            supportCatalog: JsonRead.ElementList(value.GetProperty("supportCatalog"), item0 => ReadAssertionSupport(item0)),
            units: JsonRead.ElementList(value.GetProperty("units"), item0 => ReadGuideUnitEvaluation(item0)),
            limitations: JsonRead.ElementList(value.GetProperty("limitations"), item0 => ReadAssessmentLimitation(item0)));
    }

    internal static GuideDecisionRecord ReadGuideDecisionRecord(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideDecisionRecord");
        return new GuideDecisionRecord(
            decisionDigest: JsonRead.String(value.GetProperty("decisionDigest")),
            decidedAt: JsonRead.String(value.GetProperty("decidedAt")),
            actor: ReadGuideActor(value.GetProperty("actor")),
            findingId: JsonRead.String(value.GetProperty("findingId")),
            decision: new GuideFindingDecision(JsonRead.String(value.GetProperty("decision"))),
            guide: ReadGuideSummary(value.GetProperty("guide")),
            rule: ReadRuleReference(value.GetProperty("rule")),
            ruleName: JsonRead.String(value.GetProperty("ruleName")),
            passageText: JsonRead.String(value.GetProperty("passageText")),
            passageTruncated: JsonRead.Boolean(value.GetProperty("passageTruncated")),
            evidence: JsonRead.ElementList(value.GetProperty("evidence"), item0 => ReadContentEvidenceSpan(item0)),
            documentDigest: JsonRead.String(value.GetProperty("documentDigest")),
            result: JsonRead.Present(value, "result", out var vResult) ? ReadGuideDecisionResult(vResult) : null)
        {
            Reason = JsonRead.Present(value, "reason", out var vReason) ? JsonRead.String(vReason) : null,
            ProposalOrigin = JsonRead.Present(value, "proposalOrigin", out var vProposalOrigin) ? new DecisionProposalOrigin(JsonRead.String(vProposalOrigin)) : null,
            Reference = JsonRead.Present(value, "reference", out var vReference) ? JsonRead.String(vReference) : null,
            DocumentDate = JsonRead.Present(value, "documentDate", out var vDocumentDate) ? JsonRead.String(vDocumentDate) : null,
        };
    }

    internal static GuideDecisionResult ReadGuideDecisionResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideDecisionResult");
        return new GuideDecisionResult(
            rendered: JsonRead.String(value.GetProperty("rendered")),
            assertions: JsonRead.ElementList(value.GetProperty("assertions"), item0 => ReadAssertionReference(item0)),
            surfaces: JsonRead.ElementList(value.GetProperty("surfaces"), item0 => ReadRenderedSurface(item0)),
            basis: JsonRead.ElementList(value.GetProperty("basis"), item0 => ReadGuideBasis(item0)))
        {
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static GuideDeterminationInput ReadGuideDeterminationInput(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideDeterminationInput");
        return new GuideDeterminationInput(
            findings: JsonRead.ElementList(value.GetProperty("findings"), item0 => ReadGuideFindingDetermination(item0)),
            manualSelections: JsonRead.ElementList(value.GetProperty("manualSelections"), item0 => ReadManualGuideSelectionInput(item0)));
    }

    internal static GuideDuration ReadGuideDuration(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideDuration");
        return new GuideDuration()
        {
            Years = JsonRead.Present(value, "years", out var vYears) ? JsonRead.Integer(vYears) : null,
            Until = JsonRead.Present(value, "until", out var vUntil) ? JsonRead.String(vUntil) : null,
            Event = JsonRead.Present(value, "event", out var vEvent) ? JsonRead.String(vEvent) : null,
        };
    }

    internal static GuideFactReference ReadGuideFactReference(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideFactReference");
        return new GuideFactReference(
            kind: new GuideFactKind(JsonRead.String(value.GetProperty("kind"))),
            factId: JsonRead.String(value.GetProperty("factId")));
    }

    internal static GuideFindingDetermination ReadGuideFindingDetermination(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideFindingDetermination");
        return new GuideFindingDetermination(
            findingId: JsonRead.String(value.GetProperty("findingId")),
            decision: new GuideFindingDecision(JsonRead.String(value.GetProperty("decision"))))
        {
            Reason = JsonRead.Present(value, "reason", out var vReason) ? JsonRead.String(vReason) : null,
            ProposalOrigin = JsonRead.Present(value, "proposalOrigin", out var vProposalOrigin) ? new DecisionProposalOrigin(JsonRead.String(vProposalOrigin)) : null,
        };
    }

    internal static GuideNomination ReadGuideNomination(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideNomination");
        return new GuideNomination(
            findingId: JsonRead.String(value.GetProperty("findingId")),
            origin: JsonRead.String(value.GetProperty("origin")),
            rule: ReadRuleReference(value.GetProperty("rule")),
            ruleName: JsonRead.String(value.GetProperty("ruleName")),
            passage: ReadDocumentPassage(value.GetProperty("passage")),
            evidence: JsonRead.ElementList(value.GetProperty("evidence"), item0 => ReadContentEvidenceSpan(item0)),
            proposedAssertions: JsonRead.ElementList(value.GetProperty("proposedAssertions"), item0 => ReadAssertionReference(item0)),
            proposedRendered: JsonRead.String(value.GetProperty("proposedRendered")),
            unitId: JsonRead.String(value.GetProperty("unitId")),
            covered: JsonRead.Boolean(value.GetProperty("covered")))
        {
            Reference = JsonRead.Present(value, "reference", out var vReference) ? JsonRead.String(vReference) : null,
            Description = JsonRead.Present(value, "description", out var vDescription) ? JsonRead.String(vDescription) : null,
            Rationale = JsonRead.Present(value, "rationale", out var vRationale) ? JsonRead.String(vRationale) : null,
            Duration = JsonRead.Present(value, "duration", out var vDuration) ? ReadGuideDuration(vDuration) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static GuideRule ReadGuideRule(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideRule");
        return new GuideRule(
            rule: ReadRuleReference(value.GetProperty("rule")),
            name: JsonRead.String(value.GetProperty("name")),
            outcome: ReadGuideRuleOutcome(value.GetProperty("outcome")))
        {
            Reference = JsonRead.Present(value, "reference", out var vReference) ? JsonRead.String(vReference) : null,
            Description = JsonRead.Present(value, "description", out var vDescription) ? JsonRead.String(vDescription) : null,
            Category = JsonRead.Present(value, "category", out var vCategory) ? JsonRead.String(vCategory) : null,
            Rationale = JsonRead.Present(value, "rationale", out var vRationale) ? JsonRead.String(vRationale) : null,
            Duration = JsonRead.Present(value, "duration", out var vDuration) ? ReadGuideDuration(vDuration) : null,
            Overrides = JsonRead.Present(value, "overrides", out var vOverrides) ? JsonRead.ElementList(vOverrides, item0 => ReadRuleReference(item0)) : null,
        };
    }

    internal static GuideRuleLink ReadGuideRuleLink(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideRuleLink");
        return new GuideRuleLink(
            rule: ReadRuleReference(value.GetProperty("rule")),
            name: JsonRead.String(value.GetProperty("name")));
    }

    internal static GuideRuleOutcome ReadGuideRuleOutcome(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideRuleOutcome");
        return new GuideRuleOutcome()
        {
            Rendered = JsonRead.Present(value, "rendered", out var vRendered) ? JsonRead.String(vRendered) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
            Concepts = JsonRead.Present(value, "concepts", out var vConcepts) ? JsonRead.ElementList(vConcepts, item0 => ReadAssertionReference(item0)) : null,
        };
    }

    internal static GuideRuleView ReadGuideRuleView(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideRuleView");
        return new GuideRuleView(
            rule: ReadRuleReference(value.GetProperty("rule")),
            name: JsonRead.String(value.GetProperty("name")),
            outcomeText: JsonRead.String(value.GetProperty("outcomeText")),
            isComputed: JsonRead.Boolean(value.GetProperty("isComputed")),
            matcherLabels: JsonRead.ElementList(value.GetProperty("matcherLabels"), item0 => JsonRead.String(item0)),
            dependsOn: JsonRead.ElementList(value.GetProperty("dependsOn"), item0 => ReadGuideRuleLink(item0)),
            overrides: JsonRead.ElementList(value.GetProperty("overrides"), item0 => ReadGuideRuleLink(item0)))
        {
            Reference = JsonRead.Present(value, "reference", out var vReference) ? JsonRead.String(vReference) : null,
            Description = JsonRead.Present(value, "description", out var vDescription) ? JsonRead.String(vDescription) : null,
            Rationale = JsonRead.Present(value, "rationale", out var vRationale) ? JsonRead.String(vRationale) : null,
            Duration = JsonRead.Present(value, "duration", out var vDuration) ? ReadGuideDuration(vDuration) : null,
        };
    }

    internal static GuideScanResult ReadGuideScanResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideScanResult");
        return new GuideScanResult(
            rule: ReadRuleReference(value.GetProperty("rule")),
            name: JsonRead.String(value.GetProperty("name")),
            outcome: ReadGuideRuleOutcome(value.GetProperty("outcome")),
            guideId: JsonRead.String(value.GetProperty("guideId")),
            matchedKeywords: JsonRead.ElementList(value.GetProperty("matchedKeywords"), item0 => JsonRead.String(item0)),
            spans: JsonRead.ElementList(value.GetProperty("spans"), item0 => ReadGuideScanSpan(item0)))
        {
            Reference = JsonRead.Present(value, "reference", out var vReference) ? JsonRead.String(vReference) : null,
            Description = JsonRead.Present(value, "description", out var vDescription) ? JsonRead.String(vDescription) : null,
            Category = JsonRead.Present(value, "category", out var vCategory) ? JsonRead.String(vCategory) : null,
            Rationale = JsonRead.Present(value, "rationale", out var vRationale) ? JsonRead.String(vRationale) : null,
            Duration = JsonRead.Present(value, "duration", out var vDuration) ? ReadGuideDuration(vDuration) : null,
            Overrides = JsonRead.Present(value, "overrides", out var vOverrides) ? JsonRead.ElementList(vOverrides, item0 => ReadRuleReference(item0)) : null,
        };
    }

    internal static GuideScanSpan ReadGuideScanSpan(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideScanSpan");
        return new GuideScanSpan(
            span: ReadTextSpan(value.GetProperty("span")))
        {
            Label = JsonRead.Present(value, "label", out var vLabel) ? JsonRead.String(vLabel) : null,
        };
    }

    internal static GuideSelection ReadGuideSelection(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideSelection");
        return new GuideSelection(
            guideId: JsonRead.String(value.GetProperty("guideId")),
            ruleIds: JsonRead.ElementList(value.GetProperty("ruleIds"), item0 => JsonRead.String(item0)));
    }

    internal static GuideStructuralView ReadGuideStructuralView(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideStructuralView");
        return new GuideStructuralView(
            id: JsonRead.String(value.GetProperty("id")),
            name: JsonRead.String(value.GetProperty("name")),
            description: JsonRead.String(value.GetProperty("description")),
            categories: JsonRead.ElementList(value.GetProperty("categories"), item0 => ReadGuideViewCategory(item0)),
            uncategorized: JsonRead.ElementList(value.GetProperty("uncategorized"), item0 => ReadGuideRuleView(item0)))
        {
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
            Vocabulary = JsonRead.Present(value, "vocabulary", out var vVocabulary) ? JsonRead.Map(vVocabulary, item0 => ReadTerm(item0)) : null,
        };
    }

    internal static GuideSummary ReadGuideSummary(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideSummary");
        return new GuideSummary(
            kind: new ArtifactKind(JsonRead.String(value.GetProperty("kind"))),
            id: JsonRead.String(value.GetProperty("id")),
            version: JsonRead.String(value.GetProperty("version")),
            name: JsonRead.String(value.GetProperty("name")))
        {
            Digest = JsonRead.Present(value, "digest", out var vDigest) ? JsonRead.String(vDigest) : null,
            Issuer = JsonRead.Present(value, "issuer", out var vIssuer) ? JsonRead.String(vIssuer) : null,
            Issued = JsonRead.Present(value, "issued", out var vIssued) ? JsonRead.String(vIssued) : null,
            Contact = JsonRead.Present(value, "contact", out var vContact) ? JsonRead.String(vContact) : null,
            Vocabulary = JsonRead.Present(value, "vocabulary", out var vVocabulary) ? JsonRead.Map(vVocabulary, item0 => ReadTerm(item0)) : null,
        };
    }

    internal static GuideTargetResult ReadGuideTargetResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideTargetResult");
        return new GuideTargetResult(
            scheme: ReadArtifactReference(value.GetProperty("scheme")),
            effectiveMarkings: JsonRead.ElementList(value.GetProperty("effectiveMarkings"), item0 => JsonRead.String(item0)),
            rendered: JsonRead.String(value.GetProperty("rendered")))
        {
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
            Explanations = JsonRead.Present(value, "explanations", out var vExplanations) ? JsonRead.ElementList(vExplanations, item0 => ReadAggregateExplanation(item0)) : null,
        };
    }

    internal static GuideUnitCoverage ReadGuideUnitCoverage(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideUnitCoverage");
        return new GuideUnitCoverage(
            unitId: JsonRead.String(value.GetProperty("unitId")),
            determinedCoverage: JsonRead.Present(value, "determinedCoverage", out var vDeterminedCoverage) ? ReadCheckCoverageResult(vDeterminedCoverage) : null,
            projectedCoverage: JsonRead.Present(value, "projectedCoverage", out var vProjectedCoverage) ? ReadCheckCoverageResult(vProjectedCoverage) : null);
    }

    internal static GuideUnitEvaluation ReadGuideUnitEvaluation(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideUnitEvaluation");
        return new GuideUnitEvaluation(
            start: JsonRead.Integer(value.GetProperty("start")),
            end: JsonRead.Integer(value.GetProperty("end")),
            unitId: JsonRead.String(value.GetProperty("unitId")),
            determined: JsonRead.Present(value, "determined", out var vDetermined) ? ReadGuideCompiledResult(vDetermined) : null,
            projected: JsonRead.Present(value, "projected", out var vProjected) ? ReadGuideCompiledResult(vProjected) : null);
    }

    internal static Health ReadHealth(JsonElement value)
    {
        JsonRead.RequireObject(value, "Health");
        return new Health(
            status: JsonRead.String(value.GetProperty("status")),
            engineVersion: JsonRead.String(value.GetProperty("engineVersion")),
            openapiVersion: JsonRead.String(value.GetProperty("openapiVersion")),
            abiVersion: JsonRead.String(value.GetProperty("abiVersion")));
    }

    internal static InputSpan ReadInputSpan(JsonElement value)
    {
        JsonRead.RequireObject(value, "InputSpan");
        return new InputSpan(
            span: ReadTextSpan(value.GetProperty("span")),
            text: JsonRead.String(value.GetProperty("text")));
    }

    internal static LabelPresetView ReadLabelPresetView(JsonElement value)
    {
        JsonRead.RequireObject(value, "LabelPresetView");
        return new LabelPresetView(
            id: JsonRead.String(value.GetProperty("id")),
            label: JsonRead.String(value.GetProperty("label")))
        {
            Description = JsonRead.Present(value, "description", out var vDescription) ? JsonRead.String(vDescription) : null,
            Scope = JsonRead.Present(value, "scope", out var vScope) ? JsonRead.String(vScope) : null,
        };
    }

    internal static ManualGuideSelection ReadManualGuideSelection(JsonElement value)
    {
        JsonRead.RequireObject(value, "ManualGuideSelection");
        return new ManualGuideSelection(
            documentDigest: JsonRead.String(value.GetProperty("documentDigest")),
            rule: ReadRuleReference(value.GetProperty("rule")),
            evidence: JsonRead.ElementList(value.GetProperty("evidence"), item0 => ReadContentEvidenceSpan(item0)),
            reason: JsonRead.String(value.GetProperty("reason")),
            selectionId: JsonRead.String(value.GetProperty("selectionId")))
        {
            ProposalOrigin = JsonRead.Present(value, "proposalOrigin", out var vProposalOrigin) ? new DecisionProposalOrigin(JsonRead.String(vProposalOrigin)) : null,
        };
    }

    internal static ManualGuideSelectionInput ReadManualGuideSelectionInput(JsonElement value)
    {
        JsonRead.RequireObject(value, "ManualGuideSelectionInput");
        return new ManualGuideSelectionInput(
            documentDigest: JsonRead.String(value.GetProperty("documentDigest")),
            rule: ReadRuleReference(value.GetProperty("rule")),
            evidence: JsonRead.ElementList(value.GetProperty("evidence"), item0 => ReadContentEvidenceSpan(item0)),
            reason: JsonRead.String(value.GetProperty("reason")))
        {
            ProposalOrigin = JsonRead.Present(value, "proposalOrigin", out var vProposalOrigin) ? new DecisionProposalOrigin(JsonRead.String(vProposalOrigin)) : null,
        };
    }

    internal static MarkingDocument ReadMarkingDocument(JsonElement value)
    {
        JsonRead.RequireObject(value, "MarkingDocument");
        return new MarkingDocument()
        {
            Whole = JsonRead.Present(value, "whole", out var vWhole) ? ReadMarkingInput(vWhole) : null,
            Parts = JsonRead.Present(value, "parts", out var vParts) ? JsonRead.ElementList(vParts, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static MarkingInput ReadMarkingInput(JsonElement value)
    {
        JsonRead.RequireObject(value, "MarkingInput");
        return new MarkingInput()
        {
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
            Assertions = JsonRead.Present(value, "assertions", out var vAssertions) ? JsonRead.ElementList(vAssertions, item0 => ReadAssertion(item0)) : null,
        };
    }

    internal static MarkingValidation ReadMarkingValidation(JsonElement value)
    {
        JsonRead.RequireObject(value, "MarkingValidation");
        return new MarkingValidation(
            assertions: JsonRead.ElementList(value.GetProperty("assertions"), item0 => ReadAssertion(item0)),
            recognition: ReadRecognitionResult(value.GetProperty("recognition")),
            valid: JsonRead.Boolean(value.GetProperty("valid")),
            inputWasValid: JsonRead.Boolean(value.GetProperty("inputWasValid")),
            errors: JsonRead.ElementList(value.GetProperty("errors"), item0 => ReadValidationError(item0)),
            proposedFixes: JsonRead.ElementList(value.GetProperty("proposedFixes"), item0 => ReadFix(item0)),
            appliedFixes: JsonRead.ElementList(value.GetProperty("appliedFixes"), item0 => ReadChange(item0)),
            rendered: JsonRead.String(value.GetProperty("rendered")))
        {
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static Notice ReadNotice(JsonElement value)
    {
        JsonRead.RequireObject(value, "Notice");
        return new Notice(
            conceptId: JsonRead.String(value.GetProperty("conceptId")),
            conceptName: JsonRead.String(value.GetProperty("conceptName")),
            type: new ConceptNoticeType(JsonRead.String(value.GetProperty("type"))),
            text: JsonRead.String(value.GetProperty("text")),
            required: JsonRead.Boolean(value.GetProperty("required")))
        {
            Views = JsonRead.Present(value, "views", out var vViews) ? JsonRead.Map(vViews, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static PresetSuggestion ReadPresetSuggestion(JsonElement value)
    {
        JsonRead.RequireObject(value, "PresetSuggestion");
        return new PresetSuggestion(
            kind: JsonRead.String(value.GetProperty("kind")),
            presetId: JsonRead.String(value.GetProperty("presetId")),
            label: JsonRead.String(value.GetProperty("label")),
            name: JsonRead.String(value.GetProperty("name")),
            description: JsonRead.String(value.GetProperty("description")),
            group: JsonRead.String(value.GetProperty("group")))
        {
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static ProcessResult ReadProcessResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ProcessResult");
        return new ProcessResult(
            assertions: JsonRead.ElementList(value.GetProperty("assertions"), item0 => ReadAssertion(item0)),
            valid: JsonRead.Boolean(value.GetProperty("valid")),
            inputWasValid: JsonRead.Boolean(value.GetProperty("inputWasValid")),
            errors: JsonRead.ElementList(value.GetProperty("errors"), item0 => ReadValidationError(item0)),
            warnings: JsonRead.ElementList(value.GetProperty("warnings"), item0 => ReadWarning(item0)),
            appliedFixes: JsonRead.ElementList(value.GetProperty("appliedFixes"), item0 => ReadChange(item0)),
            rendered: JsonRead.String(value.GetProperty("rendered")),
            assessment: ReadRenderAssessment(value.GetProperty("assessment")),
            notices: JsonRead.ElementList(value.GetProperty("notices"), item0 => ReadNotice(item0)),
            proposedFixes: JsonRead.ElementList(value.GetProperty("proposedFixes"), item0 => ReadFix(item0)),
            renders: JsonRead.Map(value.GetProperty("renders"), item0 => ReadRenderResult(item0)))
        {
            Explanations = JsonRead.Present(value, "explanations", out var vExplanations) ? JsonRead.ElementList(vExplanations, item0 => ReadAggregateExplanation(item0)) : null,
            Recognition = JsonRead.Present(value, "recognition", out var vRecognition) ? ReadRecognitionWithCorrections(vRecognition) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
            ConditionResults = JsonRead.Present(value, "conditionResults", out var vConditionResults) ? JsonRead.ElementList(vConditionResults, item0 => ReadConditionResult(item0)) : null,
            SuggestionsFor = JsonRead.Present(value, "suggestionsFor", out var vSuggestionsFor) ? JsonRead.Map(vSuggestionsFor, item0 => ReadSuggestResult(item0)) : null,
        };
    }

    internal static Readiness ReadReadiness(JsonElement value)
    {
        JsonRead.RequireObject(value, "Readiness");
        return new Readiness(
            status: new ReadyStatus(JsonRead.String(value.GetProperty("status"))))
        {
            Warnings = JsonRead.Present(value, "warnings", out var vWarnings) ? JsonRead.ElementList(vWarnings, item0 => new ReadinessWarning(JsonRead.String(item0))) : null,
        };
    }

    internal static RecognitionCorrection ReadRecognitionCorrection(JsonElement value)
    {
        JsonRead.RequireObject(value, "RecognitionCorrection");
        return new RecognitionCorrection(
            span: ReadTextSpan(value.GetProperty("span")),
            original: JsonRead.String(value.GetProperty("original")),
            replacement: JsonRead.String(value.GetProperty("replacement")),
            reason: new RecognitionCorrectionReason(JsonRead.String(value.GetProperty("reason"))));
    }

    internal static RecognitionResult ReadRecognitionResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "RecognitionResult");
        return new RecognitionResult(
            status: new RecognitionStatus(JsonRead.String(value.GetProperty("status"))),
            unmatched: JsonRead.ElementList(value.GetProperty("unmatched"), item0 => ReadInputSpan(item0)))
        {
            InputFormat = JsonRead.Present(value, "inputFormat", out var vInputFormat) ? JsonRead.String(vInputFormat) : null,
            Role = JsonRead.Present(value, "role", out var vRole) ? new ProcessingRole(JsonRead.String(vRole)) : null,
            Scope = JsonRead.Present(value, "scope", out var vScope) ? JsonRead.String(vScope) : null,
        };
    }

    internal static RecognitionWithCorrections ReadRecognitionWithCorrections(JsonElement value)
    {
        JsonRead.RequireObject(value, "RecognitionWithCorrections");
        return new RecognitionWithCorrections(
            status: new RecognitionStatus(JsonRead.String(value.GetProperty("status"))),
            unmatched: JsonRead.ElementList(value.GetProperty("unmatched"), item0 => ReadInputSpan(item0)),
            corrections: JsonRead.ElementList(value.GetProperty("corrections"), item0 => ReadRecognitionCorrection(item0)))
        {
            InputFormat = JsonRead.Present(value, "inputFormat", out var vInputFormat) ? JsonRead.String(vInputFormat) : null,
            Role = JsonRead.Present(value, "role", out var vRole) ? new ProcessingRole(JsonRead.String(vRole)) : null,
            Scope = JsonRead.Present(value, "scope", out var vScope) ? JsonRead.String(vScope) : null,
        };
    }

    internal static ReferenceSurfaceLabel ReadReferenceSurfaceLabel(JsonElement value)
    {
        JsonRead.RequireObject(value, "ReferenceSurfaceLabel");
        return new ReferenceSurfaceLabel(
            singular: JsonRead.String(value.GetProperty("singular")),
            plural: JsonRead.String(value.GetProperty("plural")));
    }

    internal static RenderAssessment ReadRenderAssessment(JsonElement value)
    {
        JsonRead.RequireObject(value, "RenderAssessment");
        return new RenderAssessment(
            emitted: JsonRead.ElementList(value.GetProperty("emitted"), item0 => ReadAssertionReference(item0)),
            omitted: JsonRead.ElementList(value.GetProperty("omitted"), item0 => ReadAssertionReference(item0)),
            collapsed: JsonRead.ElementList(value.GetProperty("collapsed"), item0 => JsonRead.ElementList(item0, item1 => ReadAssertionReference(item1))),
            conflicts: JsonRead.ElementList(value.GetProperty("conflicts"), item0 => ReadRenderFieldConflict(item0)),
            unrepresentable: JsonRead.ElementList(value.GetProperty("unrepresentable"), item0 => ReadUnrepresentableValue(item0)));
    }

    internal static RenderFieldConflict ReadRenderFieldConflict(JsonElement value)
    {
        JsonRead.RequireObject(value, "RenderFieldConflict");
        return new RenderFieldConflict(
            field: JsonRead.String(value.GetProperty("field")),
            assertions: JsonRead.ElementList(value.GetProperty("assertions"), item0 => ReadAssertionReference(item0)));
    }

    internal static RenderResult ReadRenderResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "RenderResult");
        return new RenderResult(
            rendered: JsonRead.String(value.GetProperty("rendered")),
            assessment: ReadRenderAssessment(value.GetProperty("assessment")))
        {
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static RenderedSurface ReadRenderedSurface(JsonElement value)
    {
        JsonRead.RequireObject(value, "RenderedSurface");
        return new RenderedSurface(
            scope: JsonRead.String(value.GetProperty("scope")),
            label: JsonRead.String(value.GetProperty("label")),
            rendered: JsonRead.String(value.GetProperty("rendered")),
            valid: JsonRead.Boolean(value.GetProperty("valid")),
            errors: JsonRead.ElementList(value.GetProperty("errors"), item0 => ReadValidationError(item0)))
        {
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static RuleReference ReadRuleReference(JsonElement value)
    {
        JsonRead.RequireObject(value, "RuleReference");
        return new RuleReference(
            artifact: ReadArtifactReference(value.GetProperty("artifact")),
            ruleId: JsonRead.String(value.GetProperty("ruleId")),
            ruleDigest: JsonRead.String(value.GetProperty("ruleDigest")));
    }

    internal static ScanDocumentMarkings ReadScanDocumentMarkings(JsonElement value)
    {
        JsonRead.RequireObject(value, "ScanDocumentMarkings");
        return new ScanDocumentMarkings()
        {
            Whole = JsonRead.Present(value, "whole", out var vWhole) ? ReadMarkingInput(vWhole) : null,
            Parts = JsonRead.Present(value, "parts", out var vParts) ? JsonRead.ElementList(vParts, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static ScanLimits ReadScanLimits(JsonElement value)
    {
        JsonRead.RequireObject(value, "ScanLimits");
        return new ScanLimits(
            status: new ScanStatus(JsonRead.String(value.GetProperty("status"))),
            regionsFound: JsonRead.Integer(value.GetProperty("regionsFound")))
        {
            LimitHit = JsonRead.Present(value, "limitHit", out var vLimitHit) ? new RecognitionLimit(JsonRead.String(vLimitHit)) : null,
        };
    }

    internal static ScanOutcome ReadScanOutcome(JsonElement value)
    {
        JsonRead.RequireObject(value, "ScanOutcome");
        return new ScanOutcome(
            results: JsonRead.ElementList(value.GetProperty("results"), item0 => ReadScanResult(item0)),
            unread: JsonRead.ElementList(value.GetProperty("unread"), item0 => ReadUnreadMark(item0)),
            unmarked: JsonRead.ElementList(value.GetProperty("unmarked"), item0 => ReadTextSpan(item0)),
            limits: ReadScanLimits(value.GetProperty("limits")));
    }

    internal static ScanResult ReadScanResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ScanResult");
        return new ScanResult(
            marking: JsonRead.String(value.GetProperty("marking")),
            span: ReadTextSpan(value.GetProperty("span")),
            validation: ReadValidateResult(value.GetProperty("validation")),
            proposedFixes: JsonRead.ElementList(value.GetProperty("proposedFixes"), item0 => ReadFix(item0)),
            defaultOutputFormat: JsonRead.String(value.GetProperty("defaultOutputFormat")),
            wrapped: JsonRead.Boolean(value.GetProperty("wrapped")),
            role: new ProcessingRole(JsonRead.String(value.GetProperty("role"))))
        {
            Inner = JsonRead.Present(value, "inner", out var vInner) ? JsonRead.String(vInner) : null,
        };
    }

    internal static SchemeScope ReadSchemeScope(JsonElement value)
    {
        JsonRead.RequireObject(value, "SchemeScope");
        return new SchemeScope(
            id: JsonRead.String(value.GetProperty("id")),
            label: JsonRead.String(value.GetProperty("label")));
    }

    internal static SchemeStructuralView ReadSchemeStructuralView(JsonElement value)
    {
        JsonRead.RequireObject(value, "SchemeStructuralView");
        return new SchemeStructuralView(
            id: JsonRead.String(value.GetProperty("id")),
            name: JsonRead.String(value.GetProperty("name")),
            description: JsonRead.String(value.GetProperty("description")),
            categories: JsonRead.ElementList(value.GetProperty("categories"), item0 => ReadSchemeViewCategory(item0)),
            uncategorized: JsonRead.ElementList(value.GetProperty("uncategorized"), item0 => ReadConceptView(item0)))
        {
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
            Vocabulary = JsonRead.Present(value, "vocabulary", out var vVocabulary) ? JsonRead.Map(vVocabulary, item0 => ReadTerm(item0)) : null,
        };
    }

    internal static SchemeSummary ReadSchemeSummary(JsonElement value)
    {
        JsonRead.RequireObject(value, "SchemeSummary");
        return new SchemeSummary(
            id: JsonRead.String(value.GetProperty("id")),
            version: JsonRead.String(value.GetProperty("version")),
            name: JsonRead.String(value.GetProperty("name")),
            hasParts: JsonRead.Boolean(value.GetProperty("hasParts")),
            hasWholeCategoryRequirements: JsonRead.Boolean(value.GetProperty("hasWholeCategoryRequirements")),
            referenceSurfaceLabel: ReadReferenceSurfaceLabel(value.GetProperty("referenceSurfaceLabel")))
        {
            Description = JsonRead.Present(value, "description", out var vDescription) ? JsonRead.String(vDescription) : null,
            Definition = JsonRead.Present(value, "definition", out var vDefinition) ? JsonRead.String(vDefinition) : null,
            Guidance = JsonRead.Present(value, "guidance", out var vGuidance) ? JsonRead.String(vGuidance) : null,
            Marking = JsonRead.Present(value, "marking", out var vMarking) ? JsonRead.String(vMarking) : null,
            ColorFrom = JsonRead.Present(value, "colorFrom", out var vColorFrom) ? JsonRead.String(vColorFrom) : null,
            RoleAware = JsonRead.Present(value, "roleAware", out var vRoleAware) ? JsonRead.Boolean(vRoleAware) : null,
            Vocabulary = JsonRead.Present(value, "vocabulary", out var vVocabulary) ? JsonRead.Map(vVocabulary, item0 => ReadTerm(item0)) : null,
            RoleFormats = JsonRead.Present(value, "roleFormats", out var vRoleFormats) ? ReadSchemeRoleFormats(vRoleFormats) : null,
            EmbeddedMarking = JsonRead.Present(value, "embeddedMarking", out var vEmbeddedMarking) ? JsonRead.ElementList(vEmbeddedMarking, item0 => ReadEmbeddedMarkingStyle(item0)) : null,
            DefaultScope = JsonRead.Present(value, "defaultScope", out var vDefaultScope) ? JsonRead.String(vDefaultScope) : null,
            ScopeLabel = JsonRead.Present(value, "scopeLabel", out var vScopeLabel) ? JsonRead.String(vScopeLabel) : null,
            DefaultOutputFormat = JsonRead.Present(value, "defaultOutputFormat", out var vDefaultOutputFormat) ? JsonRead.String(vDefaultOutputFormat) : null,
            DefaultPartOutputFormat = JsonRead.Present(value, "defaultPartOutputFormat", out var vDefaultPartOutputFormat) ? JsonRead.String(vDefaultPartOutputFormat) : null,
            DefaultWholeOutputFormat = JsonRead.Present(value, "defaultWholeOutputFormat", out var vDefaultWholeOutputFormat) ? JsonRead.String(vDefaultWholeOutputFormat) : null,
        };
    }

    internal static SuggestResult ReadSuggestResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "SuggestResult");
        return new SuggestResult(
            suggestions: JsonRead.ElementList(value.GetProperty("suggestions"), item0 => ReadSuggestion(item0)),
            warnings: JsonRead.ElementList(value.GetProperty("warnings"), item0 => ReadWarning(item0)));
    }

    internal static Suggestion ReadSuggestion(JsonElement value) =>
        JsonRead.String(value.GetProperty("kind")) switch
        {
            "concept" => ReadConceptSuggestion(value),
            "preset" => ReadPresetSuggestion(value),
            _ => throw new JsonException("Unexpected kind for Suggestion."),
        };

    internal static SuggestionRequirement ReadSuggestionRequirement(JsonElement value)
    {
        JsonRead.RequireObject(value, "SuggestionRequirement");
        return new SuggestionRequirement(
            conceptId: JsonRead.String(value.GetProperty("conceptId")),
            display: JsonRead.String(value.GetProperty("display")));
    }

    internal static Term ReadTerm(JsonElement value)
    {
        JsonRead.RequireObject(value, "Term");
        return new Term()
        {
            Singular = JsonRead.Present(value, "singular", out var vSingular) ? JsonRead.String(vSingular) : null,
            Plural = JsonRead.Present(value, "plural", out var vPlural) ? JsonRead.String(vPlural) : null,
        };
    }

    internal static TextSpan ReadTextSpan(JsonElement value)
    {
        JsonRead.RequireObject(value, "TextSpan");
        return new TextSpan(
            start: JsonRead.Integer(value.GetProperty("start")),
            end: JsonRead.Integer(value.GetProperty("end")));
    }

    internal static TextValueEncoding ReadTextValueEncoding(JsonElement value)
    {
        JsonRead.RequireObject(value, "TextValueEncoding");
        return new TextValueEncoding(
            type: JsonRead.String(value.GetProperty("type")))
        {
            MaxLength = JsonRead.Present(value, "maxLength", out var vMaxLength) ? JsonRead.Integer(vMaxLength) : null,
        };
    }

    internal static TierComposition ReadTierComposition(JsonElement value)
    {
        JsonRead.RequireObject(value, "TierComposition");
        return new TierComposition(
            tier: JsonRead.String(value.GetProperty("tier")),
            attachedBy: JsonRead.String(value.GetProperty("attachedBy")))
        {
            View = JsonRead.Present(value, "view", out var vView) ? JsonRead.String(vView) : null,
            HeadView = JsonRead.Present(value, "headView", out var vHeadView) ? JsonRead.String(vHeadView) : null,
        };
    }

    internal static TraceEntry ReadTraceEntry(JsonElement value)
    {
        JsonRead.RequireObject(value, "TraceEntry");
        return new TraceEntry(
            stage: JsonRead.String(value.GetProperty("stage")),
            action: JsonRead.String(value.GetProperty("action")),
            detail: JsonRead.String(value.GetProperty("detail")))
        {
            ConceptId = JsonRead.Present(value, "conceptId", out var vConceptId) ? JsonRead.String(vConceptId) : null,
            ConceptName = JsonRead.Present(value, "conceptName", out var vConceptName) ? JsonRead.String(vConceptName) : null,
            CategoryId = JsonRead.Present(value, "categoryId", out var vCategoryId) ? JsonRead.String(vCategoryId) : null,
            RuleId = JsonRead.Present(value, "ruleId", out var vRuleId) ? JsonRead.String(vRuleId) : null,
            TriggerConceptIds = JsonRead.Present(value, "triggerConceptIds", out var vTriggerConceptIds) ? JsonRead.ElementList(vTriggerConceptIds, item0 => JsonRead.String(item0)) : null,
        };
    }

    internal static TraceInference ReadTraceInference(JsonElement value)
    {
        JsonRead.RequireObject(value, "TraceInference");
        return new TraceInference(
            ruleId: JsonRead.String(value.GetProperty("ruleId")),
            conceptId: JsonRead.String(value.GetProperty("conceptId")),
            explanation: JsonRead.String(value.GetProperty("explanation")))
        {
            ConceptName = JsonRead.Present(value, "conceptName", out var vConceptName) ? JsonRead.String(vConceptName) : null,
        };
    }

    internal static TraceRepair ReadTraceRepair(JsonElement value)
    {
        JsonRead.RequireObject(value, "TraceRepair");
        return new TraceRepair(
            ruleId: JsonRead.String(value.GetProperty("ruleId")),
            description: JsonRead.String(value.GetProperty("description")),
            before: JsonRead.String(value.GetProperty("before")),
            after: JsonRead.String(value.GetProperty("after")))
        {
            Cosmetic = JsonRead.Present(value, "cosmetic", out var vCosmetic) ? JsonRead.Boolean(vCosmetic) : null,
        };
    }

    internal static TraceValidationIssue ReadTraceValidationIssue(JsonElement value)
    {
        JsonRead.RequireObject(value, "TraceValidationIssue");
        return new TraceValidationIssue(
            kind: JsonRead.String(value.GetProperty("kind")),
            message: JsonRead.String(value.GetProperty("message")))
        {
            RuleId = JsonRead.Present(value, "ruleId", out var vRuleId) ? JsonRead.String(vRuleId) : null,
        };
    }

    internal static UnreadMark ReadUnreadMark(JsonElement value)
    {
        JsonRead.RequireObject(value, "UnreadMark");
        return new UnreadMark(
            text: JsonRead.String(value.GetProperty("text")),
            span: ReadTextSpan(value.GetProperty("span")),
            inner: JsonRead.String(value.GetProperty("inner")),
            proposedFixes: JsonRead.ElementList(value.GetProperty("proposedFixes"), item0 => ReadFix(item0)),
            leading: JsonRead.Boolean(value.GetProperty("leading")))
        {
            Errors = JsonRead.Present(value, "errors", out var vErrors) ? JsonRead.ElementList(vErrors, item0 => ReadValidationError(item0)) : null,
        };
    }

    internal static UnrepresentableFact ReadUnrepresentableFact(JsonElement value)
    {
        JsonRead.RequireObject(value, "UnrepresentableFact");
        return new UnrepresentableFact(
            categoryId: JsonRead.String(value.GetProperty("categoryId")),
            conceptId: JsonRead.String(value.GetProperty("conceptId")),
            reason: new UnrepresentableFactReason(JsonRead.String(value.GetProperty("reason"))))
        {
            Value = JsonRead.Present(value, "value", out var vValue) ? JsonRead.String(vValue) : null,
            Detail = JsonRead.Present(value, "detail", out var vDetail) ? JsonRead.String(vDetail) : null,
        };
    }

    internal static UnrepresentableOutput ReadUnrepresentableOutput(JsonElement value)
    {
        JsonRead.RequireObject(value, "UnrepresentableOutput");
        return new UnrepresentableOutput(
            output: JsonRead.String(value.GetProperty("output")),
            reason: new UnrepresentableOutputReason(JsonRead.String(value.GetProperty("reason"))))
        {
            Detail = JsonRead.Present(value, "detail", out var vDetail) ? JsonRead.String(vDetail) : null,
        };
    }

    internal static UnrepresentableValue ReadUnrepresentableValue(JsonElement value) =>
        JsonRead.String(value.GetProperty("reason")) switch
        {
            "unframable" => ReadUnrepresentableFact(value),
            "reserved-literal" => ReadUnrepresentableFact(value),
            "ambiguous-identity" => ReadUnrepresentableFact(value),
            "no-field" => ReadUnrepresentableFact(value),
            "no-view" => ReadUnrepresentableFact(value),
            "value-lossy" => ReadUnrepresentableFact(value),
            "unresolved-context" => ReadUnrepresentableOutput(value),
            "ambiguous-representation" => ReadUnrepresentableOutput(value),
            _ when value.TryGetProperty("conceptId", out _) => ReadUnrepresentableFact(value),
            _ when value.TryGetProperty("output", out _) => ReadUnrepresentableOutput(value),
            _ => throw new JsonException("Unexpected reason for UnrepresentableValue."),
        };

    internal static ValidateResult ReadValidateResult(JsonElement value)
    {
        JsonRead.RequireObject(value, "ValidateResult");
        return new ValidateResult(
            assertions: JsonRead.ElementList(value.GetProperty("assertions"), item0 => ReadAssertion(item0)),
            valid: JsonRead.Boolean(value.GetProperty("valid")),
            inputWasValid: JsonRead.Boolean(value.GetProperty("inputWasValid")),
            errors: JsonRead.ElementList(value.GetProperty("errors"), item0 => ReadValidationError(item0)),
            warnings: JsonRead.ElementList(value.GetProperty("warnings"), item0 => ReadWarning(item0)),
            appliedFixes: JsonRead.ElementList(value.GetProperty("appliedFixes"), item0 => ReadChange(item0)),
            rendered: JsonRead.String(value.GetProperty("rendered")),
            assessment: ReadRenderAssessment(value.GetProperty("assessment")),
            notices: JsonRead.ElementList(value.GetProperty("notices"), item0 => ReadNotice(item0)))
        {
            Explanations = JsonRead.Present(value, "explanations", out var vExplanations) ? JsonRead.ElementList(vExplanations, item0 => ReadAggregateExplanation(item0)) : null,
            Recognition = JsonRead.Present(value, "recognition", out var vRecognition) ? ReadRecognitionResult(vRecognition) : null,
            DisplayColor = JsonRead.Present(value, "displayColor", out var vDisplayColor) ? ReadConceptColor(vDisplayColor) : null,
        };
    }

    internal static ValidationError ReadValidationError(JsonElement value)
    {
        JsonRead.RequireObject(value, "ValidationError");
        return new ValidationError(
            id: JsonRead.String(value.GetProperty("id")),
            kind: JsonRead.String(value.GetProperty("kind")),
            message: JsonRead.String(value.GetProperty("message")))
        {
            RuleId = JsonRead.Present(value, "ruleId", out var vRuleId) ? JsonRead.String(vRuleId) : null,
            PartIndex = JsonRead.Present(value, "partIndex", out var vPartIndex) ? JsonRead.Integer(vPartIndex) : null,
            AssertionIndex = JsonRead.Present(value, "assertionIndex", out var vAssertionIndex) ? JsonRead.Integer(vAssertionIndex) : null,
            CategoryId = JsonRead.Present(value, "categoryId", out var vCategoryId) ? JsonRead.String(vCategoryId) : null,
            AffectedConcepts = JsonRead.Present(value, "affectedConcepts", out var vAffectedConcepts) ? JsonRead.ElementList(vAffectedConcepts, item0 => ReadAssertionReference(item0)) : null,
            DidYouMean = JsonRead.Present(value, "didYouMean", out var vDidYouMean) ? JsonRead.ElementList(vDidYouMean, item0 => ReadAssertionReference(item0)) : null,
        };
    }

    internal static ValueEncoding ReadValueEncoding(JsonElement value) =>
        JsonRead.String(value.GetProperty("type")) switch
        {
            "text" => ReadTextValueEncoding(value),
            "calendar-date" => ReadCalendarDateValueEncoding(value),
            "composite" => ReadCompositeValueEncoding(value),
            _ => throw new JsonException("Unexpected type for ValueEncoding."),
        };

    internal static Warning ReadWarning(JsonElement value)
    {
        JsonRead.RequireObject(value, "Warning");
        return new Warning(
            kind: new WarningKind(JsonRead.String(value.GetProperty("kind"))),
            message: JsonRead.String(value.GetProperty("message")))
        {
            RuleId = JsonRead.Present(value, "ruleId", out var vRuleId) ? JsonRead.String(vRuleId) : null,
            Code = JsonRead.Present(value, "code", out var vCode) ? JsonRead.String(vCode) : null,
            ConceptId = JsonRead.Present(value, "conceptId", out var vConceptId) ? JsonRead.String(vConceptId) : null,
            ConceptName = JsonRead.Present(value, "conceptName", out var vConceptName) ? JsonRead.String(vConceptName) : null,
            CategoryId = JsonRead.Present(value, "categoryId", out var vCategoryId) ? JsonRead.String(vCategoryId) : null,
            Replacement = JsonRead.Present(value, "replacement", out var vReplacement) ? JsonRead.String(vReplacement) : null,
            ReplacementName = JsonRead.Present(value, "replacementName", out var vReplacementName) ? JsonRead.String(vReplacementName) : null,
        };
    }

    internal static ConceptTextInput ReadConceptTextInput(JsonElement value)
    {
        JsonRead.RequireObject(value, "ConceptTextInput");
        return new ConceptTextInput()
        {
            Placeholder = JsonRead.Present(value, "placeholder", out var vPlaceholder) ? JsonRead.String(vPlaceholder) : null,
            Label = JsonRead.Present(value, "label", out var vLabel) ? JsonRead.String(vLabel) : null,
            Required = JsonRead.Present(value, "required", out var vRequired) ? JsonRead.Boolean(vRequired) : null,
            Encoding = JsonRead.Present(value, "encoding", out var vEncoding) ? ReadValueEncoding(vEncoding) : null,
        };
    }

    internal static ErrorResource ReadErrorResource(JsonElement value)
    {
        JsonRead.RequireObject(value, "ErrorResource");
        return new ErrorResource(
            kind: JsonRead.String(value.GetProperty("kind")),
            id: JsonRead.String(value.GetProperty("id")));
    }

    internal static GuideViewCategory ReadGuideViewCategory(JsonElement value)
    {
        JsonRead.RequireObject(value, "GuideViewCategory");
        return new GuideViewCategory(
            id: JsonRead.String(value.GetProperty("id")),
            label: JsonRead.String(value.GetProperty("label")),
            items: JsonRead.ElementList(value.GetProperty("items"), item0 => ReadGuideRuleView(item0)));
    }

    internal static SchemeViewCategory ReadSchemeViewCategory(JsonElement value)
    {
        JsonRead.RequireObject(value, "SchemeViewCategory");
        return new SchemeViewCategory(
            id: JsonRead.String(value.GetProperty("id")),
            label: JsonRead.String(value.GetProperty("label")),
            items: JsonRead.ElementList(value.GetProperty("items"), item0 => ReadConceptView(item0)));
    }

    internal static SchemeRoleFormats ReadSchemeRoleFormats(JsonElement value)
    {
        JsonRead.RequireObject(value, "SchemeRoleFormats");
        return new SchemeRoleFormats(
            whole: JsonRead.ElementList(value.GetProperty("whole"), item0 => JsonRead.String(item0)),
            part: JsonRead.ElementList(value.GetProperty("part"), item0 => JsonRead.String(item0)));
    }

    internal static AggregateDocument ReadAggregateDocument(JsonElement value)
    {
        JsonRead.RequireObject(value, "AggregateDocument");
        return new AggregateDocument()
        {
            Whole = JsonRead.Present(value, "whole", out var vWhole) ? ReadMarkingInput(vWhole) : null,
        };
    }
}
