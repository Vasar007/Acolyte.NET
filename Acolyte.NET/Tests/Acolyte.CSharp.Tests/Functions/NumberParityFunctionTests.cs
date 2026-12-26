#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using Acolyte.Functions;
using Xunit;

namespace Acolyte.Tests.Functions;

public sealed class NumberParityFunctionTests
{
    public NumberParityFunctionTests()
    {
    }

    [Theory]
    [InlineData(int.MinValue, true)]
    [InlineData(-3, false)]
    [InlineData(0, true)]
    [InlineData(int.MaxValue, false)]
    public void IsEven_BothSignsAndLimits_TestsTheLastBit(int value, bool expected)
    {
        Assert.Equal(expected, NumberParityFunction.IsEven(value));
        Assert.Equal(expected, NumberParityFunction.IsEven((long) value));
    }

    [Fact]
    public void ReturnNullIfOdd_BothTypes_KeepsOnlyEvenNumbers()
    {
        const long largeEven = long.MaxValue - 1;

        Assert.Equal(2, NumberParityFunction.ReturnNullIfOdd(2));
        Assert.Null(NumberParityFunction.ReturnNullIfOdd(3));
        Assert.Equal(largeEven, NumberParityFunction.ReturnNullIfOdd(largeEven));
        Assert.Null(NumberParityFunction.ReturnNullIfOdd(long.MaxValue));
    }
}
