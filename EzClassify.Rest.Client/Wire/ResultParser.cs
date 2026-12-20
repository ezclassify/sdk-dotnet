using System;
using System.Collections.Generic;
using System.Text.Json;

namespace EzClassify;

/// <summary>Validates the entire response before decoding it into records.</summary>
internal static class ResultParser
{
    internal static T Parse<T>(Func<JsonElement, T> read, string json)
    {
        using var doc = JsonDocument.Parse(json);
        return Parse(read, doc.RootElement);
    }

    internal static T Parse<T>(Func<JsonElement, T> read, JsonElement value)
    {
        ResponseCheck.Require(typeof(T).Name, value);
        return read(value);
    }

    internal static IReadOnlyList<T> ParseList<T>(Func<JsonElement, T> read, string json)
    {
        using var doc = JsonDocument.Parse(json);
        ResponseCheck.RequireEach(typeof(T).Name, doc.RootElement);
        return JsonRead.ElementList(doc.RootElement, read);
    }
}
