using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Helpers.Stubs.Expiration
{
    internal sealed class UpdateFactoryGate
    {
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

        private readonly TaskCompletionSource<bool> _entered = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource<bool> _writeCompleted = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public UpdateFactoryGate()
        {
        }

        public void WaitForWrite()
        {
            _entered.SetResult(true);
            Assert.True(
                _writeCompleted.Task.Wait(Timeout),
                $"The concurrent write did not finish within {Timeout} while the factory waited."
            );
        }

        public async Task<Entry> RunAsync(Func<Entry> addOrUpdate, Action write)
        {
            var update = Task.Factory.StartNew(
                addOrUpdate,
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            );
            try
            {
                var first = Task.WhenAny(_entered.Task, update);
                await WaitAsync(first, $"The update factory did not start within {Timeout}.");
                if (await first == update)
                {
                    await update;
                    Assert.Fail("AddOrUpdate completed without calling the update factory.");
                }

                write();
            }
            finally
            {
                _writeCompleted.SetResult(true);
                if (_entered.Task.IsCompleted)
                {
                    await WaitAsync(update, $"AddOrUpdate did not finish within {Timeout} after the write.");
                }
            }

            return await update;
        }

        private static async Task WaitAsync(Task task, string message)
        {
            using var limit = new CancellationTokenSource();
            var winner = await Task.WhenAny(task, Task.Delay(Timeout, limit.Token));
            limit.Cancel();
            Assert.True(winner == task, message);
        }
    }
}
