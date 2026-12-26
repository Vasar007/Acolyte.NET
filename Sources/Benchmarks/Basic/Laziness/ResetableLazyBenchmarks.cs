using System;
using Acolyte.Basic.Laziness;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Basic.Laziness;

[MemoryDiagnoser]
public class ResetableLazyBenchmarks
{
    private readonly Lazy<object> _reference = new(() => new object());
    private readonly ResetableLazy<object> _lazy = new(() => new object());

    [GlobalSetup]
    public void Setup()
    {
        if (!ReferenceEquals(Read(), Read()) || !ReferenceEquals(ReadLazy(), ReadLazy()) ||
            ReferenceEquals(Read(), ResetAndRead()))
        {
            throw new InvalidOperationException("Unexpected resetable lazy result.");
        }
    }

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
