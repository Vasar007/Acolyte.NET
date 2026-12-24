using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Reflection;
using Acolyte.Assertions;
using Acolyte.Linq;
using Acolyte.Numeric;

namespace Acolyte.Enumerations;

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
        return Enum.IsDefined(enumValue);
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
        // Read the list first, because it rejects unsupported numeric types.
        if (EnumHelper.GetUniqueFlagValues<TEnum>().Count == 0) return false;

        ulong bits = EnumMembers<TEnum>.GetBits(value);
        return MathHelper.IsPowerOf2(bits) && (bits & EnumMembers<TEnum>.SingleBits) != 0;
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
        flagsToCheck.ThrowIfNull();

        foreach (TEnum flag in flagsToCheck)
        {
            if (value.HasFlag(flag)) return true;
        }

        return false;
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
        ulong bits = EnumMembers<TEnum>.GetBits(value) & EnumMembers<TEnum>.SingleBits;

        var result = new List<TEnum>(BitOperations.PopCount(bits));
        foreach (TEnum flagValue in flagValues)
        {
            if (value.HasFlag(flagValue)) result.Add(flagValue);
        }

        return result.AsReadOnly();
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

        // Look only at the constants. An inherited method such as "Equals" can have the same name.
        FieldInfo? member = type.GetField(
            enumValue.ToString(), BindingFlags.Public | BindingFlags.Static
        );

        if (member is null) return Array.Empty<TAttribute>();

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
        return DescriptionCache<TEnum>.Values.TryGetValue(enumValue, out string? description)
            ? description
            : ReadDescription(enumValue);
    }

    private static string ReadDescription<TEnum>(TEnum enumValue)
        where TEnum : struct, Enum
    {
        IReadOnlyList<DescriptionAttribute> attributes =
            enumValue.GetEnumValueAttributes<DescriptionAttribute>();

        string description = attributes.Count > 0
            ? attributes[0].Description
            : enumValue.ToString();

        // A derived attribute can translate its text, so the next call must read it again.
        // Combinations of flags have no names, so only declared values can stay in the cache.
        bool isFixed = attributes.Count == 0 || attributes[0].GetType() == typeof(DescriptionAttribute);
        if (isFixed && enumValue.IsDefined())
        {
            DescriptionCache<TEnum>.Values.TryAdd(enumValue, description);
        }

        return description;
    }

    private static class DescriptionCache<TEnum>
        where TEnum : struct, Enum
    {
        public static ConcurrentDictionary<TEnum, string> Values { get; } = new();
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
