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

    [Theory]
    [ClassData(typeof(TaskDelayCases))]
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
}
