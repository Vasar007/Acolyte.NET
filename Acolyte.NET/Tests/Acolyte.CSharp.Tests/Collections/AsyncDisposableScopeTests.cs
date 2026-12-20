using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Basic.Disposal;
using Acolyte.Collections;
using Xunit;

namespace Acolyte.Tests.Collections
{
    public sealed class AsyncDisposableScopeTests
    {
        public AsyncDisposableScopeTests()
        {
        }

        [Fact]
        public async Task DisposeAsync_WaitsForEachResourceInReverseOrder()
        {
            var calls = new List<string>();
            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var scope = new AsyncDisposableScope();
            var first = scope.CaptureSync(new DisposableAction(() => calls.Add("first")));
            scope.Capture(new AsyncResource(async () =>
            {
                calls.Add("start");
                await gate.Task.WaitAsync(TimeSpan.FromSeconds(10));
                calls.Add("end");
            }));
            scope.CaptureSync(new DualResource(calls));

            ValueTask cleanup = scope.DisposeAsync();
            try
            {
                Assert.False(cleanup.IsCompleted);
                Assert.Equal(new[] { "async", "start" }, calls);
                Assert.False(scope.TryRelease(first));
                Assert.Throws<ObjectDisposedException>(() => scope.CaptureSync(first));
                Assert.True(scope.DisposeAsync().IsCompletedSuccessfully);
            }
            finally
            {
                gate.SetResult();
                await cleanup;
            }

            await scope.DisposeAsync();
            Assert.Equal(new[] { "async", "start", "end", "first" }, calls);
        }

        [Fact]
        public async Task DisposeAsync_ContinuesAfterErrorsAndCancellation()
        {
            var calls = new List<int>();
            await using (var scope = new AsyncDisposableScope())
            {
                scope.Capture(new AsyncResource(() =>
                {
                    calls.Add(1);
                    return ValueTask.CompletedTask;
                }));
                scope.CaptureSync(new DisposableAction(() =>
                {
                    calls.Add(2);
                    throw new FormatException();
                }));
                scope.Capture(new AsyncResource(() =>
                {
                    calls.Add(3);
                    return ValueTask.FromCanceled(new CancellationToken(canceled: true));
                }));
                scope.Capture(new AsyncResource(() =>
                {
                    calls.Add(4);
                    return ValueTask.FromException(new InvalidOperationException());
                }));
                scope.Capture(new AsyncResource(() =>
                {
                    calls.Add(5);
                    throw new NotSupportedException();
                }));
            }

            Assert.Equal(new[] { 5, 4, 3, 2, 1 }, calls);
        }

        [Fact]
        public async Task TryRelease_TransfersAllRegistrationsOfOneInstance()
        {
            var calls = new List<string>();
            var source = new AsyncDisposableScope();
            var target = new AsyncDisposableScope();
            var item = new DualResource(calls);
            Assert.Same(item, source.Capture(item));
            source.CaptureSync(item);
            Assert.Null(source.Capture<AsyncResource>(null));
            Assert.Null(source.CaptureSync<DisposableAction>(null));

            Assert.False(source.TryRelease(new DualResource(calls)));
            Assert.True(source.TryRelease(item));
            Assert.False(source.TryRelease(item));
            target.Capture(item);
            await source.DisposeAsync();
            Assert.Empty(calls);

            await target.DisposeAsync();
            Assert.Equal(new[] { "async" }, calls);
        }

        private sealed record AsyncResource(Func<ValueTask> Cleanup) : IAsyncDisposable
        {
            public ValueTask DisposeAsync() => Cleanup();
        }

        private sealed record DualResource(List<string> Calls) : IDisposable, IAsyncDisposable
        {
            public void Dispose() => Calls.Add("sync");

            public ValueTask DisposeAsync()
            {
                Calls.Add("async");
                return ValueTask.CompletedTask;
            }
        }
    }
}
