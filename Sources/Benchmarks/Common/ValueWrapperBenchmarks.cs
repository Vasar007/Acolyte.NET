using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Common;
using Acolyte.Common.Monads;
using Acolyte.Linq.Expressions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Common;

[MemoryDiagnoser]
public class ValueWrapperBenchmarks
{
    private const string Reason = "reason";
    private const int Fallback = 5;
    private readonly Result<int, string> _result = Result.Ok(1);
    private readonly Result<int, string> _sameResult = Result.Ok(1);
    private readonly Reasonable<int> _reasonable = 1.Because(Reason);
    private readonly Reasonable<int> _sameReasonable = 1.Because(Reason);
    private readonly string? _missing = null;
    private readonly int _number = 2;
    private readonly DayOfWeek _day = DayOfWeek.Friday;
    private readonly (int, int, int) _tuple = (1, 2, 3);

    [GlobalSetup]
    public void Setup()
    {
        if (!EqualResults() || !EqualReasonables() || DefaultReasonable() || MissingWithDefault() != Fallback ||
            Applied() != 4 || TupleItems() != 6 || CastEnum() != (int)DayOfWeek.Friday)
        {
            throw new InvalidOperationException("Unexpected wrapper result.");
        }
    }

    [Benchmark]
    public bool EqualResults() => _result.Equals(_sameResult);

    [Benchmark]
    public bool EqualReasonables() => _reasonable.Equals(_sameReasonable);

    [Benchmark]
    public bool DefaultReasonable() => _reasonable.IsDefault;

    [Benchmark]
    public int MissingWithDefault() => _missing.With(static text => text.Length, Fallback);

    [Benchmark]
    public int Applied() => _number.ApplyIf(static value => value == 2, static value => value * 2);

    [Benchmark]
    public int CastEnum() => CastTo<int>.From(_day);

    [Benchmark]
    public int TupleItems()
    {
        int sum = 0;
        foreach (int item in _tuple.ToEnumerable()) sum += item;
        return sum;
    }
}
