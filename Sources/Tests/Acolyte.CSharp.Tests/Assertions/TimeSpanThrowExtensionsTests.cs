using System;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class TimeSpanThrowExtensionsTests
{
    public TimeSpanThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfNegativeDuration_ForNonNegativeDuration_ShouldReturnTheInput()
    {
        // Arrange, Act & Assert.
        Assert.Equal(TimeSpan.Zero, TimeSpan.Zero.ThrowIfNegativeDuration());
        Assert.Equal(TimeSpan.MaxValue, TimeSpan.MaxValue.ThrowIfNegativeDuration());
    }

    [Fact]
    public void ThrowIfNegativeDuration_ForOneNegativeTick_ShouldReportTheInput()
    {
        // Arrange.
        var interval = TimeSpan.FromTicks(-1);

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(interval), () => interval.ThrowIfNegativeDuration());
        Assert.Throws<ArgumentOutOfRangeException>(null, () => interval.ThrowIfNegativeDuration(paramName: null));
    }

    [Fact]
    public void ThrowIfNegativeDuration_ForNullableDuration_ShouldAcceptMissingAndValidateSuppliedValues()
    {
        // Arrange.
        TimeSpan? missing = null;
        TimeSpan? valid = TimeSpan.FromTicks(1);
        TimeSpan? invalid = TimeSpan.FromTicks(-1);

        // Act & Assert.
        Assert.Null(missing.ThrowIfNegativeDuration());
        Assert.Equal(valid.Value, valid.ThrowIfNegativeDuration().Value);
        Assert.Throws<ArgumentOutOfRangeException>(nameof(invalid), () => invalid.ThrowIfNegativeDuration());
        Assert.Throws<ArgumentOutOfRangeException>(null, () => invalid.ThrowIfNegativeDuration(paramName: null));
    }

    [Theory]
    [ClassData(typeof(TaskTimeoutCases))]
    public void ThrowIfExceedsTaskDelayLimit_AtTimerBoundaries_ShouldMatchTaskDelay(long ticks)
    {
        // Arrange.
        var timeout = TimeSpan.FromTicks(ticks);
        var canceled = new CancellationToken(canceled: true);
        var error = Record.Exception(() => { _ = Task.Delay(timeout, canceled); });

        // Act & Assert.
        if (error is null)
        {
            Assert.Equal(timeout, timeout.ThrowIfExceedsTaskDelayLimit());
        }
        else
        {
            Assert.IsType<ArgumentOutOfRangeException>(error);
            Assert.Throws<ArgumentOutOfRangeException>(nameof(timeout), () => timeout.ThrowIfExceedsTaskDelayLimit());
            Assert.Throws<ArgumentOutOfRangeException>("wait", () => timeout.ThrowIfExceedsTaskDelayLimit("wait"));
            Assert.Throws<ArgumentOutOfRangeException>(null, () => timeout.ThrowIfExceedsTaskDelayLimit(paramName: null));
        }
    }

    [Theory]
    [ClassData(typeof(TaskTimeoutCases))]
    public void ThrowIfExceedsTaskWaitAnyLimit_AtTimerBoundaries_ShouldMatchTaskWaitAny(long ticks)
    {
        // Arrange.
        var interval = TimeSpan.FromTicks(ticks);
        var error = Record.Exception(() => Task.WaitAny([Task.CompletedTask], interval));

        // Act & Assert.
        if (error is null)
        {
            Assert.Equal(interval, interval.ThrowIfExceedsTaskWaitAnyLimit());
        }
        else
        {
            Assert.IsType<ArgumentOutOfRangeException>(error);
            Assert.Throws<ArgumentOutOfRangeException>(nameof(interval), () => interval.ThrowIfExceedsTaskWaitAnyLimit());
            Assert.Throws<ArgumentOutOfRangeException>("wait", () => interval.ThrowIfExceedsTaskWaitAnyLimit("wait"));
            Assert.Throws<ArgumentOutOfRangeException>(null, () => interval.ThrowIfExceedsTaskWaitAnyLimit(null));
        }
    }
}
