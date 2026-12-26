using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// The cases for a loop that throws the failure of a callback.
/// </summary>
public abstract class ThrowingLoopTests<TSource> : ParallelLoopTests<TSource>
    where TSource : class
{
    protected ThrowingLoopTests()
    {
    }

    [Fact]
    public async Task Loop_OneItemFails_ThrowsAfterAllItemsRan()
    {
        Loop = new ParallelLoopRecorder { FailedCall = ParallelLoopRecorder.FailedIndex };

        await Assert.ThrowsAsync<FormatException>(() => StartAsync(CancellationToken.None));

        Assert.Equal(Loop.Count, Loop.Calls.Count);
    }

    [Fact]
    public async Task Loop_CanceledToken_ReadsNothing()
    {
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => StartAsync(new CancellationToken(canceled: true)));

        Assert.Empty(Loop.Calls);
        Assert.Equal(0, Loop.Reads);
    }

    [Fact]
    public async Task Loop_TokenIsCanceledDuringTheRead_StopsReading()
    {
        // Arrange. The source itself ignores the token.
        const int lastRead = 1;
        using var cancellation = new CancellationTokenSource();
        Loop = new ParallelLoopRecorder
        {
            Count = 100,
            OnRead = index =>
            {
                if (index == lastRead) cancellation.Cancel();
            }
        };

        // Act.
        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => StartAsync(cancellation.Token));

        // Assert.
        Assert.Equal(cancellation.Token, error.CancellationToken);
        Assert.Equal(lastRead + 1, Loop.Reads);
        Assert.True(Loop.IsSourceDisposed);
    }

    [Fact]
    public async Task Loop_CallbackFailsAndTokenIsCanceled_ReportsTheFailure()
    {
        // Arrange. The failing callback runs before the cancellation.
        using var cancellation = new CancellationTokenSource();
        Loop = new ParallelLoopRecorder { FailedCall = 0 };
        Loop.OnRead = index =>
        {
            if (index != 1) return;
            Assert.True(Loop.FirstCall.Wait(ParallelLoopRecorder.LongWait));
            cancellation.Cancel();
        };

        // Act & Assert.
        await Assert.ThrowsAsync<FormatException>(() => StartAsync(cancellation.Token));
    }
}
