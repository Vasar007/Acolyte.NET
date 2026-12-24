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
}
