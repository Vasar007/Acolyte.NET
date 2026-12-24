using System;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Common;
using Acolyte.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Threading.Tasks;

public sealed class WrapResultOrExceptionTests
{
    public WrapResultOrExceptionTests()
    {
    }

    [Fact]
    public async Task WrapResultOrExceptionAsync_SeveralExceptions_ReturnsTheFirst()
    {
        var first = new FormatException();
        var source = new TaskCompletionSource<int>();
        source.SetException(new Exception[] { first, new TimeoutException() });

        await AssertErrorAsync(source.Task, first);
    }

    [Fact]
    public async Task WrapResultOrExceptionAsync_AggregateExceptionAsTheCause_KeepsIt()
    {
        var cause = new AggregateException(new FormatException());

        await AssertErrorAsync(Task.FromException<int>(cause), cause);
    }

    [Fact]
    public async Task WrapResultOrExceptionAsync_OperationThrowsCancellation_KeepsItsException()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var cause = new OperationCanceledException("Stopped by the operation.", cancellation.Token);
        Task<int> task = ThrowAsync(cause);

        await AssertErrorAsync(task, cause);
        Assert.True(task.IsCanceled);
    }

    [Fact]
    public async Task WrapResultOrExceptionAsync_CancellationAsAFault_KeepsItsException()
    {
        var cause = new OperationCanceledException();

        await AssertErrorAsync(Task.FromException<int>(cause), cause);
    }

    [Fact]
    public async Task WrapResultOrExceptionAsync_Success_ReturnsTheResult()
    {
        Result<int, Exception> result = await Task.FromResult(5).WrapResultOrExceptionAsync();
        Result<NoneResult, Exception> none = await Task.CompletedTask.WrapResultOrExceptionAsync();

        Assert.Equal(5, result.Ok);
        Assert.True(none.IsSuccess);
    }

    private static async Task<int> ThrowAsync(Exception exception)
    {
        await Task.Yield();
        throw exception;
    }

    private static async Task AssertErrorAsync(Task<int> task, Exception expected)
    {
        Result<int, Exception> result = await task.WrapResultOrExceptionAsync();
        Result<NoneResult, Exception> none = await ((Task) task).WrapResultOrExceptionAsync();

        Assert.Same(expected, result.Error);
        Assert.Same(expected, none.Error);
    }
}
