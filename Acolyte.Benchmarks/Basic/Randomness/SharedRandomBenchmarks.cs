#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using System.Threading.Tasks;
using Acolyte.Basic.Randomness;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Basic.Randomness;

[MemoryDiagnoser]
public class SharedRandomBenchmarks
{
    private const int Calls = 4_000;
    private readonly byte[] _buffer = new byte[16];

    [GlobalSetup]
    public void Setup()
    {
        if (Next() is < 0 or >= 100 || Int64() is < 0 or >= 1_000_000_000_000 || Double() is < 0 or >= 1)
        {
            throw new InvalidOperationException("Unexpected random value.");
        }
    }

    [Benchmark]
    public int Next() => StaticRandom.Next(100);

    [Benchmark]
    public double Double() => StaticRandom.NextDouble();

    [Benchmark]
    public long Int64() => StaticRandom.NextInt64(1_000_000_000_000);

    [Benchmark]
    public decimal Decimal() => StaticRandom.NextDecimal();

    [Benchmark]
    public void Bytes() => StaticRandom.NextBytes(_buffer);

    [Benchmark(OperationsPerInvoke = 8 * Calls)]
    public void EightWorkers()
    {
        Parallel.For(0, 8, new ParallelOptions { MaxDegreeOfParallelism = 8 }, static _ =>
        {
            for (int i = 0; i < Calls; ++i) StaticRandom.Next(100);
        });
    }
}
