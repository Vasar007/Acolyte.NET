using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Acolyte.Assertions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Assertions;

[MemoryDiagnoser]
public class ScalarBenchmarks
{
    private readonly DateTime _date = DateTime.UtcNow;
    private readonly DateTime _local = DateTime.Now;
    private readonly Uri _relative = new("path", UriKind.Relative);
    private readonly Task _task = Task.CompletedTask;
    private readonly Guid _id = Guid.NewGuid();
    private readonly TimeSpan _delay = TimeSpan.FromSeconds(1);
    private readonly Uri _uri = new("https://example.org/");
    private readonly Type _type = typeof(string);
    private readonly string _name = "name";
    private readonly int? _optional = 5;
    private readonly int _number = 5;
    private readonly double _value = 1.5;

    [Benchmark]
    public DateTime Utc() => _date.ThrowIfNotUtc();

    [Benchmark]
    public int Range() => _number.ThrowIfValueIsOutOfRange(0, 10);

    [Benchmark]
    public int Optional() => _optional.ThrowIfNull();

    [Benchmark]
    public int Value() => _number.ThrowIfNullValue();

    [Benchmark]
    public Guid Identifier() => _id.ThrowIfEmpty();

    [Benchmark]
    public string Name() => _name.ThrowIfNullOrWhiteSpace();

    [Benchmark]
    public bool Completed() => ReferenceEquals(_task, _task.ThrowIfFaulted());

    [Benchmark]
    public TimeSpan Delay() => _delay.ThrowIfExceedsTaskDelayLimit();

    [Benchmark]
    public double Finite() => _value.ThrowIfNotFinite();

    [Benchmark]
    public Type Resource() => _type.ThrowIfAnyDisposable();

    [Benchmark]
    public Uri Absolute() => _uri.ThrowIfNotAbsolute();

    [Benchmark]
    public DateTime Local() => _local.ThrowIfNotLocal();

    [Benchmark]
    public DateTime Kind() => _date.ThrowIfNotKind(DateTimeKind.Utc);

    [Benchmark]
    public void Period() => _date.EnsurePeriodIsValidTill(_date);

    [Benchmark]
    public int CustomRange() => _number.ThrowIfValueIsOutOfRange(0, 10, Comparer<int>.Default);

    [Benchmark]
    public int Positive() => _number.ThrowIfNegative();

    [Benchmark]
    public Guid CustomMessage() => _id.ThrowIfEmptyWithCustomError("Missing ID.");

    [Benchmark]
    public string Nonempty() => _name.ThrowIfNullOrEmpty();

    [Benchmark]
    public void Discard() => _task.ThrowIfNullDiscard();

    [Benchmark]
    public TimeSpan Wait() => _delay.ThrowIfExceedsTaskWaitAnyLimit();

    [Benchmark]
    public TimeSpan Duration() => _delay.ThrowIfNegativeDuration();

    [Benchmark]
    public double Number() => _value.ThrowIfNaN();

    [Benchmark]
    public double Infinity() => _value.ThrowIfInfinity();

    [Benchmark]
    public Type Disposable() => _type.ThrowIfDisposable();

    [Benchmark]
    public Type AsyncDisposable() => _type.ThrowIfAsyncDisposable();

    [Benchmark]
    public Type AssignableTo() => _type.ThrowIfIsAssignableTo(typeof(int));

    [Benchmark]
    public Type AssignableFrom() => _type.ThrowIfIsAssignableFrom(typeof(int));

    [Benchmark]
    public Type RequiredTo() => _type.ThrowIfIsNotAssignableTo(typeof(object));

    [Benchmark]
    public Type RequiredFrom() => _type.ThrowIfIsNotAssignableFrom(typeof(string));

    [Benchmark]
    public Uri Relative() => _relative.ThrowIfNotRelative();
}
