using System;
using System.Threading;
using System.Threading.Tasks;

namespace Acolyte.Tests.Threading
{
    internal static class ConcurrentCalls
    {
        public static async Task RunAsync(int count, Action<int> action)
        {
            const int workers = 4;
            using var start = new Barrier(workers);
            var tasks = new Task[workers];
            for (int i = 0; i < workers; ++i)
            {
                int first = i * count / workers;
                int end = (i + 1) * count / workers;
                tasks[i] = Task.Factory.StartNew(
                    () =>
                    {
                        start.SignalAndWait();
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
