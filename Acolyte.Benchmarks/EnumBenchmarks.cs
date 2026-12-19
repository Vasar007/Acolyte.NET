using System;
using System.Runtime.CompilerServices;
using Acolyte.Assertions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks;

public enum Plain : byte { Zero, One, Two, Three, Four, Five, Six, Seven }

[Flags]
public enum Independent : byte { None = 0, A = 1, B = 2, C = 4, D = 8 }

[Flags]
public enum Overlap : byte { AB = 3, BC = 6, CD = 12 }

public enum Ordinary { One = 1, Seven = 7 }

public enum Sparse : long { One = 1, Seven = 7, Hundred = 100, High = long.MaxValue }

[Flags]
public enum Signed : long { A = 1, B = 2, C = 4, High = long.MinValue }

[MemoryDiagnoser]
[GenericTypeArguments(typeof(Plain))]
[GenericTypeArguments(typeof(Independent))]
[GenericTypeArguments(typeof(Overlap))]
[GenericTypeArguments(typeof(Ordinary))]
[GenericTypeArguments(typeof(Sparse))]
[GenericTypeArguments(typeof(Signed))]
public class EnumBenchmarks<T> where T : struct, Enum
{
    private T _value;

    [ParamsSource(nameof(Cases))]
    public string Case { get; set; } = "Default";

    public string[] Cases
    {
        get
        {
            if (typeof(T).IsDefined(typeof(FlagsAttribute), false)) return ["Named", "Combination"];
            return ["Named"];
        }
    }

    public void SetInput()
    {
        ulong bits = Case == "Named" && typeof(T) == typeof(Independent) ? 1UL
            : Case == "Named" && typeof(T) == typeof(Overlap) ? 3UL
            : typeof(T) == typeof(Signed) ? (1UL << 63) | (Case == "Named" ? 0UL : 7UL)
            : 7UL;
        _value = FromBits(bits);
    }

    [GlobalSetup]
    public void Setup()
    {
        for (int i = 0; i <= byte.MaxValue; i++)
        {
            _value = FromBits((ulong)i);
            bool expected = typeof(T) == typeof(Plain) ? i <= 7
                : typeof(T) == typeof(Independent) ? i <= 15
                : typeof(T) == typeof(Ordinary) ? i is 1 or 7
                : typeof(T) == typeof(Sparse) ? i is 1 or 7 or 100
                : typeof(T) == typeof(Signed) ? i is >= 1 and <= 7
                : i is 3 or 6 or 7 or 12 or 14 or 15;

            CheckAll(expected);
            if (typeof(T) == typeof(Signed))
            {
                _value = FromBits((1UL << 63) | (uint)i);
                CheckAll(i <= 7);
            }
        }

        if (typeof(T) == typeof(Sparse))
        {
            _value = FromBits(long.MaxValue);
            CheckAll(true);
        }

        SetInput();
    }

    private void CheckAll(bool expected)
    {
        Check(nameof(Guard), Guard, expected);
        Check(nameof(NamedFirst), NamedFirst, expected);
        Check(nameof(NoCache), NoCache, expected);
        Check(nameof(CachedValues), CachedValues, expected);
    }

    private void Check(string name, Func<T> validate, bool expected)
    {
        try
        {
            T result = validate();
            if (expected && Bits(result) == Bits(_value)) return;
        }
        catch (ArgumentOutOfRangeException error) when (
            !expected && error.ParamName == nameof(_value) &&
            error.ActualValue is T actual && Bits(actual) == Bits(_value))
        {
            return;
        }

        throw new InvalidOperationException($"{name} failed for {typeof(T).Name} value {Bits(_value)}.");
    }

    [Benchmark(Baseline = true)]
    public T Guard() => _value.ThrowIfUndefined();

    [Benchmark]
    public T NoCache() => Validate(_value, ReadFlags());

    [Benchmark]
    public T NamedFirst() => Enum.IsDefined(_value) ? _value : NoCache();

    [Benchmark]
    public T CachedValues() => Validate(_value, Metadata.Flags);

    private static class Metadata
    {
        internal static readonly T[]? Flags = ReadFlags();
    }

    private static T[]? ReadFlags() => typeof(T).IsDefined(typeof(FlagsAttribute), false) ? Enum.GetValues<T>() : null;

    private static T Validate(T value, T[]? flags)
    {
        if (flags is null)
        {
            if (Enum.IsDefined(value)) return value;
        }
        else
        {
            ulong bits = Bits(value);
            ulong covered = 0;
            foreach (T member in flags)
            {
                ulong group = Bits(member);
                if ((bits & group) != group) continue;
                covered |= group;
                if (covered == bits) return value;
            }
        }

        throw new ArgumentOutOfRangeException(nameof(_value), value, $"The value is undefined for {typeof(T).Name}.");
    }

    private static ulong Bits(T value) => Unsafe.SizeOf<T>() switch
    {
        1 => Unsafe.BitCast<T, byte>(value),
        4 => Unsafe.BitCast<T, uint>(value),
        8 => Unsafe.BitCast<T, ulong>(value),
        _ => throw new NotSupportedException(),
    };

    private static T FromBits(ulong value) => Unsafe.SizeOf<T>() switch
    {
        1 => Unsafe.BitCast<byte, T>((byte)value),
        4 => Unsafe.BitCast<uint, T>((uint)value),
        8 => Unsafe.BitCast<ulong, T>(value),
        _ => throw new NotSupportedException(),
    };
}
