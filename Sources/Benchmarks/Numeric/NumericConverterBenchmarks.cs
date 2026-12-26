using System;
using Acolyte.Numeric;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Numeric;

[MemoryDiagnoser]
public class NumericConverterBenchmarks
{
    private readonly ulong _bytes = 1_048_576;
    private readonly ulong _oversize = ulong.MaxValue;

    [GlobalSetup]
    public void Setup()
    {
        if (ByteCount() != 1_048_576 || ByteCountFallback() != -1)
        {
            throw new InvalidOperationException("Unexpected numeric converter result.");
        }
    }

    [Benchmark]
    public long ByteCount() => NumericConverter.ConvertToInt64Safe(_bytes, -1);

    [Benchmark]
    public long ByteCountFallback() => NumericConverter.ConvertToInt64Safe(_oversize, -1);
}
