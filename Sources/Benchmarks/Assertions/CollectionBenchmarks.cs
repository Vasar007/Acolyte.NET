using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Assertions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Assertions;

[MemoryDiagnoser]
public class CollectionBenchmarks
{
    [Params(0, 8, 1024)]
    public int Count { get; set; }

    private string[] _strings = [];
    private int[] _numbers = [];
    private List<int> _list = [];
    private Dictionary<int, int> _dictionary = new();

    [GlobalSetup]
    public void Setup()
    {
        _numbers = Enumerable.Range(0, Count).ToArray();
        _strings = Array.ConvertAll(_numbers, number => number.ToString());
        _list = new List<int>(_numbers);
        _dictionary = _numbers.ToDictionary(number => number);

        if (!ReferenceEquals(_strings, References()) || !ReferenceEquals(_numbers, Values()) ||
            !ReferenceEquals(_list, List()) || !ReferenceEquals(_dictionary, Dictionary()) ||
            !ReferenceEquals(_dictionary, ReadOnlyDictionary()) || !Duplicates())
        {
            throw new InvalidOperationException("The guard replaced the input.");
        }
    }

    [Benchmark]
    public string[] References() => _strings.ThrowIfContainsNullValue();

    [Benchmark]
    public int[] Values() => _numbers.ThrowIfContainsNullValue();

    [Benchmark]
    public List<int> List() => _list.ThrowIfContainsNullValue();

    [Benchmark]
    public Dictionary<int, int> Dictionary() => _dictionary.ThrowIfContainsNullValue();

    [Benchmark]
    public IReadOnlyDictionary<int, int> ReadOnlyDictionary() =>
        ((IReadOnlyDictionary<int, int>)_dictionary).ThrowIfContainsNullValue();

    [Benchmark]
    public bool Duplicates() => ReferenceEquals(_numbers, _numbers.ThrowIfContainsDuplicates());
}
