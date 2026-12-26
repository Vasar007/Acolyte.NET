using System;
using System.Linq;
using Acolyte.Assertions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Assertions;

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
