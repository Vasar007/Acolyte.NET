using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Rejects a value that compares less than the specified minimum.
    /// </summary>
    /// <typeparam name="T">
    /// A value type that supports comparison operators.
    /// </typeparam>
    /// <param name="value">
    /// The value to validate.
    /// </param>
    /// <param name="minimum">
    /// The inclusive lower bound.
    /// </param>
    /// <param name="paramName">
    /// The argument name to report. By default, C# supplies the caller expression.
    /// </param>
    /// <param name="minimumName">
    /// The name of the lower bound in the error message.
    /// </param>
    /// <returns>
    /// The original value.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The <c>&lt;</c> comparison returns true.
    /// </exception>
    public static T ThrowIfLessThan<T>(
        this T value,
        T minimum,
        [CallerArgumentExpression(nameof(value))] string? paramName = null,
        [CallerArgumentExpression(nameof(minimum))] string? minimumName = null)
        where T : struct, IComparisonOperators<T, T, bool>
    {
        if (value < minimum)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"{paramName} ({value}) must be greater than or equal to {minimumName} ({minimum})."
            );
        }

        return value;
    }

    /// <summary>
    /// Rejects a value that compares less than or equal to the specified minimum.
    /// </summary>
    /// <typeparam name="T">
    /// A value type that supports comparison operators.
    /// </typeparam>
    /// <param name="value">
    /// The value to validate.
    /// </param>
    /// <param name="minimum">
    /// The exclusive lower bound.
    /// </param>
    /// <param name="paramName">
    /// The argument name to report. By default, C# supplies the caller expression.
    /// </param>
    /// <param name="minimumName">
    /// The name of the lower bound in the error message.
    /// </param>
    /// <returns>
    /// The original value.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The <c>&lt;=</c> comparison returns true.
    /// </exception>
    public static T ThrowIfLessThanOrEqual<T>(
        this T value,
        T minimum,
        [CallerArgumentExpression(nameof(value))] string? paramName = null,
        [CallerArgumentExpression(nameof(minimum))] string? minimumName = null)
        where T : struct, IComparisonOperators<T, T, bool>
    {
        if (value <= minimum)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"{paramName} ({value}) must be greater than {minimumName} ({minimum})."
            );
        }

        return value;
    }
}
