using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Linq;
using Acolyte.Numeric;

namespace Acolyte.Enumerations
{
    /// <summary>
    /// Contains common logic to work with enumeration values.
    /// </summary>
    public static class EnumHelper
    {
        /// <summary>
        /// Gets the default case rule. Name comparisons distinguish uppercase and lowercase letters.
        /// </summary>
        public static bool DefaultIgnoreCase { get; } = false;


        #region To Object

        /// <summary>
        /// Converts an integer to the enumeration type without testing for a named constant.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="value">The integer to convert.</param>
        /// <returns>The enumeration value with the supplied numeric representation.</returns>
        /// <exception cref="ArgumentNullException">The value is null.</exception>
        /// <exception cref="ArgumentException">The input has an unsupported type.</exception>
        public static TEnum ToObject<TEnum>(object value)
            where TEnum : struct, Enum
        {
            return (TEnum) Enum.ToObject(typeof(TEnum), value);
        }

        #endregion

        #region Enum Values

        /// <summary>
        /// Lists the declared enumeration values.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <returns>The values in unsigned numeric order, with an entry for each alias.</returns>
        public static IReadOnlyList<TEnum> GetValues<TEnum>()
            where TEnum : struct, Enum
        {
            return Enum.GetValues(typeof(TEnum))
                .Cast<TEnum>()
                .ToReadOnlyList();
        }

        /// <summary>
        /// Finds the greatest declared value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <returns>The maximum according to the enumeration comparer.</returns>
        /// <exception cref="InvalidOperationException">The enumeration declares no values.</exception>
        public static TEnum GetMaxValue<TEnum>()
            where TEnum : struct, Enum
        {
            return GetValues<TEnum>().Max();
        }

        /// <summary>
        /// Finds the least declared value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <returns>The minimum according to the enumeration comparer.</returns>
        /// <exception cref="InvalidOperationException">The enumeration declares no values.</exception>
        public static TEnum GetMinValue<TEnum>()
            where TEnum : struct, Enum
        {
            return GetValues<TEnum>().Min();
        }

        /// <summary>
        /// Combines the declared single-bit flags with a bitwise OR.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <returns>The resulting mask.</returns>
        /// <exception cref="InvalidOperationException">The enumeration has no single-bit flags.</exception>
        /// <exception cref="NotSupportedException">The underlying numeric type is unsupported.</exception>
        public static TEnum GetAllFlagValues<TEnum>()
            where TEnum : struct, Enum
        {
            var uniqueFlags = GetUniqueFlagValues<TEnum>();
            if (uniqueFlags.IsNullOrEmpty())
                throw new InvalidOperationException($"Failed to process enum of type [{typeof(TEnum).Name}]: it is enum type without {nameof(FlagsAttribute)}.");

            Type underlyingType = Enum.GetUnderlyingType(typeof(TEnum));
            TypeCode typeCode = Type.GetTypeCode(underlyingType);

            object allValue;
            unchecked
            {
                allValue = typeCode switch
                {
                    TypeCode.SByte => uniqueFlags.Select(e => Convert.ToSByte(e)).Aggregate((seed, flag) => (sbyte) (seed | flag)),
                    TypeCode.Int16 => uniqueFlags.Select(e => Convert.ToInt16(e)).Aggregate((seed, flag) => (short) (seed | flag)),
                    TypeCode.Int32 => uniqueFlags.Select(e => Convert.ToInt32(e)).Aggregate((seed, flag) => seed | flag),
                    TypeCode.Int64 => uniqueFlags.Select(e => Convert.ToInt64(e)).Aggregate((seed, flag) => seed | flag),

                    TypeCode.Byte => uniqueFlags.Select(e => Convert.ToByte(e)).Aggregate((seed, flag) => (byte) (seed | flag)),
                    TypeCode.UInt16 => uniqueFlags.Select(e => Convert.ToUInt16(e)).Aggregate((seed, flag) => (ushort) (seed | flag)),
                    TypeCode.UInt32 => uniqueFlags.Select(e => Convert.ToUInt32(e)).Aggregate((seed, flag) => seed | flag),
                    TypeCode.UInt64 => uniqueFlags.Select(e => Convert.ToUInt64(e)).Aggregate((seed, flag) => seed | flag),

                    _ => throw new NotSupportedException($"Failed to process enum of type [{typeof(TEnum).Name}]. Backing type [{typeCode.ToString()}] is not supported.")
                };
            }

            return ToObject<TEnum>(allValue);
        }

        private static IReadOnlyList<TEnum> GetUniqueFlagValuesFor<TEnum>(Func<TEnum, bool> filter)
           where TEnum : struct, Enum
        {
            IReadOnlyList<TEnum> notUniqueValues = GetValues<TEnum>();

            return notUniqueValues
                .Where(filter)
                .ToReadOnlyList();
        }

        /// <summary>
        /// Filters the declared constants to individual flag values.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <returns>A read-only list without zero or composite values. Aliases can repeat.</returns>
        /// <exception cref="NotSupportedException">The underlying numeric type is unsupported.</exception>
        public static IReadOnlyList<TEnum> GetUniqueFlagValues<TEnum>()
            where TEnum : struct, Enum
        {
            Type underlyingType = Enum.GetUnderlyingType(typeof(TEnum));
            TypeCode typeCode = Type.GetTypeCode(underlyingType);

            return typeCode switch
            {
                TypeCode.SByte => GetUniqueFlagValuesFor<TEnum>(value => MathHelper.IsPowerOf2(Convert.ToSByte(value))),
                TypeCode.Int16 => GetUniqueFlagValuesFor<TEnum>(value => MathHelper.IsPowerOf2(Convert.ToInt16(value))),
                TypeCode.Int32 => GetUniqueFlagValuesFor<TEnum>(value => MathHelper.IsPowerOf2(Convert.ToInt32(value))),
                TypeCode.Int64 => GetUniqueFlagValuesFor<TEnum>(value => MathHelper.IsPowerOf2(Convert.ToInt64(value))),

                TypeCode.Byte => GetUniqueFlagValuesFor<TEnum>(value => MathHelper.IsPowerOf2(Convert.ToByte(value))),
                TypeCode.UInt16 => GetUniqueFlagValuesFor<TEnum>(value => MathHelper.IsPowerOf2(Convert.ToUInt16(value))),
                TypeCode.UInt32 => GetUniqueFlagValuesFor<TEnum>(value => MathHelper.IsPowerOf2(Convert.ToUInt32(value))),
                TypeCode.UInt64 => GetUniqueFlagValuesFor<TEnum>(value => MathHelper.IsPowerOf2(Convert.ToUInt64(value))),

                _ => throw new NotSupportedException($"Failed to process enum of type [{typeof(TEnum).Name}]. Backing type [{typeCode.ToString()}] is not supported.")
            };
        }

        #endregion

        #region Attributes

        /// <summary>
        /// Tests the enumeration declaration for the flags attribute.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <returns><see langword="true"/> if the type declares <see cref="FlagsAttribute"/>.</returns>
        public static bool HasFlagsAttribute<TEnum>()
            where TEnum : struct, Enum
        {
            Type enumType = typeof(TEnum);
            return enumType.IsDefined(typeof(FlagsAttribute), inherit: false);
        }

        #endregion
    }
}
