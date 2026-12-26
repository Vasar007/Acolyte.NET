#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Linq;
using BenchmarkDotNet.Attributes;
using EnumerableExtensions = Acolyte.Linq.EnumerableExtensions;

namespace Acolyte.Benchmarks.Linq;

[MemoryDiagnoser]
public class ExtremeValueBenchmarks
{
    private int[] _array = null!;
    private List<long> _list = null!;
    private Queue<int> _queue = null!;
    private double[] _reals = null!;
    private string[] _names = null!;

    [Params(4, 16, 1_024)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(7);
        _array = Enumerable.Range(0, Count).Select(_ => random.Next()).ToArray();
        _list = _array.Select(item => (long)item).ToList();
        _queue = new Queue<int>(_array);
        _reals = _array.Select(item => (double)item).ToArray();
        _names = _array.Select(item => item.ToString()).ToArray();

        var expected = (_array.Min(), _array.Max());
        if (Array() != expected || List() != expected || Queue() != expected || Reals() != expected ||
            Selector() != expected || MaxWithComparer() != Enumerable.Max(_names, StringComparer.Ordinal) ||
            MaxByKey() != _array.Max())
        {
            throw new InvalidOperationException("Unexpected extreme value.");
        }
    }

    [Benchmark]
    public (int, int) Array() => _array.MinMax();

    [Benchmark]
    public (long, long) List() => _list.MinMax();

    [Benchmark]
    public (int, int) Queue() => _queue.MinMax();

    [Benchmark]
    public (double, double) Reals() => _reals.MinMax();

    [Benchmark]
    public (int, int) Selector() => _array.MinMax(static item => item);

    [Benchmark]
    public string? MaxWithComparer() => EnumerableExtensions.Max(_names, StringComparer.Ordinal);

    [Benchmark]
    public int MaxByKey() => EnumerableExtensions.MaxBy(_array, static item => item);
}
