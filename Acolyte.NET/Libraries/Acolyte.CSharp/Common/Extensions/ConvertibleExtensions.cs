using System;
using Acolyte.Assertions;

namespace Acolyte.Common
{
    /// <summary>
    /// Provides bit tests for values with integer type codes.
    /// </summary>
    public static class ConvertibleExtensions
    {
        /// <summary>
        /// Tests whether the value and the mask share any set bits.
        /// </summary>
        /// <typeparam name="TConvertible">The type of the value and the mask.</typeparam>
        /// <param name="value">The value to inspect.</param>
        /// <param name="flag">The bit mask to apply.</param>
        /// <returns><see langword="true" /> if at least one bit matches. A zero mask always returns <see langword="false" />.</returns>
        /// <exception cref="System.ArgumentNullException">
        /// <paramref name="value" /> or <paramref name="flag" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="NotSupportedException">
        /// The type code of <paramref name="value" /> does not represent an integer.
        /// </exception>
        public static bool HasFlag<TConvertible>(this TConvertible value, TConvertible flag)
            where TConvertible : IConvertible
        {
            value.ThrowIfNullValue(nameof(value));
            flag.ThrowIfNullValue(nameof(flag));

            // Get the type code of the input value.
            TypeCode typeCode = value.GetTypeCode();

            // If the underlying type of the flag is signed.
            if (typeCode == TypeCode.SByte || typeCode == TypeCode.Int16 ||
                typeCode == TypeCode.Int32 || typeCode == TypeCode.Int64)
            {
                return (Convert.ToInt64(value) & Convert.ToInt64(flag)) != 0;
            }

            // If the underlying type of the flag is unsigned.
            if (typeCode == TypeCode.Byte || typeCode == TypeCode.UInt16 ||
                typeCode == TypeCode.UInt32 || typeCode == TypeCode.UInt64)
            {
                return (Convert.ToUInt64(value) & Convert.ToUInt64(flag)) != 0;
            }

            // Unsupported flag type.
            throw new NotSupportedException(
                $"The comparison of the type {flag.GetType().Name} is not implemented."
            );
        }
    }
}
