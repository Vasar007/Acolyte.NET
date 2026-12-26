using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Linq;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Linq;

[MemoryDiagnoser]
public class SequenceSearchBenchmarks
{
    private int[] _array = null!;
    private List<int> _list = null!;
    private Queue<int> _queue = null!;
    private List<string> _names = null!;
    private int _last;
    private string _lastName = null!;
    private int _sum;

    [Params(16, 1_024)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _array = Enumerable.Range(0, Count).ToArray();
        _list = _array.ToList();
        _queue = new Queue<int>(_array);
        _names = _array.Select(item => $"name-{item}").ToList();
        _last = Count - 1;
        _lastName = new string(_names[^1].AsSpan());

        ForEachItem();
        if (ArrayValue() != _last || ListValue() != _last || QueueValue() != _last || NameValue() != _last ||
            ListPredicate() != _last || _sum != _array.Sum())
        {
            throw new InvalidOperationException("Unexpected search result.");
        }
    }

    [Benchmark]
    public int ArrayValue() => _array.IndexOf(_last);

    [Benchmark]
    public int ListValue() => EnumerableExtensions.IndexOf(_list, _last);

    [Benchmark]
    public int QueueValue() => _queue.IndexOf(_last);

    [Benchmark]
    public int NameValue() => EnumerableExtensions.IndexOf(_names, _lastName, StringComparer.Ordinal);

    [Benchmark]
    public int ListPredicate() => _list.IndexOf(static item => item < 0 || item == int.MaxValue) + Count;

    [Benchmark]
    public void ForEachItem()
    {
        _sum = 0;
        _array.ForEach(item => _sum += item);
    }
}
