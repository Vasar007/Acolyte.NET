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
    /// <param name="minValue">
    /// The inclusive lower bound.
    /// </param>
    /// <param name="paramName">
    /// The argument name to report. By default, C# supplies the caller expression.
    /// </param>
    /// <returns>
    /// The original value.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The <c>&lt;</c> comparison returns true.
    /// </exception>
    /// <remarks>
    /// If either operand is NaN, the value passes this guard. To reject NaN, first call
    /// <see cref="ThrowIfNaN{T}" /> on each operand. To reject infinities too, use
    /// <see cref="ThrowIfNotFinite{T}" />.
    /// </remarks>
    public static T ThrowIfLessThan<T>(
        this T value,
        T minValue,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IComparisonOperators<T, T, bool>
    {
        if (value < minValue)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"{paramName ?? nameof(value)} ({value}) must be greater than or equal to {nameof(minValue)} ({minValue})."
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
    /// <param name="minValue">
    /// The exclusive lower bound.
    /// </param>
    /// <param name="paramName">
    /// The argument name to report. By default, C# supplies the caller expression.
    /// </param>
    /// <returns>
    /// The original value.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The <c>&lt;=</c> comparison returns true.
    /// </exception>
    /// <remarks>
    /// If either operand is NaN, the value passes this guard. To reject NaN, first call
    /// <see cref="ThrowIfNaN{T}" /> on each operand. To reject infinities too, use
    /// <see cref="ThrowIfNotFinite{T}" />.
    /// </remarks>
    public static T ThrowIfLessThanOrEqual<T>(
        this T value,
        T minValue,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IComparisonOperators<T, T, bool>
    {
        if (value <= minValue)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"{paramName ?? nameof(value)} ({value}) must be greater than {nameof(minValue)} ({minValue})."
            );
        }

        return value;
    }
}
