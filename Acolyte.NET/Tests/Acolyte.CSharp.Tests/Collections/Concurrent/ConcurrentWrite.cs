using System;
using System.Threading;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent
{
    internal static class ConcurrentWrite
    {
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

        public static void Run<T>(T item, Action<Func<T>> write, Action competingOperation)
        {
            void WriteAfterStart(Action start)
            {
                write(() =>
                {
                    start();
                    return item;
                });
            }

            Run(WriteAfterStart, competingOperation);
        }

        public static void Run(Action<Action> write, Action competingOperation)
        {
            Exception? error = null;
            var worker = new Thread(() => error = Record.Exception(competingOperation))
            {
                IsBackground = true,
            };
            bool started = false;

            void StartCompetingOperation()
            {
                worker.Start();
                started = true;
                // Keep the writer inside its lock until the worker blocks or finishes.
                bool blockedOrFinished = SpinWait.SpinUntil(
                    () => worker.ThreadState.HasFlag(ThreadState.WaitSleepJoin) || !worker.IsAlive,
                    Timeout
                );
                Assert.True(blockedOrFinished, $"The competing operation did not block or finish within {Timeout}.");
            }

            bool finished = false;
            try
            {
                write(StartCompetingOperation);
                Assert.True(started, "The write did not start the competing operation.");
            }
            finally
            {
                if (started)
                {
                    finished = worker.Join(Timeout);
                }
            }

            Assert.True(finished, $"The worker did not finish within {Timeout} after the write.");
            Assert.Null(error);
        }
    }
}
