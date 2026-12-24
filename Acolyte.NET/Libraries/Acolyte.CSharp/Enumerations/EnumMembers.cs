using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Acolyte.Numeric;

namespace Acolyte.Enumerations;

/// <summary>
/// Reads the declaration of an enumeration type one time and keeps the result.
/// </summary>
/// <typeparam name="TEnum">The enumeration type.</typeparam>
internal static class EnumMembers<TEnum>
    where TEnum : struct, Enum
{
    public static IReadOnlyList<TEnum> Values { get; } = Array.AsReadOnly(Enum.GetValues<TEnum>());

    public static IReadOnlyList<TEnum> SingleBitValues { get; } =
        Array.AsReadOnly(Values.Where(value => MathHelper.IsPowerOf2(GetBits(value))).ToArray());

    /// <summary>
    /// Gets the combination of all values that have one bit.
    /// </summary>
    public static ulong SingleBits { get; } =
        SingleBitValues.Aggregate(0UL, (bits, value) => bits | GetBits(value));

    /// <summary>
    /// Gets the bits of the value without an extension of the sign.
    /// </summary>
    public static ulong GetBits(TEnum value) => Unsafe.SizeOf<TEnum>() switch
    {
        1 => Unsafe.BitCast<TEnum, byte>(value),
        2 => Unsafe.BitCast<TEnum, ushort>(value),
        4 => Unsafe.BitCast<TEnum, uint>(value),
        8 => Unsafe.BitCast<TEnum, ulong>(value),
        _ => throw new NotSupportedException($"Unsupported enum size for {typeof(TEnum).Name}."),
    };
}
