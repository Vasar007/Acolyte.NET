using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Acolyte.Exceptions;
using Acolyte.Threading.Tasks.Extensions;
using Xunit;

namespace Acolyte.Tests.Threading.Tasks;

public sealed class ValueTaskCancelIfFaultedTests
{
    public ValueTaskCancelIfFaultedTests()
    {
    }

    [Fact]
    public async Task CancelIfFaulted_WaitingChannelReaderFails_RequestsCancellation()
    {
        // Arrange. A channel reader reuses its state as soon as the caller observes the result.
        using var cancellation = new CancellationTokenSource();
        var channel = Channel.CreateUnbounded<int>();
        var failure = new FormatException();

        // Act.
        Task<int> guarded = channel.Reader.ReadAsync().CancelIfFaulted(cancellation).AsTask();
        channel.Writer.Complete(failure);

        // Assert.
        var error = await Assert.ThrowsAsync<TaskFaultedException>(() => guarded);
        Assert.IsType<ChannelClosedException>(error.InnerException);
        Assert.Same(failure, error.InnerException.InnerException);
        Assert.True(cancellation.IsCancellationRequested);
    }

    [Fact]
    public async Task CancelIfFaulted_WaitingChannelReaderIsCanceled_DoesNotRequestCancellation()
    {
        // Arrange.
        using var cancellation = new CancellationTokenSource();
        using var stop = new CancellationTokenSource();
        var channel = Channel.CreateUnbounded<int>();

        // Act.
        Task<int> guarded = channel.Reader.ReadAsync(stop.Token).CancelIfFaulted(cancellation).AsTask();
        stop.Cancel();

        // Assert.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => guarded);
        Assert.False(cancellation.IsCancellationRequested);
    }

    [Fact]
    public async Task CancelIfFaulted_CompletedOrPendingResult_ReturnsTheValue()
    {
        // Arrange.
        const int value = 42;
        using var cancellation = new CancellationTokenSource();
        var channel = Channel.CreateUnbounded<int>();

        // Act.
        ValueTask<int> pending = channel.Reader.ReadAsync().CancelIfFaulted(cancellation);
        Assert.True(channel.Writer.TryWrite(value));

        // Assert.
        Assert.Equal(value, await pending);
        Assert.Equal(value, await new ValueTask<int>(value).CancelIfFaulted(cancellation));
        Assert.False(cancellation.IsCancellationRequested);
    }

    [Fact]
    public async Task CancelIfFaulted_FaultedOrCanceledTask_KeepsTheTaskRules()
    {
        // Arrange.
        using var forFault = new CancellationTokenSource();
        using var forCancellation = new CancellationTokenSource();
        var failure = new FormatException();
        var faulted = new ValueTask<int>(Task.FromException<int>(failure));
        var canceled = new ValueTask<int>(Task.FromCanceled<int>(new CancellationToken(canceled: true)));

        // Act & Assert.
        var error = await Assert.ThrowsAsync<TaskFaultedException>(
            () => faulted.CancelIfFaulted(forFault).AsTask()
        );
        Assert.Same(failure, error.InnerException);
        Assert.True(forFault.IsCancellationRequested);
        await Assert.ThrowsAsync<TaskCanceledException>(() => canceled.CancelIfFaulted(forCancellation).AsTask());
        Assert.False(forCancellation.IsCancellationRequested);
    }

    [Fact]
    public async Task CancelIfFaulted_TaskFaultsWithACancellationException_RequestsCancellation()
    {
        // Arrange. The state of this task is faulted and not canceled.
        using var cancellation = new CancellationTokenSource();
        var failure = new OperationCanceledException();
        var faulted = new ValueTask<int>(Task.FromException<int>(failure));

        // Act & Assert.
        var error = await Assert.ThrowsAsync<TaskFaultedException>(
            () => faulted.CancelIfFaulted(cancellation).AsTask()
        );
        Assert.Same(failure, error.InnerException);
        Assert.True(cancellation.IsCancellationRequested);
    }

    [Fact]
    public async Task CancelIfFaulted_CancellationCallbacksFail_RunsEachOfThem()
    {
        // Arrange.
        using var cancellation = new CancellationTokenSource();
        var failures = new Exception[] { new FormatException(), new TimeoutException() };
        cancellation.Token.Register(() => throw failures[1]);
        cancellation.Token.Register(() => throw failures[0]);

        // Act & Assert.
        var error = await Assert.ThrowsAsync<AggregateException>(
            () => ValueTask.FromException<int>(new FormatException()).CancelIfFaulted(cancellation).AsTask()
        );
        Assert.Equal(failures, error.InnerExceptions);
    }

    [Fact]
    public async Task CancelIfFaulted_DisposedSource_FailsOnlyForAFault()
    {
        // Arrange.
        const int value = 42;
        var cancellation = new CancellationTokenSource();
        cancellation.Dispose();

        // Act & Assert.
        Assert.Equal(value, await ValueTask.FromResult(value).CancelIfFaulted(cancellation));
        await Assert.ThrowsAsync<ObjectDisposedException>(
            () => ValueTask.FromException<int>(new FormatException()).CancelIfFaulted(cancellation).AsTask()
        );
    }
}
