using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Collections;

[MemoryDiagnoser]
public class ScopeStorageBenchmarks
{
    private Item[] _items = [];
    private Predicate<Item> _matches = null!;

    [Params(1, 16, 128)]
    public int Count { get; set; }

    [Params(false, true)]
    public bool Release { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _items = Enumerable.Range(1, Count).Select(i => new Item(i)).ToArray();
        Item target = _items[Count / 2];
        _matches = item => ReferenceEquals(item, target);
        int expected = 0;
        for (int id = Count; id >= 1; --id)
        {
            if (!Release || id != target.Id) expected = unchecked(expected * 31 + id);
        }

        if (Mutable() != expected || Immutable() != expected)
            throw new InvalidOperationException("The remaining items are out of order.");
    }

    [Benchmark(Baseline = true)]
    public int Mutable()
    {
        var items = new List<Item>(4);
        foreach (var item in _items) items.Add(item);
        if (Release) items.RemoveAll(_matches);

        int result = 0;
        for (int i = items.Count - 1; i >= 0; --i)
            result = unchecked(result * 31 + items[i].Id);

        return result;
    }

    [Benchmark]
    public int Immutable()
    {
        var items = ImmutableList<Item>.Empty;
        foreach (var item in _items) items = items.Insert(0, item);
        if (Release) items = items.RemoveAll(_matches);

        int result = 0;
        foreach (var item in items) result = unchecked(result * 31 + item.Id);
        return result;
    }

    private sealed record Item(int Id);
}
