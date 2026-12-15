using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using Acolyte.Linq;

namespace Acolyte.Enumerations
{
    /// <summary>
    /// Contains extension methods for enumeration values.
    /// </summary>
    public static class EnumExtensions
    {
        #region Check Enum Values

        /// <summary>
        /// Tests for a named enumeration constant.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">The value to inspect.</param>
        /// <returns><see langword="true"/> if a declared constant has this value.</returns>
        public static bool IsDefined<TEnum>(this TEnum enumValue)
            where TEnum : struct, Enum
        {
            return Enum.IsDefined(typeof(TEnum), enumValue);
        }

        /// <summary>
        /// Accepts any value of a flags enumeration, even if some bits have no name.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">The value to inspect.</param>
        /// <returns><see langword="true"/> for a declared constant or any value of a flags enumeration.</returns>
        public static bool IsDefinedOrFlag<TEnum>(this TEnum enumValue)
          where TEnum : struct, Enum
        {
            return enumValue.IsDefined() || EnumHelper.HasFlagsAttribute<TEnum>();
        }

        /// <summary>
        /// Tests whether the value matches a declared single-bit flag.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="value">The value to inspect.</param>
        /// <returns><see langword="true"/> for a matching flag.</returns>
        public static bool HasOnlyOneFlag<TEnum>(this TEnum value)
            where TEnum : struct, Enum
        {
            IReadOnlyList<TEnum> flagValues = EnumHelper.GetUniqueFlagValues<TEnum>();
            return flagValues.Contains(value);
        }

        /// <summary>
        /// Tests each candidate mask against the value.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="value">The value to inspect.</param>
        /// <param name="flagsToCheck">The masks to test. A zero mask always matches.</param>
        /// <returns><see langword="true"/> if all bits of at least one mask are present.</returns>
        /// <exception cref="ArgumentNullException">The mask array is null.</exception>
        public static bool HasAnyFlag<TEnum>(this TEnum value, params TEnum[] flagsToCheck)
            where TEnum : struct, Enum
        {
            return flagsToCheck.Any(flag => value.HasFlag(flag));
        }

        #endregion

        #region Enum Values

        /// <summary>
        /// Splits a mask into the declared flags that it contains.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="value">The value to inspect.</param>
        /// <returns>The matching single-bit values in enumeration order.</returns>
        public static IReadOnlyList<TEnum> FlagsToCollection<TEnum>(this TEnum value)
          where TEnum : struct, Enum
        {
            IReadOnlyList<TEnum> flagValues = EnumHelper.GetUniqueFlagValues<TEnum>();
            return flagValues
                .Where(flagValue => value.HasFlag(flagValue))
                .ToReadOnlyList();
        }

        #endregion

        #region Enum Attributes

        /// <summary>
        /// Reads attributes from the member whose name matches the formatted enumeration value.
        /// </summary>
        /// <typeparam name="TAttribute">The type of attribute to select.</typeparam>
        /// <param name="enumValue">The value that identifies the member.</param>
        /// <returns>The matching attributes or an empty list for an unnamed value.</returns>
        public static IReadOnlyList<TAttribute> GetEnumValueAttributes<TAttribute>(
            this Enum enumValue)
             where TAttribute : Attribute
        {
            Type type = enumValue.GetType();
            IReadOnlyList<MemberInfo> members = type.GetMember(enumValue.ToString());

            if (members.Count == 0) return Array.Empty<TAttribute>();

            MemberInfo member = members[0];

            return member.GetCustomAttributes(typeof(TAttribute), inherit: false)
                .Cast<TAttribute>()
                .ToReadOnlyList();
        }

        /// <summary>
        /// Looks up the description of an enumeration member.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">The value to inspect.</param>
        /// <returns>The first description, or the formatted enumeration value if there is no description.</returns>
        public static string GetDescription<TEnum>(this TEnum enumValue)
            where TEnum : struct, Enum
        {
            IReadOnlyList<DescriptionAttribute> attributes =
                enumValue.GetEnumValueAttributes<DescriptionAttribute>();

            if (attributes.Count > 0) return attributes[0].Description;

            return enumValue.ToString();
        }

        #endregion

        #region Defined Values

        /// <summary>
        /// Replaces unnamed values of ordinary enumerations with a fallback.
        /// </summary>
        /// <typeparam name="TEnum">The enumeration type.</typeparam>
        /// <param name="enumValue">The value to inspect.</param>
        /// <param name="defaultValue">The fallback for an undefined value.</param>
        /// <returns>The original value for a named constant or a flags enumeration, otherwise the fallback.</returns>
        public static TEnum GetDefinedValueOrDefault<TEnum>(this TEnum enumValue,
            TEnum defaultValue)
            where TEnum : struct, Enum
        {
            // Flags are treated as valid values.
            if (enumValue.IsDefinedOrFlag())
                return enumValue;

            return defaultValue;
        }

        #endregion
    }
}
