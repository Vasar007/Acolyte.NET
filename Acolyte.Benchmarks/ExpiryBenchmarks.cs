using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Collections.Concurrent;
using Acolyte.Common;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks;

[MemoryDiagnoser]
public class ExpiryBenchmarks
{
    private TimeBasedConcurrentDictionary<int, Entry> _entries = null!;
    private readonly Entry _replacement = new();

    [Params(1, 64, 1024)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var entries = Enumerable.Range(0, Count).Select(key => KeyValuePair.Create(key, new Entry()));
        _entries = new TimeBasedConcurrentDictionary<int, Entry>(TimeSpan.MaxValue, entries);
        if (!Lookup() || !ReferenceEquals(UpdateWithArgument(), _replacement) ||
            !ReferenceEquals(Update(), _replacement) || _entries.Count != Count)
        {
            throw new InvalidOperationException("Unexpected dictionary result.");
        }
    }

    [Benchmark]
    public bool Lookup() => _entries.TryGetValue(0, out _);

    [Benchmark]
    public Entry Update() => _entries.AddOrUpdate(0, _replacement, static (_, current) => current);

    [Benchmark]
    public Entry UpdateWithArgument() => _entries.AddOrUpdate(
        0,
        static (_, _) => throw new InvalidOperationException("Expected a hit."),
        static (_, _, replacement) => replacement,
        _replacement
    );

    public sealed class Entry : IHaveCreationTime
    {
        public DateTime CreationTimeUtc => DateTime.UnixEpoch;
    }
}
