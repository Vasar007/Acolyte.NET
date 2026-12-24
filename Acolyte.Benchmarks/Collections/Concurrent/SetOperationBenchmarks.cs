using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Collections.Concurrent;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Collections.Concurrent;

[MemoryDiagnoser]
public class SetOperationBenchmarks
{
    private ConcurrentHashSet<int> _set = null!;
    private ConcurrentHashSet<int> _other = null!;
    private readonly ConcurrentHashSet<int> _empty = new();
    private int[] _items = null!;

    [Params(16, 1_024)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _items = Enumerable.Range(0, Count).ToArray();
        _set = new ConcurrentHashSet<int>(_items);
        _other = new ConcurrentHashSet<int>(_items);
        if (!EqualSets() || !EqualArray() || EmptyOverlaps() || UnionSets() != Count)
        {
            throw new InvalidOperationException("Unexpected set result.");
        }
    }

    [Benchmark]
    public bool EqualSets() => _set.SetEquals(_other);

    [Benchmark]
    public bool EqualArray() => _set.SetEquals(_items);

    [Benchmark]
    public bool EmptyOverlaps() => _empty.Overlaps(_other);

    [Benchmark]
    public int UnionSets()
    {
        _set.UnionWith(_other);
        return _set.Count;
    }
}
