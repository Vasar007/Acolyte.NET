#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using Acolyte.Basic.Randomness;
using Xunit;

namespace Acolyte.Tests.Basic.Randomness;

public sealed class RandomDecimalTests
{
    private const decimal SmallestStep = 1e-28m;
    private const int UpperBoundSeed = 1;
    private const int OverflowSeed = 2128;

    [Fact]
    public void NextDecimal_SmallestPositiveMaximum_ReturnsZero()
    {
        var random = new Random(UpperBoundSeed);
        Assert.Equal(0m, random.NextDecimal(SmallestStep));
        Assert.Equal(0m, StaticRandom.NextDecimal(SmallestStep));
    }

    [Fact]
    public void NextDecimal_AdjacentNegativeBounds_ReturnsTheLowerBound()
    {
        const decimal upper = -1m;
        const decimal lower = upper - SmallestStep;
        Assert.Equal(lower, new Random(UpperBoundSeed).NextDecimal(lower, upper));
    }

    [Fact]
    public void NextDecimal_NearTheLargestValue_DoesNotOverflow()
    {
        const decimal upper = decimal.MaxValue;
        const decimal lower = upper - 1;
        Assert.Equal(lower, new Random(OverflowSeed).NextDecimal(lower, upper));
        Assert.Equal(lower, StaticRandom.NextDecimal(lower, upper));
    }

    [Fact]
    public void NextDecimal_NearTheSmallestValue_ReturnsTheOnlyPossibleValue()
    {
        const decimal lower = decimal.MinValue;
        Assert.Equal(lower, new Random(UpperBoundSeed).NextDecimal(lower, lower + 1));
    }

    [Fact]
    public void NextDecimal_FullRange_ReturnsAValueWithinTheBounds()
    {
        var random = new Random(UpperBoundSeed);
        decimal value = random.NextDecimal(decimal.MinValue, decimal.MaxValue);
        Assert.InRange(value, decimal.MinValue, decimal.MaxValue - 1);
    }

    [Fact]
    public void NextDecimal_FractionalBounds_PreservesTheSeededResult()
    {
        var random = new Random(UpperBoundSeed);
        Assert.Equal(16.910809231305585519200820734m, random.NextDecimal(10.5m, 20.25m));
    }

    [Fact]
    public void NextDecimal_UnitRange_PreservesTheSample()
    {
        decimal sample = new Random(UpperBoundSeed).NextDecimal();
        Assert.Equal(sample, new Random(UpperBoundSeed).NextDecimal(0m, 1m));
    }
}
