using System;
using System.Threading;
using System.Threading.Tasks;

namespace Acolyte.Tests.Helpers.Stubs.Tasks
{
    internal sealed class FallbackProbe
    {
        private readonly TaskCompletionSource<bool> _invoked = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _calls;

        public int Calls => Volatile.Read(ref _calls);

        public FallbackProbe()
        {
        }

        public int Invoke()
        {
            int calls = Interlocked.Increment(ref _calls);
            _invoked.TrySetResult(true);
            return calls;
        }

        public async Task ObserveAsync(TimeSpan interval)
        {
            using var limit = new CancellationTokenSource();
            await Task.WhenAny(_invoked.Task, Task.Delay(interval, limit.Token));
            limit.Cancel();
        }
    }
}
