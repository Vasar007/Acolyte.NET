using System;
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
        long milliseconds = (long) delay.TotalMilliseconds;
        ArgumentOutOfRangeException.ThrowIfLessThan(milliseconds, Timeout.Infinite, paramName);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(milliseconds, maxDelayMilliseconds, paramName);
        return delay;
    }
}
