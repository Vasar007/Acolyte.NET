using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Threading.Tasks
{
    internal static class TaskAssertions
    {
        internal static readonly TimeSpan TestLimit = TimeSpan.FromSeconds(5);

        internal static async Task AssertRejectsNullAsync(string parameter, Func<Task> call)
        {
            var assertion = Assert.ThrowsAsync<ArgumentNullException>(parameter, call);
            await AssertCompletesAsync(assertion, $"Null argument validation for {parameter}");
            await assertion;
        }

        internal static async Task RunOnWorkerAsync(Action operation)
        {
            // A dedicated thread can complete the source even when the test pool is busy.
            // Let the startup signal win the race inline, even when the pool cannot run continuations.
            var started = new TaskCompletionSource<bool>();
            Task worker = Task.Factory.StartNew(
                () =>
                {
                    started.SetResult(true);
                    operation();
                },
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            );

            await AssertCompletesAsync(started.Task, "Worker startup");
            await AssertCompletesAsync(worker, "Worker operation");
            await worker;
        }

        internal static async Task AssertCompletesAsync(Task task, string operation)
        {
            using var limit = new CancellationTokenSource();
            Task winner = await Task.WhenAny(task, Task.Delay(TestLimit, limit.Token));
            limit.Cancel();
            Assert.True(
                winner == task,
                $"{operation} did not finish within {TestLimit.TotalSeconds} seconds. Task status was {task.Status}."
            );
        }
    }
}
