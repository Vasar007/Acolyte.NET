using System;
using System.Threading;
using Xunit;

namespace Acolyte.Tests.Assertions;

internal sealed class TaskTimeoutCases : TheoryData<long>
{
    public TaskTimeoutCases()
    {
        const long firstInvalidWaitTicks = 2_147_483_648L * TimeSpan.TicksPerMillisecond;
        const long firstInvalidDelayTicks = 4_294_967_295L * TimeSpan.TicksPerMillisecond;

        Add(TimeSpan.MinValue.Ticks);
        Add(-2 * TimeSpan.TicksPerMillisecond);
        Add(-2 * TimeSpan.TicksPerMillisecond + 1);
        Add(Timeout.InfiniteTimeSpan.Ticks);
        Add(-1);
        Add(0);
        Add(1);
        Add(firstInvalidWaitTicks - TimeSpan.TicksPerMillisecond);
        Add(firstInvalidWaitTicks - 1);
        Add(firstInvalidWaitTicks);
        Add(firstInvalidDelayTicks - TimeSpan.TicksPerMillisecond);
        Add(firstInvalidDelayTicks - 1);
        Add(firstInvalidDelayTicks);
        Add(TimeSpan.MaxValue.Ticks);
    }
}
