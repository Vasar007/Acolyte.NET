using System;
using Acolyte.Basic.DateAndTime;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Basic.DateAndTime;

[MemoryDiagnoser]
public class DatePartBenchmarks
{
    private DateTime _first = new(2024, 2, 29, 10, 20, 30, 400, DateTimeKind.Utc);
    private DateTime _second = new(2024, 2, 29, 10, 20, 30, 700, DateTimeKind.Utc);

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
