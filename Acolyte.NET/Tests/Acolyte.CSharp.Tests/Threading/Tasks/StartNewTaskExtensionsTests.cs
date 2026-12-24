using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Threading.Tasks.Extensions;
using Xunit;

namespace Acolyte.Tests.Threading.Tasks;

public sealed class StartNewTaskExtensionsTests
{
    private readonly CountingScheduler _scheduler = new();

    public StartNewTaskExtensionsTests()
    {
    }

    [Fact]
    public async Task StartNew_Action_RunsOnTheSchedulerAndHidesIt()
    {
        TaskScheduler? inner = null;
        Action action = () => inner = TaskScheduler.Current;

        await action.StartNew(_scheduler);
        Assert.Same(TaskScheduler.Default, inner);

        await action.StartNew(_scheduler, TaskCreationOptions.None);
        Assert.Same(_scheduler, inner);
        Assert.Equal(2, _scheduler.Count);
    }

    [Fact]
    public async Task StartNew_Functions_ReturnTheResultOfTheInnerTask()
    {
        Func<int> plain = () => 1;
        Func<Task<int>> nested = async () =>
        {
            await Task.Yield();
            return 2;
        };

        Assert.Equal(1, await plain.StartNew(_scheduler));
        Assert.Equal(2, await nested.StartNew(_scheduler));
        Assert.Equal(2, _scheduler.Count);
    }

    [Fact]
    public async Task StartNew_AsynchronousFunction_WaitsForTheInnerTask()
    {
        var gate = new TaskCompletionSource();
        Func<Task> function = () => gate.Task;

        Task task = function.StartNew(_scheduler, CancellationToken.None);
        Assert.False(task.IsCompleted);
        gate.SetException(new FormatException());

        await Assert.ThrowsAsync<FormatException>(() => task);
    }

    [Fact]
    public async Task StartNew_CanceledToken_DoesNotRunTheDelegate()
    {
        var token = new CancellationToken(canceled: true);
        int calls = 0;
        Action action = () => ++calls;
        Func<int> plain = () => ++calls;
        Func<Task> asynchronous = () => Task.FromResult(++calls);
        Func<Task<int>> nested = () => Task.FromResult(++calls);

        Task[] tasks =
        [
            action.StartNew(_scheduler, token),
            plain.StartNew(_scheduler, token),
            asynchronous.StartNew(_scheduler, token),
            nested.StartNew(_scheduler, token),
        ];

        foreach (var task in tasks) await Assert.ThrowsAsync<TaskCanceledException>(() => task);
        Assert.Equal(0, calls);
    }

    private sealed class CountingScheduler : TaskScheduler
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
}
