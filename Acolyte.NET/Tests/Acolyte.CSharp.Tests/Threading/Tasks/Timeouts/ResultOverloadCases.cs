using System.Collections.Generic;
using Acolyte.Tests.Cases.Parameterized;

namespace Acolyte.Tests.Threading.Tasks.Timeouts
{
    public enum ResultOverload
    {
        TimeSpan,
        Milliseconds,
        MillisecondsWithToken,
    }

    internal sealed class ResultOverloadCases : BaseParameterizedTestCase<ResultOverload>
    {
        public ResultOverloadCases()
        {
        }

        public override IEnumerable<ResultOverload> GetValues()
        {
            yield return ResultOverload.TimeSpan;
            yield return ResultOverload.Milliseconds;
            yield return ResultOverload.MillisecondsWithToken;
        }
    }
}
