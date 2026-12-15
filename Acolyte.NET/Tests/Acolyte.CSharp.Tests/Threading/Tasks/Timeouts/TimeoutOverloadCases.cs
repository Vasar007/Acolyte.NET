using System.Collections.Generic;
using Acolyte.Tests.Cases.Parameterized;

namespace Acolyte.Tests.Threading.Tasks.Timeouts
{
    public enum TimeoutOverload
    {
        Task,
        TaskWithException,
        Result,
        ResultWithException,
        ResultWithFallback,
    }

    internal sealed class TimeoutOverloadCases : BaseParameterizedTestCase<TimeoutOverload>
    {
        public TimeoutOverloadCases()
        {
        }

        public override IEnumerable<TimeoutOverload> GetValues()
        {
            yield return TimeoutOverload.Task;
            yield return TimeoutOverload.TaskWithException;
            yield return TimeoutOverload.Result;
            yield return TimeoutOverload.ResultWithException;
            yield return TimeoutOverload.ResultWithFallback;
        }
    }
}
