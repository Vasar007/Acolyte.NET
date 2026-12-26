using System;
using Acolyte.Numeric;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Numeric;

[MemoryDiagnoser]
public class DataSizeBenchmarks
{
    private readonly decimal _amount = 1.25m;

    [GlobalSetup]
    public void Setup()
    {
        const long expected = 1_310_720;
        if (Direct() != expected || ConvertSize() != expected)
        {
            throw new InvalidOperationException("Unexpected result.");
        }
    }

    [Benchmark(Baseline = true)]
    public long Direct() => (long)decimal.Round(_amount * 1_048_576m, MidpointRounding.ToEven);

    [Benchmark]
    public long ConvertSize() => DataSize.From(_amount, DataSizeUnit.Mebibyte).Bytes;
}
