using System;
using System.Threading;
using Acolyte.Basic.Laziness;
using Acolyte.Threading;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks;

[MemoryDiagnoser]
public class TransitionBenchmarks
{
    private readonly InterlockedSwitch _gate = new();
    private bool _flag;
    private readonly Lazy<object> _reference = new(() => new object());
    private readonly ResetableLazy<object> _lazy = new(() => new object());

    [GlobalSetup]
    public void Setup()
    {
        if (!DirectPair() || !FlagPair() || !SwitchPair() || _flag || _gate.IsAcquired ||
            !ReferenceEquals(Read(), Read()) || !ReferenceEquals(ReadLazy(), ReadLazy()) ||
            ReferenceEquals(Read(), ResetAndRead()))
        {
            throw new InvalidOperationException("Unexpected transition.");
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

    [Benchmark]
    public object ReadLazy() => _reference.Value;

    [Benchmark]
    public object Read() => _lazy.Value;

    [Benchmark]
    public object ResetAndRead()
    {
        _lazy.Reset();
        return _lazy.Value;
    }
}
