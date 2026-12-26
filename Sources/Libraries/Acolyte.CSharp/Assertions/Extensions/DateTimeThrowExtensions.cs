using System;
using System.Diagnostics.CodeAnalysis;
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
    /// Validates the requested kind and accepts a missing date.
    /// </summary>
    [return: NotNullIfNotNull(nameof(dateTime))]
    public static DateTime? ThrowIfNotKind(
        this DateTime? dateTime,
        DateTimeKind kind,
        [CallerArgumentExpression(nameof(dateTime))] string? paramName = null)
    {
        if (dateTime is null)
        {
            kind.ThrowIfUndefined();
            return null;
        }

        return dateTime.Value.ThrowIfNotKind(kind, paramName);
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
    /// Returns null for a missing date and requires local time for a supplied date.
    /// </summary>
    [return: NotNullIfNotNull(nameof(dateTime))]
    public static DateTime? ThrowIfNotLocal(
        this DateTime? dateTime,
        [CallerArgumentExpression(nameof(dateTime))] string? paramName = null)
    {
        return dateTime?.ThrowIfNotLocal(paramName);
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

    /// <summary>
    /// Returns null for a missing date and requires UTC for a supplied date.
    /// </summary>
    [return: NotNullIfNotNull(nameof(dateTime))]
    public static DateTime? ThrowIfNotUtc(
        this DateTime? dateTime,
        [CallerArgumentExpression(nameof(dateTime))] string? paramName = null)
    {
        return dateTime?.ThrowIfNotUtc(paramName);
    }

    /// <summary>
    /// Requires both dates to have the same kind and the end to be at or after the start.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// The dates have different kinds.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The end precedes the start.
    /// </exception>
    public static void EnsurePeriodIsValidTill(
        this DateTime start,
        DateTime end,
        [CallerArgumentExpression(nameof(end))] string? paramName = null)
    {
        end.ThrowIfNotKind(start.Kind, paramName);
        ArgumentOutOfRangeException.ThrowIfLessThan(end, start, paramName);
    }
}
