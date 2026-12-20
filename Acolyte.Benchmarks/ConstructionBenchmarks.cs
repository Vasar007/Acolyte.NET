using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Collections.Concurrent;
using Acolyte.Common;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks;

[MemoryDiagnoser]
public class ConstructionBenchmarks
{
    private Dictionary<int, Entry> _source = null!;

    [Params(1, 1024, 100000)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _source = Enumerable.Range(0, Count).ToDictionary(key => key, _ => new Entry());
        var copy = Construct();
        if (copy.Count != Count || !ReferenceEquals(copy[Count - 1], _source[Count - 1]))
        {
            throw new InvalidOperationException("The copy lost an entry.");
        }
    }

    [Benchmark]
    public TimeBasedConcurrentDictionary<int, Entry> Construct() => new(TimeSpan.MaxValue, _source);

    public sealed class Entry : IHaveCreationTime
    {
        public DateTime CreationTimeUtc => DateTime.UnixEpoch;
    }
}
