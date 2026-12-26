using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Ranges;
using Xunit;

namespace Acolyte.Tests.Ranges;

public sealed class RangeFactoryTests
{
    private const float SingleLimit = 16_777_216f;
    private const double DoubleLimit = 9_007_199_254_740_992d;

    public RangeFactoryTests()
    {
    }

    [Fact]
    public void StartsWith_NegativeCount_ReportsCountWhenEnumerated()
    {
        const int start = 1;
        const int count = -1;

        AssertInvalidCount(RangeFactory.StartsWith(start, count));
        AssertInvalidCount(RangeFactory.StartsWith((long) start, count));
        AssertInvalidCount(RangeFactory.StartsWith((float) start, count));
        AssertInvalidCount(RangeFactory.StartsWith((double) start, count));
        AssertInvalidCount(RangeFactory.StartsWith((decimal) start, count));
        Assert.Empty(RangeFactory.StartsWith(start, 0));

        static void AssertInvalidCount<T>(IEnumerable<T> values)
        {
            var error = Assert.Throws<ArgumentOutOfRangeException>(nameof(count), () => values.ToArray());
            Assert.Equal(count, error.ActualValue);
        }
    }

    [Fact]
    public void StartsWith_ZeroCountAtTheLowerBound_ReturnsNoElements()
    {
        Assert.Empty(RangeFactory.StartsWith(int.MinValue, 0));
        Assert.Empty(RangeFactory.StartsWith(long.MinValue, 0));
        Assert.Empty(RangeFactory.StartsWith(float.MinValue, 0));
        Assert.Empty(RangeFactory.StartsWith(double.MinValue, 0));
        Assert.Empty(RangeFactory.StartsWith(decimal.MinValue, 0));
        Assert.Equal(new[] { int.MinValue }, RangeFactory.StartsWith(int.MinValue, 1));
    }

    [Fact]
    public void StartsWith_FinalIndexAboveTheUpperBound_ReportsCount()
    {
        Assert.Throws<ArgumentOutOfRangeException>("count", () => RangeFactory.StartsWith(int.MaxValue, 2).ToArray());
        Assert.Equal(new[] { int.MaxValue }, RangeFactory.StartsWith(int.MaxValue, 1));
        // An invalid start has no valid empty range either.
        Assert.Throws<OverflowException>(() => RangeFactory.StartsWith(double.NaN, 0).ToArray());
    }

    [Fact]
    public void For_Int32_ShouldStopAtMaxValue()
    {
        // Arrange.
        const int end = int.MaxValue;
        const int start = end - 1;

        // Act & Assert.
        Assert.Equal(new[] { start, end }, RangeFactory.For(start, end).Take(3));
    }

    [Fact]
    public void For_Int64_ShouldStopAtMaxValue()
    {
        // Arrange.
        const long end = long.MaxValue;
        const long start = end - 1;

        // Act & Assert.
        Assert.Equal(new[] { start, end }, RangeFactory.For(start, end).Take(3));
    }

    [Fact]
    public void For_Decimal_ShouldStopAtMaxValue()
    {
        // Arrange.
        const decimal end = decimal.MaxValue;
        const decimal start = end - 1;

        // Act & Assert.
        Assert.Equal(new[] { start, end }, RangeFactory.For(start, end).Take(3));
    }

    [Fact]
    public void For_FractionalEnd_ShouldStopBeforeCrossingTheBound()
    {
        // Arrange.
        const decimal start = 1.5m;

        // Act & Assert.
        Assert.Equal(new[] { start, 2.5m }, RangeFactory.For(start, 3m).Take(3));
    }

    [Fact]
    public void For_Single_ShouldStopWhenAddingOneMakesNoProgress()
    {
        // Arrange.
        const float start = SingleLimit - 1;
        const float end = SingleLimit + 2;

        // Act & Assert.
        Assert.Equal(new[] { start, SingleLimit }, RangeFactory.For(start, end).Take(3));
    }

    [Fact]
    public void For_Double_ShouldStopWhenAddingOneMakesNoProgress()
    {
        // Arrange.
        const double start = DoubleLimit - 1;
        const double end = DoubleLimit + 2;

        // Act & Assert.
        Assert.Equal(new[] { start, DoubleLimit }, RangeFactory.For(start, end).Take(3));
    }

    [Fact]
    public void StartsWith_Int64_ReturnsTheRequestedNumberOfConsecutiveKeys()
    {
        // Arrange.
        const long firstKey = 1L;
        const int count = 50;
        var expected = Enumerable.Range((int) firstKey, count).Select(key => (long) key);

        // Act.
        var keys = RangeFactory.StartsWith(firstKey, count).Take(count + 1);

        // Assert.
        Assert.Equal(expected, keys);
    }

    [Fact]
    public void StartsWith_Single_ShouldCountPastTheLastConsecutiveInteger()
    {
        // Arrange.
        const int count = (int) SingleLimit + 2;

        // Act.
        var last = RangeFactory.StartsWith(-1f, count).Skip(count - 2).Take(3).ToArray();

        // Assert.
        Assert.Equal(new[] { SingleLimit - 1, SingleLimit }, last);
    }
}
