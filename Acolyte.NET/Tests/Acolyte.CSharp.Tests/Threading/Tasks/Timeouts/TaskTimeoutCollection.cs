using Xunit;

namespace Acolyte.Tests.Threading.Tasks.Timeouts
{
    // A canceled delay can queue its continuation behind work from other test collections.
    [CollectionDefinition(nameof(TaskTimeoutCollection), DisableParallelization = true)]
    public sealed class TaskTimeoutCollection
    {
        public TaskTimeoutCollection()
        {
        }
    }
}
