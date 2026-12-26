#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using Acolyte.Basic.Randomness;
using Xunit;

namespace Acolyte.Tests.Basic.Randomness;

public sealed class RandomDurationTests
{
    private const int Seed = 121;
    private static readonly TimeSpan OneTick = TimeSpan.FromTicks(1);

    [Fact]
    public void NextTimeSpan_WithSeed_FollowsTheTickSequenceAcrossTheFullRange()
    {
        var source = new Random(Seed);
        var reference = new Random(Seed);
        var min = TimeSpan.MinValue;
        var max = TimeSpan.MaxValue;

        for (int i = 0; i < 16; ++i)
        {
            long expected = reference.NextInt64(min.Ticks, max.Ticks);
            Assert.Equal(expected, source.NextTimeSpan(min, max).Ticks);
            Assert.Equal(reference.NextInt64(max.Ticks), source.NextTimeSpan(max).Ticks);
        }
    }

    [Fact]
    public void NextTimeSpan_OneTickRange_ReturnsOnlyTheLowerBound()
    {
        var source = new ThreadSafeRandom(Seed);
        var min = TimeSpan.MaxValue - OneTick;
        Assert.Equal(min, source.NextTimeSpan(min, TimeSpan.MaxValue));
        Assert.Equal(min, StaticRandom.NextTimeSpan(min, TimeSpan.MaxValue));
        Assert.Equal(TimeSpan.Zero, source.NextTimeSpan(OneTick));
        Assert.Equal(TimeSpan.Zero, StaticRandom.NextTimeSpan(OneTick));
    }

    [Fact]
    public void NextTimeSpan_EqualBounds_ReturnsTheBound()
    {
        var source = new Random(Seed);
        var bound = TimeSpan.MinValue;
        Assert.Equal(bound, source.NextTimeSpan(bound, bound));
        Assert.Equal(bound, StaticRandom.NextTimeSpan(bound, bound));
        Assert.Equal(TimeSpan.Zero, source.NextTimeSpan(TimeSpan.Zero));
        Assert.Equal(TimeSpan.Zero, StaticRandom.NextTimeSpan(TimeSpan.Zero));
    }

    [Fact]
    public void NextTimeSpan_InvertedBounds_ReportsTheInvalidArgument()
    {
        var source = new Random(Seed);
        var min = TimeSpan.MaxValue;
        var max = TimeSpan.MinValue;
        Assert.Throws<ArgumentOutOfRangeException>("minValue", () => source.NextTimeSpan(min, max));
        Assert.Throws<ArgumentOutOfRangeException>("maxValue", () => source.NextTimeSpan(max));
        Assert.Throws<ArgumentOutOfRangeException>("minValue", () => StaticRandom.NextTimeSpan(min, max));
        Assert.Throws<ArgumentOutOfRangeException>("maxValue", () => StaticRandom.NextTimeSpan(max));
    }

    [Fact]
    public void NextTimeSpan_NullSource_ReportsTheSource()
    {
        // Exercise the runtime guard for callers without nullable analysis.
        Random source = null!;
        Assert.Throws<ArgumentNullException>("random", () => source.NextTimeSpan(OneTick));
        Assert.Throws<ArgumentNullException>("random", () => source.NextTimeSpan(TimeSpan.Zero, OneTick));
    }
}
