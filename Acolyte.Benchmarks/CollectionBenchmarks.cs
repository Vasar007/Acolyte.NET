using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Assertions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks;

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

[MemoryDiagnoser]
public class EarlyDuplicateBenchmarks
{
    private readonly int[] _values = Enumerable.Range(0, 1024).ToArray();

    [Params(1, 3, 4, 128, 129, 1023)]
    public int Position { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _values[Position] = _values[0];
        ArgumentException error = RejectDuplicate();
        if (error.ParamName != nameof(_values) || !error.Message.StartsWith($"Duplicate item at index {Position}.", StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The guard reported the wrong item.");
        }
    }

    [Benchmark]
    public ArgumentException RejectDuplicate()
    {
        try
        {
            _values.ThrowIfContainsDuplicates();
        }
        catch (ArgumentException error)
        {
            return error;
        }

        throw new InvalidOperationException("The guard missed the duplicate.");
    }
}

[MemoryDiagnoser]
public class SequenceBenchmarks
{
    private readonly string[] _strings = ["one", "two", "three"];
    private readonly Dictionary<int, int> _dictionary = new() { [1] = 2 };
    private readonly IEnumerable<string> _sequence = Enumerable.Repeat("item", 8).Where(item => item.Length > 0);

    [Benchmark]
    public string[] Nonempty() => _strings.ThrowIfNullOrEmpty();

    [Benchmark]
    public string[] NonNull() => _strings.ThrowIfContainsNull();

    [Benchmark]
    public bool Iterator() => ReferenceEquals(_sequence, _sequence.ThrowIfContainsNullValue());

    [Benchmark]
    public Dictionary<int, int> ExplicitFlag() => _dictionary.ThrowIfContainsNullValue(false);
}

[MemoryDiagnoser]
public class LargeArrayBenchmarks
{
    [Params(1025, 4096)]
    public int Count { get; set; }

    private int[] _values = [];

    [GlobalSetup]
    public void Setup()
    {
        _values = Enumerable.Range(0, Count).ToArray();
        if (!Duplicates()) throw new InvalidOperationException("The guard replaced the input.");
    }

    [Benchmark]
    public bool Duplicates() => ReferenceEquals(_values, _values.ThrowIfContainsDuplicates());
}
