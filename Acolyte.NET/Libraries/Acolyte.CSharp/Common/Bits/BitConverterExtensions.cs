using System.Buffers.Binary;

namespace Acolyte.Common.Bits;

/// <summary>
/// Contains extension methods to work with bits.
/// </summary>
/// <remarks>
/// <c>ReverseBytes</c> calls <see cref="BinaryPrimitives.ReverseEndianness(uint)" /> of .NET.
/// It stays because an extension is shorter in a chain of calls, such as <c>value.ReverseBytes().ReverseBits()</c>.
/// .NET reverses the order of the bits only with the instructions of some ARM processors.
/// </remarks>
public static class BitConverterExtensions
{
    /// <summary>
    /// Reverses the byte order of a 16-bit unsigned integer.
    /// </summary>
    /// <param name="value">The number to reorder.</param>
    /// <returns>The number with its bytes in reverse order and the bits within each byte intact.</returns>
    public static ushort ReverseBytes(this ushort value)
    {
        return BinaryPrimitives.ReverseEndianness(value);
    }

    /// <summary>
    /// Reverses the byte order of a 32-bit unsigned integer.
    /// </summary>
    /// <param name="value">The number to reorder.</param>
    /// <returns>The number with its bytes in reverse order and the bits within each byte intact.</returns>
    public static uint ReverseBytes(this uint value)
    {
        return BinaryPrimitives.ReverseEndianness(value);
    }

    /// <summary>
    /// Reverses the byte order of a 64-bit unsigned integer.
    /// </summary>
    /// <param name="value">The number to reorder.</param>
    /// <returns>The number with its bytes in reverse order and the bits within each byte intact.</returns>
    public static ulong ReverseBytes(this ulong value)
    {
        return BinaryPrimitives.ReverseEndianness(value);
    }

    /// <summary>
    /// Reverses all 16 bits of an unsigned integer.
    /// </summary>
    /// <param name="value">The number to reverse.</param>
    /// <returns>The number with all bit positions in reverse order, including leading zeros.</returns>
    public static ushort ReverseBits(this ushort value)
    {
        return (ushort) (((uint) value).ReverseBits() >> 16);
    }

    /// <summary>
    /// Reverses all 32 bits of an unsigned integer.
    /// </summary>
    /// <param name="value">The number to reverse.</param>
    /// <returns>The number with all bit positions in reverse order, including leading zeros.</returns>
    public static uint ReverseBits(this uint value)
    {
        // Reverse the bytes, then swap the halves, the pairs and the single bits in each byte.
        value = BinaryPrimitives.ReverseEndianness(value);
        value = (value >> 4) & 0x0F0F0F0FU | (value & 0x0F0F0F0FU) << 4;
        value = (value >> 2) & 0x33333333U | (value & 0x33333333U) << 2;
        return (value >> 1) & 0x55555555U | (value & 0x55555555U) << 1;
    }

    /// <summary>
    /// Reverses all 64 bits of an unsigned integer.
    /// </summary>
    /// <param name="value">The number to reverse.</param>
    /// <returns>The number with all bit positions in reverse order, including leading zeros.</returns>
    public static ulong ReverseBits(this ulong value)
    {
        value = BinaryPrimitives.ReverseEndianness(value);
        value = (value >> 4) & 0x0F0F0F0F0F0F0F0FUL | (value & 0x0F0F0F0F0F0F0F0FUL) << 4;
        value = (value >> 2) & 0x3333333333333333UL | (value & 0x3333333333333333UL) << 2;
        return (value >> 1) & 0x5555555555555555UL | (value & 0x5555555555555555UL) << 1;
    }
}
