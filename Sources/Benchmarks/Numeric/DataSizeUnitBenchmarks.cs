using System;
using Acolyte.Numeric;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Numeric;

[MemoryDiagnoser]
public class DataSizeUnitBenchmarks
{
    private readonly decimal _fraction = 1.0000000000000000047704895589m;
    private readonly DataSize _size = new(1536);

    [GlobalSetup]
    public void Setup()
    {
        if (FractionalSize() != 1_152_921_504_606_846_981 || DisplaySize() != 1.5m)
        {
            throw new InvalidOperationException("Unexpected data size unit result.");
        }
    }

    [Benchmark]
    public long FractionalSize() => DataSize.From(_fraction, DataSizeUnit.Exbibyte).Bytes;

    [Benchmark]
    public decimal DisplaySize() => _size.ToUnit(DataSizeUnit.Kibibyte);
}
