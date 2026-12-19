using System;
using System.Runtime.CompilerServices;
using Acolyte.Enumerations;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Rejects undefined values. Set <paramref name="assertOnFlags" /> to require a named flag combination.
    /// </summary>
    public static TEnum ThrowIfUndefined<TEnum>(
        this TEnum enumValue,
        bool assertOnFlags,
        [CallerArgumentExpression(nameof(enumValue))] string? paramName = null)
        where TEnum : struct, Enum
    {
        if (!Enum.IsDefined(enumValue) && (assertOnFlags || !EnumHelper.HasFlagsAttribute<TEnum>()))
        {
            throw new ArgumentOutOfRangeException(paramName, enumValue, $"Expected a member of {typeof(TEnum).Name}.");
        }

        return enumValue;
    }

    /// <summary>
    /// Rejects undefined values except for flag enums.
    /// </summary>
    public static TEnum ThrowIfUndefined<TEnum>(
        this TEnum enumValue,
        [CallerArgumentExpression(nameof(enumValue))] string? paramName = null)
        where TEnum : struct, Enum
    {
        return enumValue.ThrowIfUndefined(false, paramName);
    }
}
