using System;
using System.Threading;
using Acolyte.Threading;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Threading;

[MemoryDiagnoser]
public class TransitionBenchmarks
{
    private readonly InterlockedSwitch _gate = new();
    private bool _flag;

    [GlobalSetup]
    public void Setup()
    {
        if (!DirectPair() || !FlagPair() || !SwitchPair() || _flag || _gate.IsAcquired)
        {
            throw new InvalidOperationException("Unexpected transition result.");
        }
    }

    [Benchmark]
    public bool DirectPair() =>
        !Interlocked.Exchange(ref _flag, true) & Interlocked.Exchange(ref _flag, false);

    [Benchmark]
    public bool FlagPair() =>
        InterlockedBoolean.TrySet(ref _flag, true) & InterlockedBoolean.TrySet(ref _flag, false);

    [Benchmark]
    public bool SwitchPair() => _gate.TryAcquire() & _gate.TryRelease();
}
