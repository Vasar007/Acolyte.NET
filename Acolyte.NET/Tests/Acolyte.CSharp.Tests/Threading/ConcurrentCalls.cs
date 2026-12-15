using System;
using System.Threading;
using System.Threading.Tasks;

namespace Acolyte.Tests.Threading
{
    internal static class ConcurrentCalls
    {
        public const int CallCount = 200_000;
        private const int WorkerCount = 4;
        private static readonly TimeSpan StartTimeout = TimeSpan.FromSeconds(10);

        public static async Task RunAsync(int count, Action<int> action)
        {
            using var start = new Barrier(WorkerCount);
            var tasks = new Task[WorkerCount];
            for (int i = 0; i < WorkerCount; ++i)
            {
                int first = i * count / WorkerCount;
                int end = (i + 1) * count / WorkerCount;
                tasks[i] = Task.Factory.StartNew(
                    () =>
                    {
                        if (!start.SignalAndWait(StartTimeout))
                        {
                            throw new TimeoutException(
                                $"The worker for [{first}, {end}) waited {StartTimeout} for all {WorkerCount} workers."
                            );
                        }

                        for (int index = first; index < end; ++index)
                        {
                            action(index);
                        }
                    },
                    CancellationToken.None,
                    TaskCreationOptions.LongRunning,
                    TaskScheduler.Default
                );
            }

            await Task.WhenAll(tasks);
        }
    }
}
