using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Basic.Disposal;
using Acolyte.Collections;
using Xunit;

namespace Acolyte.Tests.Collections
{
    public sealed class DisposableScopeAsyncTests
    {
        private const string AsyncCall = "async";
        private const string SyncCall = "sync";

        public DisposableScopeAsyncTests()
        {
        }

        [Fact]
        public void Capture_NullScope_ThrowsBeforeSkippingNullResource()
        {
            // A caller without nullable checks can pass null to the static extension method.
            Assert.Throws<ArgumentNullException>("scope", () =>
                DisposableScopeExtensions.Capture<AsyncResource>(null!, null));
        }

        [Fact]
        public void Capture_NullAsyncResource_SkipsRegistrationEvenAfterDisposal()
        {
            var scope = new DisposableScope();
            Assert.Null(scope.Capture<AsyncResource>(null));

            scope.Dispose();

            Assert.Null(scope.Capture<AsyncResource>(null));
        }

        [Fact]
        public async Task DisposeAsync_WaitsForEachResourceInReverseOrder()
        {
            const string firstCall = "first";
            const string start = "start";
            const string end = "end";
            var calls = new List<string>();
            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            var scope = new DisposableScope();
            var first = scope.Capture(new DisposableAction(() => calls.Add(firstCall)));
            scope.Capture(new AsyncResource(async () =>
            {
                calls.Add(start);
                await gate.Task.WaitAsync(TimeSpan.FromSeconds(10));
                calls.Add(end);
            }));
            scope.Capture(new DualResource(calls));

            ValueTask cleanup = scope.DisposeAsync();
            try
            {
                Assert.False(cleanup.IsCompleted);
                Assert.Equal(new[] { AsyncCall, start }, calls);
                Assert.False(scope.TryRelease(first));
                Assert.Throws<ObjectDisposedException>(() => scope.Capture(first));
                scope.ReleaseAll();
                scope.Dispose();
                Assert.True(scope.DisposeAsync().IsCompletedSuccessfully);
            }
            finally
            {
                gate.SetResult();
                await cleanup;
            }

            await scope.DisposeAsync();
            Assert.Equal(new[] { AsyncCall, start, end, firstCall }, calls);
        }

        [Fact]
        public async Task DisposeAsync_ContinuesAfterErrorsAndCancellation()
        {
            const int success = 1;
            const int syncFailure = 2;
            const int canceled = 3;
            const int faulted = 4;
            const int thrown = 5;
            var calls = new List<int>();
            await using (var scope = new DisposableScope())
            {
                scope.Capture(new AsyncResource(() =>
                {
                    calls.Add(success);
                    return ValueTask.CompletedTask;
                }));
                scope.Capture(new DisposableAction(() =>
                {
                    calls.Add(syncFailure);
                    throw new FormatException();
                }));
                scope.Capture(new AsyncResource(() =>
                {
                    calls.Add(canceled);
                    return ValueTask.FromCanceled(new CancellationToken(canceled: true));
                }));
                scope.Capture(new AsyncResource(() =>
                {
                    calls.Add(faulted);
                    return ValueTask.FromException(new InvalidOperationException());
                }));
                scope.Capture(new AsyncResource(() =>
                {
                    calls.Add(thrown);
                    throw new NotSupportedException();
                }));
            }

            Assert.Equal(new[] { thrown, faulted, canceled, syncFailure, success }, calls);
        }

        [Fact]
        public async Task TryRelease_TransfersAllRegistrationsOfOneInstance()
        {
            var calls = new List<string>();
            var source = new DisposableScope();
            var target = new DisposableScope();
            var item = new DualResource(calls);
            Assert.Same(item, source.Capture(item));
            Assert.Same(item, source.Capture<IAsyncDisposable>(item));
            Assert.Null(source.Capture<DisposableAction>(null));

            Assert.False(source.TryRelease(new DualResource(calls)));
            Assert.True(source.TryRelease(item));
            Assert.False(source.TryRelease(item));
            target.Capture(item);
            await source.DisposeAsync();
            Assert.Empty(calls);

            await target.DisposeAsync();
            Assert.Equal(new[] { AsyncCall }, calls);
        }

        [Fact]
        public async Task Dispose_AsyncOnlyResource_PreservesAllResourcesForAsyncCleanup()
        {
            var calls = new List<string>();
            var scope = new DisposableScope();
            scope.Capture(new AsyncResource(() =>
            {
                calls.Add(AsyncCall);
                return ValueTask.CompletedTask;
            }));
            scope.Capture(new DisposableAction(() => calls.Add(SyncCall)));

            Assert.Throws<InvalidOperationException>(((IDisposable) scope).Dispose);
            Assert.Empty(calls);

            await scope.DisposeAsync();
            scope.Dispose();
            Assert.Equal(new[] { SyncCall, AsyncCall }, calls);
        }

        [Fact]
        public async Task DisposeSafe_AsyncOnlyResource_LeavesTheScopeOpenForAsyncCleanup()
        {
            int calls = 0;
            var scope = new DisposableScope();
            var item = scope.Capture(new AsyncResource(() =>
            {
                ++calls;
                return ValueTask.CompletedTask;
            }));

            scope.DisposeSafe();
            Assert.Equal(0, calls);
            await scope.DisposeAsync();
            Assert.Equal(1, calls);
            Assert.Throws<ObjectDisposedException>(() => scope.Capture(item));
        }

        [Fact]
        public async Task TryDisposeAsync_DetachesBeforeFailureAndAllowsSyncCleanup()
        {
            var scope = new DisposableScope();
            int calls = 0;
            var resource = scope.Capture(new AsyncResource(() =>
            {
                ++calls;
                return ValueTask.FromException(new FormatException());
            }));

            await Assert.ThrowsAsync<FormatException>(() => scope.TryDisposeAsync(resource).AsTask());
            Assert.False(await scope.TryDisposeAsync(resource));
            Assert.False(scope.TryRelease(resource));
            scope.Dispose();
            Assert.Equal(1, calls);
        }

        [Fact]
        public async Task TryRelease_AsyncOnlyResource_CallerOwnsCleanup()
        {
            using var scope = new DisposableScope();
            int calls = 0;
            AsyncResource item = scope.Capture(new AsyncResource(() =>
            {
                ++calls;
                return ValueTask.CompletedTask;
            }));
            Assert.True(scope.TryRelease(item));
            scope.Dispose();
            Assert.Equal(0, calls);
            await item.DisposeAsync();
            Assert.Equal(1, calls);
        }

        [Fact]
        public async Task DisposeAsync_ThrowOnError_ReportsAllFailuresInCleanupOrder()
        {
            var scope = new DisposableScope { ThrowOnError = true };
            var first = new InvalidOperationException();
            var last = new FormatException();
            int calls = 0;
            scope.Capture(new DisposableAction(() => throw first));
            scope.Capture(new DisposableAction(() => ++calls));
            scope.Capture(new AsyncResource(() => ValueTask.FromException(last)));

            var error = await Assert.ThrowsAsync<AggregateException>(() => scope.DisposeAsync().AsTask());

            Assert.Collection(error.InnerExceptions, ex => Assert.Same(last, ex), ex => Assert.Same(first, ex));
            await scope.DisposeAsync();
            Assert.Equal(1, calls);
        }

        [Fact]
        public async Task Dispose_DualResource_UsesOnlySyncCleanup()
        {
            var calls = new List<string>();
            var scope = new DisposableScope();
            scope.Capture(new DualResource(calls));
            scope.Dispose();
            await scope.DisposeAsync();
            Assert.Equal(new[] { SyncCall }, calls);
        }

        private sealed record AsyncResource(Func<ValueTask> Cleanup) : IAsyncDisposable
        {
            public ValueTask DisposeAsync() => Cleanup();
        }

        private sealed record DualResource(List<string> Calls) : IDisposable, IAsyncDisposable
        {
            public void Dispose() => Calls.Add(SyncCall);

            public ValueTask DisposeAsync()
            {
                Calls.Add(AsyncCall);
                return ValueTask.CompletedTask;
            }
        }
    }
}
