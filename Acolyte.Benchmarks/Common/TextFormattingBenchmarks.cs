using System;
using Acolyte.Common;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Common;

[MemoryDiagnoser]
public class TextFormattingBenchmarks
{
    private readonly string? _missing = null;
    private readonly int? _number = 12345;

    [GlobalSetup]
    public void Setup()
    {
        if (MissingText() != "NULL" || NumberText() != "12345")
        {
            throw new InvalidOperationException("Unexpected text formatting result.");
        }
    }

    [Benchmark]
    public string MissingText() => _missing.ToStringNullSafe();

    [Benchmark]
    public string NumberText() => _number.ToStringNullSafe();
}
