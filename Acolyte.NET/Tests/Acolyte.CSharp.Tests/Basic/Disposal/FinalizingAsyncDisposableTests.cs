using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Acolyte.Basic.Disposal;
using Xunit;

namespace Acolyte.Tests.Basic.Disposal;

public sealed class FinalizingAsyncDisposableTests
{
    public FinalizingAsyncDisposableTests()
    {
    }

    [Fact]
    public void Finalizer_AbandonedObject_ReleasesUnmanagedResourcesOnce()
    {
        // Arrange.
        var calls = new ConcurrentQueue<bool>();
        var asyncCalls = new ConcurrentQueue<bool>();

        // Act.
        Abandon(calls, asyncCalls);
        GC.Collect();
        GC.WaitForPendingFinalizers();

        // Assert.
        Assert.Equal(new[] { false }, calls);
        Assert.Empty(asyncCalls);
    }

    [Fact]
    public async Task DisposeAsync_CalledTwice_RunsTheAsynchronousWorkerOnce()
    {
        // Arrange.
        var calls = new ConcurrentQueue<bool>();
        var asyncCalls = new ConcurrentQueue<bool>();
        var resource = new Resource(calls, asyncCalls);

        // Act.
        await resource.DisposeAsync();
        await resource.DisposeAsync();
        resource.Dispose();

        // Assert.
        Assert.Empty(calls);
        Assert.Equal(new[] { true }, asyncCalls);
    }

    // The resource must not stay in a local variable of the test method.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Abandon(ConcurrentQueue<bool> calls, ConcurrentQueue<bool> asyncCalls)
    {
        _ = new Resource(calls, asyncCalls);
    }

    private sealed class Resource : FinalizingAsyncDisposable
    {
        private readonly ConcurrentQueue<bool> _calls;
        private readonly ConcurrentQueue<bool> _asyncCalls;

        public Resource(ConcurrentQueue<bool> calls, ConcurrentQueue<bool> asyncCalls)
        {
            _calls = calls;
            _asyncCalls = asyncCalls;
        }

        protected override void Dispose(bool disposing)
        {
            _calls.Enqueue(disposing);
        }

        protected override ValueTask DisposeAsync(bool disposing)
        {
            _asyncCalls.Enqueue(disposing);
            return default;
        }
    }
}
