using System;
using Acolyte.Basic.Randomness;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Basic.Randomness;

[MemoryDiagnoser]
public class SharedDurationBenchmarks
{
    private readonly ThreadSafeRandom _locked = new(42);
    private readonly TimeSpan _limit = TimeSpan.FromSeconds(1);

    [GlobalSetup]
    public void Setup()
    {
        TimeSpan shared = SharedDelay();
        TimeSpan locked = LockedDelay();
        if (shared < TimeSpan.Zero || shared >= _limit || locked < TimeSpan.Zero || locked >= _limit)
        {
            throw new InvalidOperationException("Unexpected shared duration result.");
        }
    }

    [Benchmark]
    public TimeSpan SharedDelay() => Random.Shared.NextTimeSpan(_limit);

    [Benchmark]
    public TimeSpan LockedDelay() => _locked.NextTimeSpan(_limit);
}
