using System;
using System.Runtime.CompilerServices;
using Acolyte.Enumerations;

namespace Acolyte.Assertions
{
    public static partial class ThrowsExtensions
    {
        /// <summary>
        /// Checks that enumeration value is defined.
        /// </summary>
        /// <typeparam name="TEnum">An enumeration type which provides values for check.</typeparam>
        /// <param name="enumValue">An enumeration value to check.</param>
        /// <param name="paramName">
        /// The name to report in the exception. If omitted, C# supplies the caller expression.
        /// </param>
        /// <param name="assertOnFlags">
        /// If this parameter is equal to <see langword="true" />, check will ignore
        /// <see cref="FlagsAttribute" />.
        /// </param>
        /// <returns>The original enumeration value.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="enumValue" /> is not defined for the <typeparamref name="TEnum" /> type.
        /// </exception>
        public static TEnum ThrowIfUndefined<TEnum>(this TEnum enumValue,
            string? paramName, bool assertOnFlags)
            where TEnum : struct, Enum
        {
            // Assert on enumeration with FlagsAttribute could be dangerous
            // because such enumeration can have undefined but valid values.
            if (!Enum.IsDefined(enumValue) && (assertOnFlags || !EnumHelper.HasFlagsAttribute<TEnum>()))
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    enumValue,
                    $"Enum value '{enumValue.ToString()}' of type " +
                    $"'{typeof(TEnum).Name}' is undefined."
                );
            }

            return enumValue;
        }

        /// <summary>
        /// Rejects undefined enum values and optionally checks flag combinations.
        /// By default, the exception names the expression that the caller passed.
        /// </summary>
        public static TEnum ThrowIfUndefined<TEnum>(
            this TEnum enumValue,
            bool assertOnFlags,
            [CallerArgumentExpression(nameof(enumValue))] string? expression = null)
            where TEnum : struct, Enum
        {
            return enumValue.ThrowIfUndefined(expression, assertOnFlags);
        }

        /// <summary>
        /// Checks that enumeration value is defined. If enumeration has
        /// <see cref="FlagsAttribute" />, check will be skipped.
        /// </summary>
        /// <typeparam name="TEnum">An enumeration type which provides values for check.</typeparam>
        /// <param name="enumValue">An enumeration value to check.</param>
        /// <param name="paramName">
        /// The name to report in the exception. If omitted, C# supplies the caller expression.
        /// </param>
        /// <returns>The original enumeration value.</returns>
        /// <inheritdoc cref="ThrowIfUndefined{TEnum}(TEnum, string, bool)" />
        public static TEnum ThrowIfUndefined<TEnum>(
            this TEnum enumValue,
            [CallerArgumentExpression(nameof(enumValue))] string? paramName = null)
            where TEnum : struct, Enum
        {
            return enumValue.ThrowIfUndefined(paramName, assertOnFlags: false);
        }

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
        public static TEnum ThrowIfInvalidFlags<TEnum>(
            this TEnum enumValue,
            [CallerArgumentExpression(nameof(enumValue))] string? paramName = null)
            where TEnum : struct, Enum
        {
            if (!Enum.IsDefined(enumValue) && !FlagCombinations<TEnum>.Contains(enumValue))
            {
                throw new ArgumentOutOfRangeException(
                    paramName,
                    enumValue,
                    $"Expected a named value or a valid flag combination for {typeof(TEnum).Name}."
                );
            }

            return enumValue;
        }

        private static class FlagCombinations<TEnum>
            where TEnum : struct, Enum
        {
            private static readonly TEnum[] DeclaredFlags =
                EnumHelper.HasFlagsAttribute<TEnum>() ? Enum.GetValues<TEnum>() : [];

            public static bool Contains(TEnum value)
            {
                ulong bits = GetBits(value);
                if (bits == 0) return false;

                // A composite contributes only if the input contains all its bits. Composites can overlap.
                ulong covered = 0;
                foreach (TEnum flag in DeclaredFlags)
                {
                    if (value.HasFlag(flag)) covered |= GetBits(flag);
                }

                return covered == bits;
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
