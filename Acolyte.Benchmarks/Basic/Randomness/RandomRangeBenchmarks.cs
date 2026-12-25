#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using Acolyte.Basic.Randomness;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Basic.Randomness;

[MemoryDiagnoser]
public class RandomRangeBenchmarks
{
    private const int Seed = 42;
    private const long Limit = 1_000_000;
    private readonly Random _source = new(Seed);
    private readonly ThreadSafeRandom _locked = new(Seed);

    [GlobalSetup]
    public void Setup()
    {
        if (ExtensionRange() is < 0 or >= Limit || StaticRange() is < 0 or >= Limit ||
            LockedRange() is < 0 or >= Limit || DecimalRange() is < 0 or >= 100)
        {
            throw new InvalidOperationException("Unexpected random range result.");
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
}
