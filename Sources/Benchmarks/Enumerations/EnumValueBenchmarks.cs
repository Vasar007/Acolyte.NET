using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Acolyte.Common;
using Acolyte.Enumerations;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Enumerations;

[MemoryDiagnoser]
public class EnumValueBenchmarks
{
    private const string Text = "Do it first";
    private readonly Access _value = Access.Read | Access.Delete;
    private readonly Access _single = Access.Delete;
    private readonly DayOfWeek _day = DayOfWeek.Friday;
    private readonly Priority _priority = Priority.High;

    [GlobalSetup]
    public void Setup()
    {
        if (!Values().SequenceEqual(Enum.GetValues<DayOfWeek>()) || !Defined() || !SingleFlag() || !AnyFlag() ||
            !SplitFlags().SequenceEqual([Access.Read, Access.Delete]) || AllFlags() != (Access)31 ||
            Maximum() != DayOfWeek.Saturday || Description() != Text || !AnyBit() || !AnyIntegerBit())
        {
            throw new InvalidOperationException("Unexpected enumeration result.");
        }
    }

    [Benchmark]
    public IReadOnlyList<DayOfWeek> Values() => EnumHelper.GetValues<DayOfWeek>();

    [Benchmark]
    public DayOfWeek Maximum() => EnumHelper.GetMaxValue<DayOfWeek>();

    [Benchmark]
    public bool Defined() => _day.IsDefined();

    [Benchmark]
    public Access AllFlags() => EnumHelper.GetAllFlagValues<Access>();

    [Benchmark]
    public bool SingleFlag() => _single.HasOnlyOneFlag();

    [Benchmark]
    public IReadOnlyList<Access> SplitFlags() => _value.FlagsToCollection();

    [Benchmark]
    public bool AnyFlag() => _value.HasAnyFlag(Access.Write, Access.Delete);

    [Benchmark]
    public string Description() => _priority.GetDescription();

    // Call the library method and not the member of the Enum class.
    [Benchmark]
    public bool AnyBit() => ConvertibleExtensions.HasFlag(_value, _single);

    [Benchmark]
    public bool AnyIntegerBit() => ConvertibleExtensions.HasFlag((int)_value, (int)_single);

    [Flags]
    public enum Access { None = 0, Read = 1, Write = 2, Delete = 4, Share = 8, Own = 16, Change = Read | Write | Delete }

    public enum Priority
    {
        Low,

        [Description(Text)]
        High,
    }
}
