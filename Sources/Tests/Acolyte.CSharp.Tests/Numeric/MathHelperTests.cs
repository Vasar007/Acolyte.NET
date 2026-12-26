#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using Acolyte.Numeric;
using Xunit;

namespace Acolyte.Tests.Numeric;

public sealed class MathHelperTests
{
    public MathHelperTests()
    {
    }

    [Fact]
    public void NumberOfDigits_NegativeValue_ReportsTheValue()
    {
        var error = Assert.Throws<NotImplementedException>(() => MathHelper.NumberOfDigits(-5));

        Assert.Contains($"'{-5}'", error.Message);
    }

    [Theory]
    [InlineData(1e307, 1e307, 100)]
    [InlineData(5e306, 1e307, 50)]
    [InlineData(-1e307, 1e307, -100)]
    [InlineData(1, 3, 100.0 / 3)]
    [InlineData(double.MaxValue, 100, double.MaxValue)]
    [InlineData(1e307, 1, double.PositiveInfinity)]
    [InlineData(double.PositiveInfinity, 1, double.PositiveInfinity)]
    [InlineData(1, 0, 0)]
    public void Percent_Double_IsFiniteForEachFinitePercentage(double current, double total, double expected)
    {
        Assert.Equal(expected, MathHelper.Percent(current, total));
    }

    [Theory]
    [InlineData(1e37f, 1e37f, 100)]
    [InlineData(5e36f, 1e37f, 50)]
    [InlineData(-1e37f, 1e37f, -100)]
    [InlineData(1, 3, 100f / 3)]
    [InlineData(0.1f, 3, 0.1f * 100f / 3)]
    [InlineData(float.MaxValue, 100, float.MaxValue)]
    [InlineData(float.MinValue, 100, float.MinValue)]
    [InlineData(1e37f, 1, float.PositiveInfinity)]
    [InlineData(1, 0, 0)]
    public void Percent_Single_IsFiniteForEachFinitePercentage(float current, float total, float expected)
    {
        Assert.Equal(expected, MathHelper.Percent(current, total));
    }

    [Theory]
    [InlineData("", true)]
    [InlineData("0123456789", true)]
    [InlineData("\u0663\u00BD\u2167", true)]
    [InlineData("-1", false)]
    [InlineData("1.5", false)]
    [InlineData("12a", false)]
    public void IsNumeric_Text_AcceptsOnlyUnicodeNumbers(string text, bool expected)
    {
        Assert.Equal(expected, MathHelper.IsNumeric(text));
    }

    [Fact]
    public void IsNumeric_Null_IsRejected()
    {
        Assert.Throws<ArgumentNullException>(() => MathHelper.IsNumeric(null!));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(9, 1)]
    [InlineData(10, 2)]
    [InlineData(99, 2)]
    [InlineData(100, 3)]
    [InlineData(int.MaxValue, 10)]
    public void NumberOfDigits_NonnegativeValue_CountsEachDigit(int value, int expected)
    {
        Assert.Equal(expected, MathHelper.NumberOfDigits(value));
    }

    [Theory]
    [InlineData(6_291_475_812_869_357_144, 6_291_475_812_869_357_144, 100)]
    [InlineData(-2, 3, -66)]
    [InlineData(long.MaxValue, 1, long.MaxValue)]
    [InlineData(long.MinValue, 1, long.MinValue)]
    [InlineData(long.MinValue, long.MaxValue, -100)]
    [InlineData(5, 0, 0)]
    [InlineData(5, -1, 0)]
    public void Percent_Int64_IsExactAndStaysInTheRange(long current, long total, long expected)
    {
        Assert.Equal(expected, MathHelper.Percent(current, total));
    }

    [Fact]
    public void ToDecimalSafe_ValueAtOrBeyondABound_ReturnsTheBound()
    {
        Assert.Equal(decimal.MaxValue, MathHelper.ToDecimalSafe((double) decimal.MaxValue));
        Assert.Equal(decimal.MinValue, MathHelper.ToDecimalSafe((double) decimal.MinValue));
        Assert.Equal(decimal.MaxValue, MathHelper.ToDecimalSafe(double.PositiveInfinity));
        Assert.Equal(0m, MathHelper.ToDecimalSafe(double.NaN));

        double inside = double.BitDecrement((double) decimal.MaxValue);
        Assert.Equal((decimal) inside, MathHelper.ToDecimalSafe(inside));
    }

    [Fact]
    public void IsPowerOf2_SignedValue_RejectsZeroAndNegativeValues()
    {
        Assert.False(MathHelper.IsPowerOf2(sbyte.MinValue));
        Assert.False(MathHelper.IsPowerOf2(short.MinValue));
        Assert.False(MathHelper.IsPowerOf2(int.MinValue));
        Assert.False(MathHelper.IsPowerOf2(long.MinValue));
        Assert.False(MathHelper.IsPowerOf2(0));
        Assert.False(MathHelper.IsPowerOf2(6));
        Assert.True(MathHelper.IsPowerOf2(1));
        Assert.True(MathHelper.IsPowerOf2(1 << 30));
        Assert.True(MathHelper.IsPowerOf2(1L << 62));
    }

    [Theory]
    [InlineData(double.PositiveInfinity, double.PositiveInfinity, 1, true)]
    [InlineData(double.NegativeInfinity, double.NegativeInfinity, 1, true)]
    [InlineData(double.NegativeInfinity, double.PositiveInfinity, 1, false)]
    [InlineData(double.PositiveInfinity, double.PositiveInfinity, 0, false)]
    [InlineData(double.NaN, double.NaN, 1, false)]
    [InlineData(1, 1, 0, false)]
    [InlineData(1, 1.5, 1, true)]
    [InlineData(1, 2, 1, false)]
    public void IsEqual_SpecialValues_KeepTheStrictTolerance(double first, double second, double tolerance, bool expected)
    {
        Assert.Equal(expected, first.IsEqual(second, tolerance));
        Assert.Equal(expected, ((float) first).IsEqual((float) second, (float) tolerance));
    }
}
