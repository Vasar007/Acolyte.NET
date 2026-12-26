using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Assertions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Assertions;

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
