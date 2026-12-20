using System;
using System.Collections.Generic;
using Acolyte.Basic.Disposal;
using Acolyte.Basic.Laziness;
using Acolyte.Collections;
using Xunit;

namespace Acolyte.Tests.Collections
{
    public sealed class DisposableScopeTests
    {
        public DisposableScopeTests()
        {
        }

        [Fact]
        public void TryRelease_TransfersOnlyTheMatchingInstanceToAnotherScope()
        {
            const string shared = "same";
            const string last = "last";
            var calls = new List<string>();
            using var source = new DisposableScope();
            using var target = new DisposableScope();
            var first = new Resource(() => calls.Add(shared));
            var second = new Resource(first.OnDispose);
            source.Capture(first);
            source.Capture(second);
            source.Capture(second);
            source.Capture(new Resource(() => calls.Add(last)));

            Assert.False(source.TryRelease(new Resource(first.OnDispose)));
            Assert.True(source.TryRelease(second));
            target.Capture(second);
            Assert.False(source.TryDispose(second));
            source.Dispose();

            Assert.Equal(new[] { last, shared }, calls);
            Assert.False(source.TryRelease(first));
            target.Dispose();
            Assert.Equal(new[] { last, shared, shared }, calls);
        }

        [Fact]
        public void TryDispose_RemovesTheResourceBeforeTheCallback()
        {
            using var scope = new DisposableScope();
            int calls = 0;
            Resource? item = null;
            item = scope.Capture(new Resource(() =>
            {
                ++calls;
                Assert.False(scope.TryRelease(item));
            }));

            Assert.True(scope.TryDispose(item));
            Assert.Equal(1, calls);
            Assert.False(scope.TryDispose(item));
            scope.Dispose();
            Assert.Equal(1, calls);
        }

        [Fact]
        public void TryDispose_OnFailure_PropagatesOnceAndLeavesRemainingCleanupIntact()
        {
            const int remaining = 1;
            const int failing = 2;
            var calls = new List<int>();
            using var scope = new DisposableScope();
            scope.Capture(new Resource(() => calls.Add(remaining)));
            var item = scope.Capture(new Resource(() =>
            {
                calls.Add(failing);
                throw new InvalidOperationException();
            }));
            scope.Capture(new Resource(() => throw new FormatException()));
            scope.Capture<Resource>(null);

            Assert.False(scope.TryDispose(null));
            Assert.Throws<InvalidOperationException>(() => scope.TryDispose(item));
            Assert.False(scope.TryRelease(item));
            scope.Dispose();
            scope.Dispose();

            Assert.Equal(new[] { failing, remaining }, calls);
        }

        [Fact]
        public void Dispose_ReleaseAllFromCallback_DoesNotInterruptCleanup()
        {
            using var scope = new DisposableScope();
            int calls = 0;
            scope.Capture(new Resource(() => ++calls));
            scope.Capture(new Resource(scope.ReleaseAll));

            scope.Dispose();

            Assert.Equal(1, calls);
        }

        [Fact]
        public void TryRelease_InterleavedRegistrations_PreservesTheOtherResourcesInOrder()
        {
            const int first = 1;
            const int second = 2;
            const int third = 3;
            var calls = new List<int>();
            using var scope = new DisposableScope();
            var released = new Resource(() => calls.Add(0));
            scope.Capture(released);
            scope.Capture(new Resource(() => calls.Add(first)));
            scope.Capture<Resource>(null);
            scope.Capture(released);
            scope.Capture(new Resource(() => calls.Add(second)));
            scope.Capture(new Resource(() => calls.Add(third)));
            scope.Capture(released);

            Assert.True(scope.TryRelease(released));
            Assert.False(scope.TryRelease(released));
            scope.Dispose();

            Assert.Equal(new[] { third, second, first }, calls);
        }

        [Fact]
        public void Dispose_ThrowOnError_RethrowsTheOriginalFailureAfterCleanup()
        {
            using var scope = new DisposableScope { ThrowOnError = true };
            int calls = 0;
            var failure = new FormatException();
            scope.Capture(new Resource(() => ++calls));
            scope.Capture(new Resource(() => throw failure));

            Assert.Same(failure, Assert.Throws<FormatException>(scope.Dispose));
            scope.Dispose();
            Assert.Equal(1, calls);
        }

        [Fact]
        public void Capture_ClosedScope_RejectsLateOwnership()
        {
            var scope = new DisposableScope();
            scope.Dispose();
            int calls = 0;
            var item = new Resource(() => ++calls);

            Assert.Throws<ObjectDisposedException>(() => scope.Capture(item));
            Assert.Throws<ObjectDisposedException>(() => scope.CaptureRange<Resource, Resource[]>(new[] { item }));
            Assert.Null(scope.Capture<Resource>(null));
            Assert.False(scope.TryRelease(item));
            item.Dispose();
            Assert.Equal(1, calls);
        }

        [Fact]
        public void DisposeSafe_SynchronousCallsRemainUnambiguous()
        {
            int calls = 0;
            DisposableScope Create()
            {
                var scope = new DisposableScope();
                scope.Capture(new Resource(() => ++calls));
                return scope;
            }

            var lazy = new Lazy<DisposableScope?>(Create);
            var resettable = new ResetableLazy<DisposableScope?>(Create);
            _ = lazy.Value;
            _ = resettable.Value;

            Create().DisposeSafe();
            lazy.DisposeSafe();
            resettable.DisposeSafe();
            new[] { Create() }.DisposeSafe();

            Assert.Equal(4, calls);
        }

        private sealed record Resource(Action OnDispose) : IDisposable
        {
            public void Dispose() => OnDispose();
        }
    }
}
