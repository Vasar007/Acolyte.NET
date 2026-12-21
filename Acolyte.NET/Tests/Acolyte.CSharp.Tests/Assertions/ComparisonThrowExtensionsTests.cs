using System;
using Acolyte.Assertions;
using Acolyte.Basic.Randomness;
using Acolyte.Tests.Creators;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class ComparisonThrowExtensionsTests
{
    [Fact]
    public void ThrowIfLessThan_InclusiveMinimum_AcceptsBothSignsOfZero()
    {
        decimal zero = decimal.Round(-0.4m);
        Assert.True(decimal.IsNegative(zero));
        Assert.Equal(zero, zero.ThrowIfLessThan(0m));
        Assert.Equal(0m, 0m.ThrowIfLessThan(zero));
    }

    [Fact]
    public void ThrowIfLessThan_LowerValue_ReportsTheCallerAndValue()
    {
        int[] counts = [2];
        const int minimum = 3;
        var error = Assert.Throws<ArgumentOutOfRangeException>(
            "counts[0]",
            () => counts[0].ThrowIfLessThan(minimum)
        );

        Assert.Equal(counts[0], error.ActualValue);
        Assert.Contains(minimum.ToString(), error.Message);
        Assert.Equal(minimum, minimum.ThrowIfLessThan(minimum));
        Assert.Equal(minimum, minimum.ThrowIfLessThan(counts[0]));
    }

    [Fact]
    public void ThrowIfLessThanOrEqual_ExclusiveMinimum_RejectsEqualityAndLowerValues()
    {
        const long minimum = 7L;
        const long above = minimum + 1;
        const string name = "limit";

        var error = Assert.Throws<ArgumentOutOfRangeException>(
            name,
            () => minimum.ThrowIfLessThanOrEqual(minimum, name)
        );

        Assert.Equal(minimum, error.ActualValue);
        Assert.Throws<ArgumentOutOfRangeException>(nameof(minimum), () => minimum.ThrowIfLessThanOrEqual(above));
        Assert.Equal(above, above.ThrowIfLessThanOrEqual(minimum));
    }

    [Fact]
    public void ComparisonGuards_UnorderedValue_FollowTheOperators()
    {
        Assert.True(double.IsNaN(double.NaN.ThrowIfLessThan(0d)));
        Assert.True(double.IsNaN(double.NaN.ThrowIfLessThanOrEqual(0d)));
    }

    [Fact]
    public void RandomRanges_EqualBounds_KeepTheUpperArgumentAndActualValue()
    {
        var random = new Random(42);
        const int bound = 1;
        const string name = "maxValue";

        var error = Assert.Throws<ArgumentOutOfRangeException>(name, () => random.NextDecimal(bound, bound));
        Assert.Equal((decimal) bound, error.ActualValue);
        Assert.Contains("minValue", error.Message);
        Assert.Throws<ArgumentOutOfRangeException>(name, () => random.NextDouble(bound, bound));
        Assert.Throws<ArgumentOutOfRangeException>(name, () => random.NextSingle(bound, bound));
    }

    [Fact]
    public void CreateRandomString_NonPositiveLength_ReportsLength()
    {
        Assert.Throws<ArgumentOutOfRangeException>("length", () => TestDataCreator.CreateRandomString(0));
    }
}
