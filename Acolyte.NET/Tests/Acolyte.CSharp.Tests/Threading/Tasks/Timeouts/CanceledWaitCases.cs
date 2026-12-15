using System.Collections.Generic;
using Acolyte.Tests.Cases.Parameterized;

namespace Acolyte.Tests.Threading.Tasks.Timeouts
{
    internal sealed class CanceledWaitCases : BaseParameterizedTestCase<int>
    {
        public CanceledWaitCases()
        {
        }

        public override IEnumerable<int> GetValues()
        {
            yield return 0;
            yield return 1000;
        }
    }
}
