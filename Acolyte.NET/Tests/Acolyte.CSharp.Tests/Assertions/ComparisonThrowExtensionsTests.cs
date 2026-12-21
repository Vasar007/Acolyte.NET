using System;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class ComparisonThrowExtensionsTests
{
    public ComparisonThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfLessThan_InclusiveMinimum_AcceptsBothSignsOfZero()
    {
        const decimal zero = 0m;
        decimal negativeZero = decimal.Round(-0.4m);

        Assert.True(decimal.IsNegative(negativeZero.ThrowIfLessThan(zero)));
        Assert.False(decimal.IsNegative(zero.ThrowIfLessThan(negativeZero)));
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
    public void ComparisonGuards_NaN_SortsBeforeNumbersAndEqualsItself()
    {
        const double number = 5d;
        const double missing = double.NaN;

        var error = Assert.Throws<ArgumentOutOfRangeException>(nameof(missing), () => missing.ThrowIfLessThan(number));
        Assert.Equal(missing, error.ActualValue);
        Assert.Throws<ArgumentOutOfRangeException>(nameof(missing), () => missing.ThrowIfLessThanOrEqual(number));
        Assert.Equal(number, number.ThrowIfLessThan(missing));
        Assert.Equal(number, number.ThrowIfLessThanOrEqual(missing));
        Assert.True(double.IsNaN(missing.ThrowIfLessThan(missing)));
        Assert.Throws<ArgumentOutOfRangeException>(nameof(missing), () => missing.ThrowIfLessThanOrEqual(missing));
    }

    [Fact]
    public void ComparisonGuards_ExplicitNullName_LeaveTheParameterNameUnset()
    {
        const int value = 2;
        Assert.Throws<ArgumentOutOfRangeException>(null, () => value.ThrowIfLessThan(value + 1, paramName: null));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => value.ThrowIfLessThanOrEqual(value, paramName: null));
    }
}
