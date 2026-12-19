using System;
using System.Runtime.CompilerServices;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Returns the date and time or throws if its kind differs from the required kind.
    /// </summary>
    public static DateTime ThrowIfNotKind(
        this DateTime dateTime,
        DateTimeKind kind,
        [CallerArgumentExpression(nameof(dateTime))] string? paramName = null)
    {
        kind.ThrowIfUndefined();
        if (dateTime.Kind != kind)
        {
            throw new ArgumentException($"Expected a date and time of kind {kind}, but got {dateTime.Kind}.", paramName);
        }

        return dateTime;
    }

    /// <summary>
    /// Returns the date and time or throws if its kind is not <see cref="DateTimeKind.Local" />.
    /// </summary>
    public static DateTime ThrowIfNotLocal(
        this DateTime dateTime,
        [CallerArgumentExpression(nameof(dateTime))] string? paramName = null)
    {
        return dateTime.ThrowIfNotKind(DateTimeKind.Local, paramName);
    }

    /// <summary>
    /// Returns the date and time or throws if its kind is not <see cref="DateTimeKind.Utc" />.
    /// </summary>
    public static DateTime ThrowIfNotUtc(
        this DateTime dateTime,
        [CallerArgumentExpression(nameof(dateTime))] string? paramName = null)
    {
        return dateTime.ThrowIfNotKind(DateTimeKind.Utc, paramName);
    }
}
