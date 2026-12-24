using System;
using System.Numerics;
using Acolyte.Numeric;
using Xunit;

namespace Acolyte.Tests.Numeric;

public sealed class BigIntegerExtensionsTests
{
    public BigIntegerExtensionsTests()
    {
    }

    [Theory]
    [InlineData(0L, 4, 0xFFFFFFFFL)]
    [InlineData(1L, 4, 0xFFFFFFFEL)]
    [InlineData(0x7FL, 1, 0x80L)]
    [InlineData(0x80L, 1, 0x7FL)]
    [InlineData(0x1234L, 4, 0xFFFFEDCBL)]
    [InlineData(0xFFFFFFFFL, 4, 0L)]
    [InlineData(0L, 0, 0L)]
    public void PositiveReverse_NonnegativeValue_InvertsEveryBitOfTheWidth(long value, int width, long expected)
    {
        Assert.Equal(new BigInteger(expected), new BigInteger(value).PositiveReverse(width));
    }

    [Fact]
    public void PositiveReverse_GeneratedValues_AddUpToTheMaximumOfTheWidth()
    {
        var random = new Random(20);
        for (int i = 0; i < 1_000; ++i)
        {
            int width = random.Next(1, 20);
            var bytes = new byte[random.Next(1, width + 1)];
            random.NextBytes(bytes);
            var value = new BigInteger(bytes, isUnsigned: true);

            BigInteger reversed = value.PositiveReverse(width);

            Assert.Equal((BigInteger.One << (8 * width)) - 1, value + reversed);
        }
    }

    [Theory]
    [InlineData(0x1FFL)]
    [InlineData(0xFFFFL)]
    public void PositiveReverse_ValueWiderThanTheWidth_IsRejected(long value)
    {
        Assert.Throws<ArgumentException>(() => new BigInteger(value).PositiveReverse(1));
    }

    [Theory]
    [InlineData(0L, "0")]
    [InlineData(1L, "01")]
    [InlineData(5L, "0101")]
    [InlineData(127L, "01111111")]
    [InlineData(128L, "010000000")]
    [InlineData(256L, "0100000000")]
    [InlineData(-1L, "11111111")]
    [InlineData(-128L, "10000000")]
    [InlineData(-129L, "1111111101111111")]
    [InlineData(-256L, "1111111100000000")]
    public void ToBinaryString_SignedValue_StartsWithTheSign(long value, string expected)
    {
        // A negative value has whole bytes, so that its text keeps the length of earlier versions.
        Assert.Equal(expected, new BigInteger(value).ToBinaryString());
    }
}
