using System;
using Acolyte.Linq.Expressions;
using Xunit;

namespace Acolyte.Tests.Linq.Expressions;

public sealed class CastToTests
{
    private const int TooLargeForByte = 257;

    public CastToTests()
    {
    }

    [Fact]
    public void From_ConvertibleValue_WrapsOrThrowsOnOverflow()
    {
        Assert.Equal((byte) 1, CastTo<byte>.From(TooLargeForByte));
        Assert.Equal((byte) 200, CastTo<byte>.FromChecked(200));
        Assert.Throws<OverflowException>(() => CastTo<byte>.FromChecked(TooLargeForByte));
        Assert.Equal(DayOfWeek.Friday, CastTo<DayOfWeek>.From(5));
    }

    [Fact]
    public void FromChecked_TypeWithCheckedOperator_ThrowsOnOverflow()
    {
        Int128 large = (Int128) int.MaxValue + 1;

        Assert.Equal(int.MinValue, CastTo<int>.From(large));
        Assert.Equal(int.MaxValue, CastTo<int>.FromChecked(large - 1));
        Assert.Throws<OverflowException>(() => CastTo<int>.FromChecked(large));
        Assert.Throws<OverflowException>(() => CastTo<int?>.FromChecked<Int128?>(large));
        Assert.Throws<OverflowException>(() => CastTo<byte>.FromChecked((Half) 300));
        Assert.Throws<OverflowException>(() => CastTo<Int128>.FromChecked(1e40));
        Assert.Throws<OverflowException>(() => CastTo<int>.FromChecked(decimal.MaxValue));
    }

    [Fact]
    public void From_NoConversion_ThrowsTheSameExceptionOnEachCall()
    {
        for (int i = 0; i < 2; ++i)
        {
            Assert.Throws<InvalidOperationException>(() => CastTo<int>.From("5"));
            Assert.Throws<InvalidOperationException>(() => CastTo<int>.FromChecked("5"));
        }
    }

    [Fact]
    public void From_NullReference_Throws()
    {
        Assert.Throws<ArgumentNullException>("source", () => CastTo<object>.From<string>(null!));
    }
}
