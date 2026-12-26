using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// The cases for each parallel loop. A source generator creates one derived class for each public overload.
/// </summary>
public abstract class ParallelLoopTests<TSource>
    where TSource : class
{
    private static readonly TimeSpan ShortWait = TimeSpan.FromMilliseconds(20);

    protected ParallelLoopRecorder Loop { get; set; } = new();

    protected abstract string CallbackName { get; }

    protected ParallelLoopTests()
    {
    }

    protected abstract TSource CreateSource(CancellationToken token);

    protected abstract Task Start(TSource source, CancellationToken token);

    protected abstract Task StartWithoutCallback(TSource source);

    [Fact]
    public void Loop_NullSource_IsRejectedByTheCall()
    {
        Assert.Throws<ArgumentNullException>("source", () => { _ = Start(null!, CancellationToken.None); });
    }

    [Fact]
    public void Loop_NullCallback_IsRejectedByTheCall()
    {
        var source = CreateSource(CancellationToken.None);

        Assert.Throws<ArgumentNullException>(CallbackName, () => { _ = StartWithoutCallback(source); });
    }

    [Fact]
    public async Task Loop_AllItemsSucceed_VisitsEachItemOnce()
    {
        using var cancellation = new CancellationTokenSource();

        await StartAsync(cancellation.Token);

        Assert.Equal(Enumerable.Range(0, Loop.Count), Loop.Calls.Select(call => GetIndex(call)).Order());
        Assert.All(Loop.Calls, call => Assert.Equal(GetIndex(call), call.Index ?? GetIndex(call)));
        Assert.All(Loop.Calls, call => Assert.Equal(cancellation.Token, call.Token ?? cancellation.Token));

        static int GetIndex(ParallelLoopRecorder.Call call) => call.Item - ParallelLoopRecorder.FirstItem;
    }

    [Fact]
    public async Task Loop_EmptySource_RunsNoCallback()
    {
        Loop = new ParallelLoopRecorder { Count = 0 };

        await StartAsync(CancellationToken.None);

        Assert.Empty(Loop.Calls);
    }

    [Fact]
    public async Task Loop_SourceFails_ReportsItAfterTheRunningCallbacks()
    {
        // Arrange. The callback of the first item runs until the test releases it.
        var release = new TaskCompletionSource();
        Loop = new ParallelLoopRecorder { SourceFailure = new FormatException(), Release = release.Task };

        // Act.
        var task = StartAsync(CancellationToken.None);
        bool endedEarly;
        try
        {
            await Loop.FirstCall.WaitAsync(ParallelLoopRecorder.LongWait);
            await Task.Delay(ShortWait);
            endedEarly = task.IsCompleted;
        }
        finally
        {
            release.SetResult();
        }

        // Assert.
        Assert.False(endedEarly);
        var error = await Assert.ThrowsAsync<FormatException>(() => task);
        Assert.Same(Loop.SourceFailure, error);
        Assert.Equal(Loop.Count, Loop.Calls.Count);
        Assert.True(Loop.IsSourceDisposed);
    }

    [Fact]
    public async Task Loop_SourceAndCallbackFail_ReportsTheSourceFirst()
    {
        Loop = new ParallelLoopRecorder
        {
            FailedCall = ParallelLoopRecorder.FailedIndex,
            SourceFailure = new InvalidOperationException("source")
        };

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => StartAsync(CancellationToken.None));

        Assert.Same(Loop.SourceFailure, error);
        Assert.Equal(Loop.Count, Loop.Calls.Count);
    }

    protected Task StartAsync(CancellationToken token) => Start(CreateSource(token), token);

    /// <summary>
    /// The generator adds this case to the loops over an asynchronous source.
    /// </summary>
    protected async Task CheckPendingReadAsync()
    {
        // Arrange. Only the loop can pass its token to this source.
        using var cancellation = new CancellationTokenSource();
        Loop = new ParallelLoopRecorder { IsPending = true };

        // Act.
        var task = StartAsync(cancellation.Token);
        cancellation.Cancel();

        // Assert.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task.WaitAsync(ParallelLoopRecorder.LongWait));
        Assert.Empty(Loop.Calls);
    }
}
