using System;
using System.Collections.Concurrent;
using System.IO;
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Finalizer_FailedDisposal_CallsTheSynchronousWorker(bool isAsync)
    {
        // Arrange.
        var calls = new ConcurrentQueue<bool>();
        var asyncCalls = new ConcurrentQueue<bool>();

        // Act.
        FailAndAbandon(calls, asyncCalls, isAsync);
        GC.Collect();
        GC.WaitForPendingFinalizers();

        // Assert.
        Assert.Equal(isAsync ? new[] { false } : new[] { true, false }, calls);
        Assert.Equal(isAsync ? new[] { true } : Array.Empty<bool>(), asyncCalls);
    }

    // The resource must not stay in a local variable of the test method.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void Abandon(ConcurrentQueue<bool> calls, ConcurrentQueue<bool> asyncCalls)
    {
        _ = new Resource(calls, asyncCalls);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void FailAndAbandon(
        ConcurrentQueue<bool> calls, ConcurrentQueue<bool> asyncCalls, bool isAsync)
    {
        var resource = new Resource(calls, asyncCalls) { IsBroken = true };
        Action dispose = isAsync
            ? () => resource.DisposeAsync().GetAwaiter().GetResult()
            : resource.Dispose;
        Assert.Throws<IOException>(dispose);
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

        public bool IsBroken { get; init; }

        protected override void Dispose(bool disposing)
        {
            _calls.Enqueue(disposing);
            if (disposing && IsBroken) throw new IOException();
        }

        protected override ValueTask DisposeAsync(bool disposing)
        {
            _asyncCalls.Enqueue(disposing);
            return IsBroken ? ValueTask.FromException(new IOException()) : default;
        }
    }
}
