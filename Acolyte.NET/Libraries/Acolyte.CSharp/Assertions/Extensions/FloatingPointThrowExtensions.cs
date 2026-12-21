using System;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Rejects NaN and allows either infinity.
    /// </summary>
    public static T ThrowIfNaN<T>(
        this T value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IFloatingPointIeee754<T>
    {
        ArgumentOutOfRangeException.ThrowIfEqual(value, T.NaN, paramName);
        return value;
    }

    /// <summary>
    /// Rejects positive and negative infinity. NaN passes this guard.
    /// </summary>
    public static T ThrowIfInfinity<T>(
        this T value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IFloatingPointIeee754<T>
    {
        ArgumentOutOfRangeException.ThrowIfEqual(value, T.PositiveInfinity, paramName);
        ArgumentOutOfRangeException.ThrowIfEqual(value, T.NegativeInfinity, paramName);
        return value;
    }

    /// <summary>
    /// Rejects NaN and both infinities.
    /// </summary>
    public static T ThrowIfNotFinite<T>(
        this T value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct, IFloatingPointIeee754<T>
    {
        return value.ThrowIfNaN(paramName).ThrowIfInfinity(paramName);
    }
}
