using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Acolyte.Assertions;

public static partial class ThrowsExtensions
{
    /// <summary>
    /// Returns the duration or throws if it is less than zero.
    /// </summary>
    public static TimeSpan ThrowIfNegativeDuration(
        this TimeSpan duration,
        [CallerArgumentExpression(nameof(duration))] string? paramName = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(duration, TimeSpan.Zero, paramName);
        return duration;
    }

    /// <summary>
    /// Returns null for a missing duration and rejects negative durations.
    /// </summary>
    [return: NotNullIfNotNull(nameof(duration))]
    public static TimeSpan? ThrowIfNegativeDuration(
        this TimeSpan? duration,
        [CallerArgumentExpression(nameof(duration))] string? paramName = null)
    {
        return duration?.ThrowIfNegativeDuration(paramName);
    }

    /// <summary>
    /// Returns the delay or throws if <see cref="Task.Delay(TimeSpan)" /> rejects it.
    /// </summary>
    /// <remarks>
    /// The runtime truncates the delay to whole milliseconds and accepts -1 for an infinite delay.
    /// </remarks>
    public static TimeSpan ThrowIfExceedsTaskDelayLimit(
        this TimeSpan delay,
        [CallerArgumentExpression(nameof(delay))] string? paramName = null)
    {
        const long maxDelayMilliseconds = uint.MaxValue - 1;
        return ValidateTaskTimeout(delay, maxDelayMilliseconds, paramName);
    }

    /// <summary>
    /// Returns the timeout or throws if <see cref="Task.WaitAny(Task[], TimeSpan)" /> rejects it.
    /// </summary>
    /// <remarks>
    /// The runtime truncates the timeout to whole milliseconds and accepts -1 for an infinite wait.
    /// </remarks>
    public static TimeSpan ThrowIfExceedsTaskWaitAnyLimit(
        this TimeSpan timeout,
        [CallerArgumentExpression(nameof(timeout))] string? paramName = null)
    {
        return ValidateTaskTimeout(timeout, int.MaxValue, paramName);
    }

    private static TimeSpan ValidateTaskTimeout(TimeSpan timeout, long maxMilliseconds, string? paramName)
    {
        long milliseconds = (long) timeout.TotalMilliseconds;
        ArgumentOutOfRangeException.ThrowIfLessThan(milliseconds, Timeout.Infinite, paramName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(milliseconds, maxMilliseconds, paramName);
        return timeout;
    }
}
