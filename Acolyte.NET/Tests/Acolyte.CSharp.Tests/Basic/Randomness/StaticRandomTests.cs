#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using System.Linq;
using Acolyte.Basic.Randomness;
using Xunit;

namespace Acolyte.Tests.Basic.Randomness;

public sealed class StaticRandomTests
{
    private const int Repetitions = 100;

    public StaticRandomTests()
    {
    }

    [Fact]
    public void IntegerMethods_OnePossibleValue_ReturnIt()
    {
        Assert.Equal(0, StaticRandom.Next(1));
        Assert.Equal(-7, StaticRandom.Next(-7, -6));
        Assert.Equal(0L, StaticRandom.NextInt64(1));
        Assert.Equal(long.MinValue, StaticRandom.NextInt64(long.MinValue, long.MinValue + 1));
        Assert.Equal(TimeSpan.Zero, StaticRandom.NextTimeSpan(TimeSpan.FromTicks(1)));
    }

    [Fact]
    public void FractionMethods_AllForms_StayWithinTheBounds()
    {
        for (int i = 0; i < Repetitions; ++i)
        {
            AssertRange(StaticRandom.NextSingle(), 0f, 1f);
            AssertRange(StaticRandom.NextSingle(0.5f), 0f, 0.5f);
            AssertRange(StaticRandom.NextSingle(-2f, -1f), -2f, -1f);
            AssertRange(StaticRandom.NextDouble(), 0d, 1d);
            AssertRange(StaticRandom.NextDouble(0.5d), 0d, 0.5d);
            AssertRange(StaticRandom.NextDouble(-2d, -1d), -2d, -1d);
            AssertRange(StaticRandom.NextDecimal(), 0m, 1m);
            AssertRange(StaticRandom.NextDecimal(-2m, -1m), -2m, -1m);
        }
    }

    [Fact]
    public void NextFullRangeInt32_ManyCalls_ReturnsBothSigns()
    {
        var values = Enumerable.Range(0, Repetitions).Select(_ => StaticRandom.NextFullRangeInt32()).ToList();

        Assert.Contains(values, value => value < 0);
        Assert.Contains(values, value => value > 0);
    }

    [Fact]
    public void Next_ManyCalls_ReturnsEachValueOfASmallRange()
    {
        // One value is absent with a probability below 1E-12.
        int[] expected = { 0, 1, 2 };

        Assert.Equal(expected, Enumerable.Range(0, Repetitions).Select(_ => StaticRandom.Next(3)).Distinct().Order());
        Assert.Equal(
            expected.Select(value => value - 1),
            Enumerable.Range(0, Repetitions).Select(_ => StaticRandom.Next(-1, 2)).Distinct().Order()
        );
    }

    [Fact]
    public void NextBytes_Buffer_IsFilled()
    {
        byte[] buffer = new byte[64];

        StaticRandom.NextBytes(buffer);

        Assert.Contains(buffer, value => value != 0);
    }

    private static void AssertRange<T>(T value, T minimum, T maximum) where T : IComparable<T>
    {
        Assert.True(value.CompareTo(minimum) >= 0 && value.CompareTo(maximum) < 0, $"{value} is outside.");
    }
}
