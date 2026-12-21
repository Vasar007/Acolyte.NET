using System;
using Acolyte.Basic.Randomness;
using Acolyte.Common;
using Acolyte.Numeric;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks;

[MemoryDiagnoser]
public class ExistingHelperBenchmarks
{
    private const int Seed = 42;
    private const long Limit = 1_000_000;
    private readonly Random _source = new(Seed);
    private readonly ThreadSafeRandom _locked = new(Seed);
    private readonly string? _missing = null;
    private readonly int? _number = 12345;
    private readonly ulong _bytes = 1_048_576;
    private readonly ulong _oversize = ulong.MaxValue;

    [GlobalSetup]
    public void CheckResults()
    {
        if (ExtensionRange() is < 0 or >= Limit || StaticRange() is < 0 or >= Limit ||
            LockedRange() is < 0 or >= Limit || DecimalRange() is < 0 or >= 100 ||
            MissingText() != "NULL" || NumberText() != "12345" ||
            ByteCount() != 1_048_576 || ByteCountFallback() != -1)
        {
            throw new InvalidOperationException("Unexpected helper result.");
        }
    }

    [Benchmark]
    public long ExtensionRange() => RandomExtensionMethods.NextInt64(_source, Limit);

    [Benchmark]
    public long StaticRange() => StaticRandom.NextInt64(Limit);

    [Benchmark]
    public long LockedRange() => _locked.NextInt64(Limit);

    [Benchmark]
    public decimal DecimalRange() => _source.NextDecimal(100m);

    [Benchmark]
    public string MissingText() => _missing.ToStringNullSafe();

    [Benchmark]
    public string NumberText() => _number.ToStringNullSafe();

    [Benchmark]
    public long ByteCount() => NumericConverter.ConvertToInt64Safe(_bytes, -1);

    [Benchmark]
    public long ByteCountFallback() => NumericConverter.ConvertToInt64Safe(_oversize, -1);
}
