using System;
using System.Collections.Generic;
using System.Linq;

namespace Acolyte.Enumerations;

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
        return EnumMembers<TEnum>.Values;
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
        if (GetUniqueFlagValues<TEnum>().Count == 0)
            throw new InvalidOperationException($"Failed to process enum of type [{typeof(TEnum).Name}]: it is enum type without {nameof(FlagsAttribute)}.");

        return ToObject<TEnum>(EnumMembers<TEnum>.SingleBits);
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
        TypeCode typeCode = Type.GetTypeCode(typeof(TEnum));

        return typeCode is >= TypeCode.SByte and <= TypeCode.UInt64
            ? EnumMembers<TEnum>.SingleBitValues
            : throw new NotSupportedException($"Failed to process enum of type [{typeof(TEnum).Name}]. Backing type [{typeCode.ToString()}] is not supported.");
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
        return FlagsAttributeCache<TEnum>.IsDefined;
    }

    private static class FlagsAttributeCache<TEnum>
        where TEnum : struct, Enum
    {
        public static bool IsDefined { get; } =
            typeof(TEnum).IsDefined(typeof(FlagsAttribute), inherit: false);
    }

    #endregion
}
