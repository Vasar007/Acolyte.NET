using System;
using System.Threading;
using Xunit;

namespace Acolyte.Tests.Assertions;

internal sealed class TaskDelayCases : TheoryData<long>
{
    public TaskDelayCases()
    {
        const long firstInvalidTicks = 4_294_967_295L * TimeSpan.TicksPerMillisecond;

        Add(TimeSpan.MinValue.Ticks);
        Add(-2 * TimeSpan.TicksPerMillisecond);
        Add(-2 * TimeSpan.TicksPerMillisecond + 1);
        Add(Timeout.InfiniteTimeSpan.Ticks);
        Add(-1);
        Add(0);
        Add(1);
        Add(firstInvalidTicks - TimeSpan.TicksPerMillisecond);
        Add(firstInvalidTicks - 1);
        Add(firstInvalidTicks);
        Add(TimeSpan.MaxValue.Ticks);
    }
}
