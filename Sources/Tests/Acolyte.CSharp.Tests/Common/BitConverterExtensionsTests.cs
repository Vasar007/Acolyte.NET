using Acolyte.Common.Bits;
using Xunit;

namespace Acolyte.Tests.Common;

public sealed class BitConverterExtensionsTests
{
    public BitConverterExtensionsTests()
    {
    }

    [Theory]
    [InlineData(0x0123456789ABCDEFUL, 0xEFCDAB8967452301UL, 0xF7B3D591E6A2C480UL)]
    [InlineData(1UL, 0x0100000000000000UL, 0x8000000000000000UL)]
    [InlineData(0xF0F0F0F0CCCCAAAAUL, 0xAAAACCCCF0F0F0F0UL, 0x555533330F0F0F0FUL)]
    public void Reverse_UInt64_ReversesTheBytesOrTheBits(ulong value, ulong bytes, ulong bits)
    {
        Assert.Equal(bytes, value.ReverseBytes());
        Assert.Equal(bits, value.ReverseBits());
    }

    [Theory]
    [InlineData(0x01234567U, 0x67452301U, 0xE6A2C480U)]
    [InlineData(1U, 0x01000000U, 0x80000000U)]
    [InlineData(0xF0CCAA01U, 0x01AACCF0U, 0x8055330FU)]
    public void Reverse_UInt32_ReversesTheBytesOrTheBits(uint value, uint bytes, uint bits)
    {
        Assert.Equal(bytes, value.ReverseBytes());
        Assert.Equal(bits, value.ReverseBits());
    }

    [Theory]
    [InlineData((ushort) 0x0123, (ushort) 0x2301, (ushort) 0xC480)]
    [InlineData((ushort) 1, (ushort) 0x0100, (ushort) 0x8000)]
    [InlineData((ushort) 0xF0AC, (ushort) 0xACF0, (ushort) 0x350F)]
    public void Reverse_UInt16_ReversesTheBytesOrTheBits(ushort value, ushort bytes, ushort bits)
    {
        Assert.Equal(bytes, value.ReverseBytes());
        Assert.Equal(bits, value.ReverseBits());
    }
}
