using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Acolyte.Tests.Helpers.Stubs.Tasks;

internal sealed class CountingScheduler : TaskScheduler
{
    private int _count;

    public int Count => _count;

    protected override void QueueTask(Task task)
    {
        Interlocked.Increment(ref _count);
        ThreadPool.QueueUserWorkItem(_ => TryExecuteTask(task));
    }

    protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued) => false;

    protected override IEnumerable<Task> GetScheduledTasks() => [];
}
