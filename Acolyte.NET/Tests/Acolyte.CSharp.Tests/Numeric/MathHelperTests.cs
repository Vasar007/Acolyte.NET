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
