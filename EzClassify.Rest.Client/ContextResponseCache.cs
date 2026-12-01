using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace EzClassify;

/// <summary>
/// The generation of one binding's cached results and connection state. Both
/// caches share it and its lock, so a composition move starts a new generation
/// and empties both in one step, and an answer is filed only when the
/// generation it belongs to is still the current one.
/// </summary>
internal sealed class BindingGeneration
{
    internal readonly object Gate = new();

    /// <summary>The current generation. Read and written under <see cref="Gate"/>.</summary>
    internal int Current;
}

/// <summary>
/// What one shared request learns on its way to the server and back: the
/// generation it was sent in, and whether its own answer reported a
/// composition move. The answer that reports a move belongs to the generation
/// that move started, so it is filed there; any other answer belongs to the
/// generation it was sent in.
/// </summary>
internal sealed class RequestScope
{
    internal RequestScope(CancellationToken token, int generation)
    {
        Token = token;
        Generation = generation;
    }

    /// <summary>Cancels the shared request once its last caller has gone.</summary>
    internal CancellationToken Token { get; }

    /// <summary>
    /// The generation the answer belongs to: the one the entry started in,
    /// then the one its request is sent in, then the one a move it reports
    /// starts. Written under the generation's lock.
    /// </summary>
    internal int Generation;

    /// <summary>Whether the answer named a composition other than the recorded one. Written under the generation's lock.</summary>
    internal bool ReportedMove;
}

internal sealed class ContextResponseCache
{
    private sealed class Entry
    {
        internal readonly string Key;
        internal readonly CancellationTokenSource Source = new();
        internal readonly TaskCompletionSource<object> Completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
        internal LinkedListNode<Entry>? Node;
        internal DateTimeOffset Expires;
        internal int Waiters;
        // Every caller walked away and the wire request was canceled, so an
        // answer that still arrives is not filed.
        internal bool Abandoned;

        internal Entry(string key) => Key = key;
    }

    private readonly BindingGeneration _generation;
    private readonly object _gate;
    private readonly Dictionary<string, Entry> _entries = new(StringComparer.Ordinal);
    private readonly LinkedList<Entry> _order = new();
    private const int Limit = 500;

    internal ContextResponseCache(BindingGeneration generation)
    {
        _generation = generation;
        _gate = generation.Gate;
    }

    /// <summary>
    /// The clock entry lifetimes are measured on. Only the cache reads it, so a
    /// test moves it to age entries without waiting; transport timers such as
    /// the request timeout keep running on the real clock.
    /// </summary>
    internal Func<DateTimeOffset> Clock { get; set; } = () => DateTimeOffset.UtcNow;

    /// <summary>
    /// Callers currently waiting on a request that has not settled, across all
    /// entries. A test reads it to know every caller of a concurrent step has
    /// joined the in-flight entry rather than assuming it.
    /// </summary>
    internal int PendingCallers
    {
        get
        {
            lock (_gate) return _entries.Values.Where(entry => !entry.Completion.Task.IsCompleted).Sum(entry => entry.Waiters);
        }
    }

    internal void Clear()
    {
        lock (_gate)
        {
            _entries.Clear();
            _order.Clear();
        }
    }

    internal async Task<T> GetAsync<T>(
        string key,
        TimeSpan ttl,
        bool pinned,
        Func<RequestScope, Task<T>> call,
        CancellationToken caller)
    {
        caller.ThrowIfCancellationRequested();
        Entry entry;
        var started = false;
        var generation = 0;
        lock (_gate)
        {
            if (_entries.TryGetValue(key, out var found)
                && found.Completion.Task.Status == TaskStatus.RanToCompletion
                && !pinned
                && Clock() >= found.Expires)
            {
                Remove(found);
                found = null;
            }
            if (found is null)
            {
                entry = new Entry(key);
                entry.Node = _order.AddFirst(entry);
                _entries[key] = entry;
                started = true;
                generation = _generation.Current;
                while (_entries.Count > Limit)
                    Remove(_order.Last?.Value ?? throw new InvalidOperationException("Cache order is empty."));
            }
            else
            {
                entry = found;
                _order.Remove(entry.Node ?? throw new InvalidOperationException("Cache entry has no order node."));
                entry.Node = _order.AddFirst(entry);
            }
            if (!entry.Completion.Task.IsCompleted)
                entry.Waiters++;
        }
        if (started)
            _ = RunAsync(entry, generation, ttl, call);
        if (entry.Completion.Task.IsCompleted)
            return (T)await entry.Completion.Task.ConfigureAwait(false);

        var canceled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        using (caller.Register(() => canceled.TrySetResult(true)))
        {
            var completed = await Task.WhenAny(entry.Completion.Task, canceled.Task).ConfigureAwait(false);
            if (completed == canceled.Task)
            {
                var abort = false;
                lock (_gate)
                {
                    if (!entry.Completion.Task.IsCompleted)
                    {
                        entry.Waiters--;
                        if (entry.Waiters == 0)
                        {
                            Remove(entry);
                            entry.Abandoned = true;
                            abort = true;
                        }
                    }
                }
                if (abort)
                {
                    try { entry.Source.Cancel(); }
                    catch (ObjectDisposedException) { }
                }
                caller.ThrowIfCancellationRequested();
            }
        }
        return (T)await entry.Completion.Task.ConfigureAwait(false);
    }

    // The answer always reaches the entry's callers. It is filed only into the
    // generation it belongs to, so a read in flight across a composition move
    // never leaves the earlier composition's data behind.
    private async Task RunAsync<T>(Entry entry, int generation, TimeSpan ttl, Func<RequestScope, Task<T>> call)
    {
        try
        {
            var scope = new RequestScope(entry.Source.Token, generation);
            var result = await call(scope).ConfigureAwait(false);
            if (result is null) throw new InvalidOperationException("A cached response cannot be null.");
            lock (_gate)
            {
                if (scope.Generation == _generation.Current && !entry.Abandoned) File(entry, scope.ReportedMove);
                else Remove(entry);
                entry.Expires = Clock().Add(ttl);
                entry.Completion.TrySetResult(result);
            }
        }
        catch (Exception error)
        {
            lock (_gate)
            {
                Remove(entry);
                if (entry.Waiters == 0) entry.Completion.TrySetCanceled();
                else entry.Completion.TrySetException(error);
            }
        }
        finally
        {
            entry.Source.Dispose();
        }
    }

    // A move empties the cache before the answer that reported it settles, so
    // that answer is put back. Any other entry no longer in the table was
    // cleared or evicted while in flight and stays out, and a key already
    // taken, by this entry or a newer request, is left as it is.
    private void File(Entry entry, bool reportedMove)
    {
        if (!reportedMove || _entries.ContainsKey(entry.Key)) return;
        _entries[entry.Key] = entry;
        entry.Node = _order.AddFirst(entry);
        while (_entries.Count > Limit)
            Remove(_order.Last?.Value ?? throw new InvalidOperationException("Cache order is empty."));
    }

    private void Remove(Entry entry)
    {
        if (!_entries.TryGetValue(entry.Key, out var current) || current != entry)
            return;
        _entries.Remove(entry.Key);
        _order.Remove(entry.Node ?? throw new InvalidOperationException("Cache entry has no order node."));
    }

    internal static string Canonicalize(string json)
    {
        using var document = JsonDocument.Parse(json);
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream))
            WriteCanonical(writer, document.RootElement);
        return Encoding.UTF8.GetString(stream.ToArray());
    }

    private static void WriteCanonical(Utf8JsonWriter writer, JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();
                foreach (var property in value.EnumerateObject().OrderBy(item => item.Name, StringComparer.Ordinal))
                {
                    writer.WritePropertyName(property.Name);
                    WriteCanonical(writer, property.Value);
                }
                writer.WriteEndObject();
                break;
            case JsonValueKind.Array:
                writer.WriteStartArray();
                foreach (var item in value.EnumerateArray()) WriteCanonical(writer, item);
                writer.WriteEndArray();
                break;
            default:
                value.WriteTo(writer);
                break;
        }
    }
}
