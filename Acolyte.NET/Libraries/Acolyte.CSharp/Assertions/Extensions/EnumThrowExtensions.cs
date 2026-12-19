using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Acolyte.Enumerations;
using Acolyte.Numeric;

namespace Acolyte.Assertions
{
    public static partial class ThrowsExtensions
    {
        /// <summary>
        /// Accepts named constants and, for enums with <see cref="FlagsAttribute" />, combinations
        /// of complete named constants. Zero must have a name.
        /// </summary>
        /// <typeparam name="TEnum">
        /// The enumeration type.
        /// </typeparam>
        /// <param name="enumValue">
        /// The value to validate.
        /// </param>
        /// <param name="paramName">
        /// The name to report in the exception. By default, C# supplies the caller expression.
        /// </param>
        /// <returns>
        /// The original value.
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The value is neither a named constant nor a valid flag combination.
        /// </exception>
        public static TEnum ThrowIfUndefined<TEnum>(
            this TEnum enumValue,
            [CallerArgumentExpression(nameof(enumValue))] string? paramName = null)
            where TEnum : struct, Enum
        {
            if (!EnumValues<TEnum>.Contains(enumValue))
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    enumValue,
                    $"The value is undefined for {typeof(TEnum).Name}."
                );
            }

            return enumValue;
        }

        private static class EnumValues<TEnum>
            where TEnum : struct, Enum
        {
            private static readonly bool IsFlags = EnumHelper.HasFlagsAttribute<TEnum>();
            private static readonly bool HasZero;
            private static readonly ulong DeclaredBits;
            private static readonly ulong SingleBits;
            private static readonly ulong[] Composites = [];

            static EnumValues()
            {
                if (!IsFlags) return;

                var composites = new List<ulong>();
                foreach (TEnum member in Enum.GetValues<TEnum>())
                {
                    ulong bits = GetBits(member);
                    DeclaredBits |= bits;
                    if (bits == 0)
                    {
                        HasZero = true;
                    }
                    else if (MathHelper.IsPowerOf2(bits))
                    {
                        SingleBits |= bits;
                    }
                    else if ((bits & ~SingleBits) != 0 && (composites.Count == 0 || composites[^1] != bits))
                    {
                        // Enum.GetValues sorts by unsigned value, so aliases are adjacent and smaller bits come first.
                        composites.Add(bits);
                    }
                }

                Composites = composites.ToArray();
            }

            public static bool Contains(TEnum value)
            {
                if (!IsFlags) return Enum.IsDefined(value);

                ulong bits = GetBits(value);
                if (bits == 0) return HasZero;
                if ((bits & ~DeclaredBits) != 0) return false;

                ulong remaining = bits & ~SingleBits;
                if (remaining == 0) return true;

                // Match against the original bits because complete groups can overlap.
                foreach (ulong group in Composites)
                {
                    if ((bits & group) != group) continue;
                    remaining &= ~group;
                    if (remaining == 0) return true;
                }

                return false;
            }

            private static ulong GetBits(TEnum value) => Unsafe.SizeOf<TEnum>() switch
            {
                1 => Unsafe.BitCast<TEnum, byte>(value),
                2 => Unsafe.BitCast<TEnum, ushort>(value),
                4 => Unsafe.BitCast<TEnum, uint>(value),
                8 => Unsafe.BitCast<TEnum, ulong>(value),
                _ => throw new NotSupportedException($"Unsupported enum size for {typeof(TEnum).Name}."),
            };
        }
    }
}
