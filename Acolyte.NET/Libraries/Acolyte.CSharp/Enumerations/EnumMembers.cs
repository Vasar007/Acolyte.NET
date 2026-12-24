using System;
using System.Collections.Generic;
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

    /// <summary>
    /// Keeps the declared values that have one bit.
    /// </summary>
    public static class Flags
    {
        // The runtime compiles this code again for each enumeration type, so it does not use LINQ.
        private static readonly TEnum[] _values = Array.FindAll(
            Enum.GetValues<TEnum>(), static value => MathHelper.IsPowerOf2(GetBits(value))
        );

        public static IReadOnlyList<TEnum> Values { get; } = Array.AsReadOnly(_values);

        /// <summary>
        /// Gets the combination of all values.
        /// </summary>
        public static ulong Bits { get; } = Combine(_values);

        private static ulong Combine(TEnum[] values)
        {
            ulong bits = 0;
            foreach (TEnum value in values)
            {
                bits |= GetBits(value);
            }

            return bits;
        }
    }
}
