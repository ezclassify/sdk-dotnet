#nullable enable

// Wire enums. Every value is a kebab-case string token on the wire. The API
// contract is open-response and closed-request, so each enum a response carries
// is an extensible struct over its raw token (the Azure SDK pattern): a value a
// newer server adds decodes, keeps its exact token, and goes back unchanged when
// a caller sends it in the next request. The server, not this client, decides
// whether a request may carry a token. Parse and TryParse are strict for tokens
// a caller writes by hand.
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EzClassify;

/// <summary>Whether rendering may project facts or must preserve every fact.</summary>
public enum RenderPreservation
{
    /// <summary>Return a useful projection and report any loss in the assessment.</summary>
    Projection,

    /// <summary>Refuse the render if any fact would be lost.</summary>
    Full,
}

/// <summary>
/// Wire codec for <see cref="RenderPreservation"/>, the one wire enum that only
/// travels in requests. Every other wire enum is an extensible struct that
/// carries its own token.
/// </summary>
public static class WireEnums
{
    /// <summary>Encode a render preservation value; throws for a value with no wire token.</summary>
    public static string ToWire(this RenderPreservation value) => value switch
    {
        RenderPreservation.Projection => "projection",
        RenderPreservation.Full => "full",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, "RenderPreservation value has no wire token"),
    };
}

/// <summary>
/// What the shared codec needs from an extensible wire enum. Internal, and
/// implemented explicitly, so it stays off the public surface.
/// </summary>
/// <typeparam name="T">The implementing struct.</typeparam>
internal interface IWireToken<T> where T : struct, IWireToken<T>
{
    /// <summary>Whether this SDK declares the token.</summary>
    bool IsKnown { get; }

    /// <summary>The raw token; null only for <c>default(T)</c>.</summary>
    string? Token { get; }

    /// <summary>
    /// Wrap a token. Called on <c>default(T)</c>: netstandard2.0 has no static
    /// abstract members, so an instance method stands in for a factory.
    /// </summary>
    T FromToken(string value);
}

/// <summary>Shared behavior of the extensible wire enums.</summary>
internal static class WireToken
{
    public static T Parse<T>(string value, string what) where T : struct, IWireToken<T>
    {
        if (value is null) throw new ArgumentNullException(nameof(value));
        return TryParse(value, out T result)
            ? result
            : throw new ArgumentException($"Unknown {what}: {value}", nameof(value));
    }

    public static bool TryParse<T>(string? value, out T result) where T : struct, IWireToken<T>
    {
        if (value is not null)
        {
            var candidate = default(T).FromToken(value);
            if (candidate.IsKnown)
            {
                result = candidate;
                return true;
            }
        }
        result = default;
        return false;
    }

    public static string Require(string? token, string typeName) =>
        token ?? throw new InvalidOperationException(
            $"default({typeName}) carries no wire token. Use a declared value, Parse, or the constructor.");

    // netstandard2.0 has no string.GetHashCode(StringComparison); the ordinal
    // comparer gives the same hash contract Equals relies on.
    public static int Hash(string? token) => token is null ? 0 : StringComparer.Ordinal.GetHashCode(token);
}

/// <summary>
/// System.Text.Json converter for the extensible wire enums: reads and writes the
/// raw token byte for byte, known or not.
/// </summary>
/// <typeparam name="T">The extensible enum struct.</typeparam>
internal sealed class WireTokenJsonConverter<T> : JsonConverter<T> where T : struct, IWireToken<T>
{
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException($"{typeof(T).Name} must be a JSON string, not {reader.TokenType}.");
        return default(T).FromToken(reader.GetString() ?? throw new JsonException($"{typeof(T).Name} token is missing."));
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.Token ?? throw new JsonException($"default({typeof(T).Name}) carries no wire token."));
}
