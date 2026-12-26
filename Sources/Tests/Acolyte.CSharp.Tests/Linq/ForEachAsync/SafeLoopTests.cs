using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Common;
using Xunit;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// The cases for a loop that returns one outcome for each item.
/// </summary>
public abstract class SafeLoopTests<TSource, TValue> : ParallelLoopTests<TSource>
    where TSource : class
{
    protected SafeLoopTests()
    {
    }

    protected abstract override Task<Result<TValue, Exception>[]> Start(TSource source, CancellationToken token);

    [Theory]
    [InlineData(0)]
    [InlineData(ParallelLoopRecorder.ItemCount)]
    public async Task Loop_AllItemsSucceed_ReturnsAnOutcomeForEachItem(int count)
    {
        Loop = new ParallelLoopRecorder { Count = count };

        var outcomes = await RunAsync(CancellationToken.None);

        Assert.Equal(count, outcomes.Count(outcome => outcome.IsSuccess));
        Assert.Equal(count, outcomes.Length);
    }

    [Fact]
    public async Task Loop_OneItemFails_ReportsItInItsPlace()
    {
        Loop = new ParallelLoopRecorder { FailedCall = ParallelLoopRecorder.FailedIndex };

        var outcomes = await RunAsync(CancellationToken.None);

        Assert.Equal(Loop.Count, Loop.Calls.Count);
        Assert.Collection(
            outcomes.Select(outcome => outcome.IsSuccess ? null : outcome.Error),
            Assert.Null, Assert.Null, error => Assert.IsType<FormatException>(error), Assert.Null, Assert.Null
        );
    }

    [Fact]
    public async Task Loop_CanceledToken_RunsNoCallback()
    {
        // An asynchronous source observes the token. For a synchronous one, the loop reports the cancellation for each item.
        try
        {
            var outcomes = await RunAsync(new CancellationToken(canceled: true));
            Assert.Equal(Loop.Count, outcomes.Length);
            Assert.All(outcomes, outcome => Assert.IsAssignableFrom<OperationCanceledException>(outcome.Error));
        }
        catch (OperationCanceledException)
        {
        }

        Assert.Empty(Loop.Calls);
    }

    [Fact]
    public async Task Loop_CallbackFailsAndSourceIsCanceled_EndsAsCanceled()
    {
        Loop = new ParallelLoopRecorder
        {
            FailedCall = ParallelLoopRecorder.FailedIndex,
            SourceFailure = new OperationCanceledException("source")
        };

        var error = await Assert.ThrowsAsync<OperationCanceledException>(() => StartAsync(CancellationToken.None));

        Assert.Same(Loop.SourceFailure, error);
        Assert.Equal(Loop.Count, Loop.Calls.Count);
    }

    [Fact]
    public async Task Loop_TokenIsCanceledDuringTheRead_ReturnsAnOutcomeForEachItem()
    {
        // Arrange. The source itself ignores the token.
        using var cancellation = new CancellationTokenSource();
        Loop = new ParallelLoopRecorder
        {
            Count = 100,
            OnRead = index =>
            {
                if (index == 1) cancellation.Cancel();
            }
        };

        // Act.
        var outcomes = await RunAsync(cancellation.Token);

        // Assert.
        Assert.Equal(Loop.Count, outcomes.Length);
        Assert.Equal(Loop.Count, Loop.Reads);
        Assert.True(Loop.IsSourceDisposed);
    }

    private Task<Result<TValue, Exception>[]> RunAsync(CancellationToken token) => Start(CreateSource(token), token);
}
