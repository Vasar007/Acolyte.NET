using System;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Rejects a value that compares less than the specified minimum.
    /// </summary>
    /// <typeparam name="T">
    /// A value type that implements <see cref="IComparable{T}" />.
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
    /// The value compares less than the minimum.
    /// </exception>
    /// <remarks>
    /// The .NET guard uses <see cref="IComparable{T}.CompareTo(T)" />.
    /// For floating-point numbers, NaN sorts before all numbers and compares equal to NaN.
    /// </remarks>
    public static T ThrowIfLessThan<T>(
        this T value,
        T minValue,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IComparable<T>
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(value, minValue, paramName);
        return value;
    }

    /// <summary>
    /// Rejects a value that compares less than or equal to the specified minimum.
    /// </summary>
    /// <typeparam name="T">
    /// A value type that implements <see cref="IComparable{T}" />.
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
    /// The value compares less than or equal to the minimum.
    /// </exception>
    /// <remarks>
    /// The .NET guard uses <see cref="IComparable{T}.CompareTo(T)" />.
    /// For floating-point numbers, NaN sorts before all numbers and compares equal to NaN.
    /// </remarks>
    public static T ThrowIfLessThanOrEqual<T>(
        this T value,
        T minValue,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IComparable<T>
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value, minValue, paramName);
        return value;
    }
}
