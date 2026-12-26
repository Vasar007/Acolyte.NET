using System;
using System.Linq;
using Acolyte.Assertions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Assertions;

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
