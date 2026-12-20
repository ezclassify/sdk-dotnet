using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace EzClassify;

/// <summary>
/// Shared JSON reading primitives for the response parsers.
/// </summary>
internal static class JsonRead
{
    internal static void RequireObject(JsonElement value, string name)
    {
        if (value.ValueKind != JsonValueKind.Object) throw new JsonException($"Expected {name} object");
    }

    internal static bool Present(JsonElement value, string key, out JsonElement member) =>
        value.TryGetProperty(key, out member) && member.ValueKind != JsonValueKind.Null;

    internal static string String(JsonElement value) =>
        value.ValueKind == JsonValueKind.String && value.GetString() is { } text
            ? text : throw new JsonException("Expected a string.");

    internal static int Integer(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
            ? number : throw new JsonException("Expected an integer.");

    internal static double Number(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number)
            ? number : throw new JsonException("Expected a number.");

    internal static bool Boolean(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        _ => throw new JsonException("Expected a boolean."),
    };

    internal static void RequireRoles(JsonElement value)
    {
        var roles = value.GetProperty("roles");
        if (roles.ValueKind != JsonValueKind.Array || roles.GetArrayLength() == 0)
            throw new JsonException("A scheme descriptor must state at least one role.");
    }

    internal static void RequireDenialReason(JsonElement value)
    {
        if (String(value.GetProperty("outcome")) == "denied" &&
            (!Present(value, "reason", out var reason) || string.IsNullOrWhiteSpace(String(reason))))
            throw new JsonException("A denied access rule must have a reason.");
    }

    internal static IReadOnlyDictionary<string, T> Map<T>(JsonElement value, Func<JsonElement, T> parse)
    {
        RequireObject(value, "dictionary");
        var entries = new Dictionary<string, T>(StringComparer.Ordinal);
        foreach (var member in value.EnumerateObject()) entries[member.Name] = parse(member.Value);
        return new ReadOnlyDictionary<string, T>(entries);
    }

    /// <summary>Read every element of an array through <paramref name="parse"/> into a list no caller can change.</summary>
    internal static IReadOnlyList<T> ElementList<T>(JsonElement array, Func<JsonElement, T> parse)
    {
        if (array.ValueKind != JsonValueKind.Array) throw new JsonException("Expected an array");
        var values = new List<T>();
        foreach (var value in array.EnumerateArray()) values.Add(parse(value));
        return values.AsReadOnly();
    }
}
