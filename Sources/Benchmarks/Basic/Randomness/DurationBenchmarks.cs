using System;
using Acolyte.Basic.Randomness;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Basic.Randomness;

[MemoryDiagnoser]
public class DurationBenchmarks
{
    private const int Seed = 42;
    private readonly Random _direct = new(Seed);
    private readonly Random _source = new(Seed);
    private readonly TimeSpan _min = TimeSpan.FromMilliseconds(20);
    private readonly TimeSpan _max = TimeSpan.FromMilliseconds(200);

    [GlobalSetup]
    public void Setup()
    {
        var value = Direct();
        if (value < _min || value >= _max || value != Duration())
        {
            throw new InvalidOperationException("Unexpected result.");
        }
    }

    [Benchmark(Baseline = true)]
    public TimeSpan Direct() => TimeSpan.FromTicks(_direct.NextInt64(_min.Ticks, _max.Ticks));

    [Benchmark]
    public TimeSpan Duration() => _source.NextTimeSpan(_min, _max);
}
