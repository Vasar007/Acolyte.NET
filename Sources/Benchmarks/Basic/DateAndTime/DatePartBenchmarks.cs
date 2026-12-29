using System;
using Acolyte.Basic.DateAndTime;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Basic.DateAndTime;

[MemoryDiagnoser]
public class DatePartBenchmarks
{
    private static readonly DateTime Second = new(2024, 2, 29, 10, 20, 30, DateTimeKind.Utc);

    private readonly DateTime _first = Second.AddMilliseconds(400);
    private readonly DateTime _second = Second.AddMilliseconds(700);

    [GlobalSetup]
    public void Setup()
    {
        if (!SameDay() || !SameSecond() || WholeSecond().Millisecond != 0)
        {
            throw new InvalidOperationException("Unexpected date result.");
        }
    }

    [Benchmark]
    public bool SameDay() => DateTimeExtensions.IsTheSameDay(_first, _second);

    [Benchmark]
    public bool SameSecond() => DateTimeExtensions.IsTheSameTimeExcludeMs(_first, _second);

    [Benchmark]
    public DateTime WholeSecond() => DateTimeExtensions.GetDateTimeWithoutMilliseconds(_first);
}
