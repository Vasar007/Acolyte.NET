using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Returns the input unless it is null or the caller rejects non-nullable value types.
    /// </summary>
    [return: NotNull]
    public static T ThrowIfNullValue<T>(
        [NotNull] this T? obj,
        bool assertOnPureValueTypes,
        [CallerArgumentExpression(nameof(obj))] string? paramName = null)
    {
        if (assertOnPureValueTypes && default(T) is not null)
        {
            throw new ArgumentException($"The type {typeof(T).Name} cannot be null.", paramName);
        }

        ArgumentNullException.ThrowIfNull(obj, paramName);
        return obj;
    }

    /// <summary>
    /// Returns the input or throws if it is null. Supports unconstrained generic types.
    /// </summary>
    [return: NotNull]
    public static T ThrowIfNullValue<T>(
        [NotNull] this T? obj,
        [CallerArgumentExpression(nameof(obj))] string? paramName = null)
    {
        return obj.ThrowIfNullValue(DefaultAssertOnPureValueTypes, paramName);
    }

    /// <summary>
    /// Returns the reference or throws if it is null.
    /// </summary>
    [return: NotNull]
    public static T ThrowIfNull<T>(
        [NotNull] this T? obj,
        [CallerArgumentExpression(nameof(obj))] string? paramName = null)
        where T : class?
    {
        ArgumentNullException.ThrowIfNull(obj, paramName);
        return obj;
    }

    /// <summary>
    /// Returns the value if it falls within the inclusive bounds under the specified comparer.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The value falls outside the bounds.
    /// </exception>
    [return: NotNull]
    public static T ThrowIfOutOfRange<T>(
        [NotNull] this T value,
        T includedLowerBound,
        T includedUpperBound,
        IComparer<T> comparer,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(value, paramName);
        ArgumentNullException.ThrowIfNull(includedLowerBound);
        ArgumentNullException.ThrowIfNull(includedUpperBound);
        ArgumentNullException.ThrowIfNull(comparer);

        if (comparer.Compare(value, includedLowerBound) < 0 || comparer.Compare(value, includedUpperBound) > 0)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                value,
                $"Expected a value in the range [{includedLowerBound}, {includedUpperBound}]."
            );
        }

        return value;
    }

    /// <summary>
    /// Returns the value if it falls within the inclusive bounds under the default comparer.
    /// </summary>
    [return: NotNull]
    public static T ThrowIfOutOfRange<T>(
        [NotNull] this T value,
        T includedLowerBound,
        T includedUpperBound,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : notnull, IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(value, paramName);
        ArgumentNullException.ThrowIfNull(includedLowerBound);
        ArgumentNullException.ThrowIfNull(includedUpperBound);
        ArgumentOutOfRangeException.ThrowIfLessThan(value, includedLowerBound, paramName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, includedUpperBound, paramName);
        return value;
    }
}
