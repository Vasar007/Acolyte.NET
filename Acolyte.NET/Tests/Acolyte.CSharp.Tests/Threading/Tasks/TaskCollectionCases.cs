using System.Collections.Generic;
using Acolyte.Tests.Cases.Parameterized;

namespace Acolyte.Tests.Threading.Tasks
{
    public enum TaskCollection
    {
        Array,
        Enumerable,
    }

    internal sealed class TaskCollectionCases : BaseParameterizedTestCase<TaskCollection>
    {
        public TaskCollectionCases()
        {
        }

        public override IEnumerable<TaskCollection> GetValues()
        {
            yield return TaskCollection.Array;
            yield return TaskCollection.Enumerable;
        }
    }
}
