using System;
using System.Collections.Generic;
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
            var calls = new List<string>();
            using var source = new DisposableScope();
            using var target = new DisposableScope();
            var first = new Resource(() => calls.Add("same"));
            var second = new Resource(first.OnDispose);
            source.Capture(first);
            source.Capture(second);
            source.Capture(second);
            source.Capture(new Resource(() => calls.Add("last")));

            Assert.False(source.TryRelease(new Resource(first.OnDispose)));
            Assert.True(source.TryRelease(second));
            target.Capture(second);
            Assert.False(source.TryDispose(second));
            source.Dispose();

            Assert.Equal(new[] { "last", "same" }, calls);
            Assert.False(source.TryRelease(first));
            target.Dispose();
            Assert.Equal(new[] { "last", "same", "same" }, calls);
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
            var calls = new List<int>();
            using var scope = new DisposableScope();
            scope.Capture(new Resource(() => calls.Add(1)));
            var item = scope.Capture(new Resource(() =>
            {
                calls.Add(2);
                throw new InvalidOperationException();
            }));
            scope.Capture(new Resource(() => throw new FormatException()));
            scope.Capture<Resource>(null);

            Assert.False(scope.TryDispose(null));
            Assert.Throws<InvalidOperationException>(() => scope.TryDispose(item));
            Assert.False(scope.TryRelease(item));
            scope.Dispose();
            scope.Dispose();

            Assert.Equal(new[] { 2, 1 }, calls);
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
            var calls = new List<int>();
            using var scope = new DisposableScope();
            var released = new Resource(() => calls.Add(0));
            scope.Capture(released);
            scope.Capture(new Resource(() => calls.Add(1)));
            scope.Capture<Resource>(null);
            scope.Capture(released);
            scope.Capture(new Resource(() => calls.Add(2)));
            scope.Capture(new Resource(() => calls.Add(3)));
            scope.Capture(released);

            Assert.True(scope.TryRelease(released));
            Assert.False(scope.TryRelease(released));
            scope.Dispose();

            Assert.Equal(new[] { 3, 2, 1 }, calls);
        }

        private sealed record Resource(Action OnDispose) : IDisposable
        {
            public void Dispose() => OnDispose();
        }
    }
}
