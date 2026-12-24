using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Exceptions;
using Acolyte.Tests.Helpers.Stubs.Tasks;
using Acolyte.Threading.Tasks;
using Xunit;
using static Acolyte.Tests.Threading.Tasks.TaskAssertions;
using TaskExtensions = Acolyte.Threading.Tasks.TaskExtensions;

namespace Acolyte.Tests.Threading.Tasks.Timeouts;

[Collection(nameof(TaskTimeoutCollection))]
public sealed class TaskTimeoutTests
{
    private const int Result = 42;
    private const int InvalidMilliseconds = -2;
    private static readonly TimeSpan InvalidDelay = TimeSpan.FromMilliseconds(InvalidMilliseconds);

    public TaskTimeoutTests()
    {
    }

    #region ResultWithUnwrappedExceptions Tests

    [Theory]
    [ClassData(typeof(ResultOverloadCases))]
    public void ResultWithUnwrappedExceptions_NullTask_ThrowsImmediately(ResultOverload overload)
    {
        // Arrange.
        var read = () => { _ = ReadAtZero(null!, overload); };

        // Act & Assert.
        Assert.Throws<ArgumentNullException>("task", read);
    }

    [Theory]
    [ClassData(typeof(ResultOverloadCases))]
    public async Task ResultWithUnwrappedExceptions_ZeroTimeout_StopsWaiting(ResultOverload overload)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();

        // Act.
        var wait = RunOnWorkerAsync(() => ReadAtZero(source.Task, overload));

        // Assert.
        try
        {
            await Assert.ThrowsAsync<TimeoutException>(() => wait);
            Assert.False(source.Task.IsCompleted);
        }
        finally
        {
            source.TrySetResult(Result);
        }
    }

    [Fact]
    public void ResultWithUnwrappedExceptions_CompletedTask_ReturnsResult()
    {
        // Arrange.
        var completed = Task.FromResult(Result);

        // Act & Assert.
        Assert.Equal(Result, completed.ResultWithUnwrappedExceptions(TimeSpan.Zero));
        Assert.Equal(Result, completed.ResultWithUnwrappedExceptions(Timeout.Infinite));
    }

    [Fact]
    public void ResultWithUnwrappedExceptions_FaultedTask_ThrowsOriginalException()
    {
        // Arrange.
        var error = new InvalidOperationException();
        var failed = Task.FromException<int>(error);

        // Act.
        var read = () => { _ = failed.ResultWithUnwrappedExceptions(0, CancellationToken.None); };

        // Assert.
        Assert.Same(error, Assert.Throws<InvalidOperationException>(read));
    }

    [Theory]
    [ClassData(typeof(CanceledWaitCases))]
    public async Task ResultWithUnwrappedExceptions_CanceledWait_PreservesCallerToken(int milliseconds)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        using var caller = new CancellationTokenSource();
        caller.Cancel();
        var token = caller.Token;

        // Act.
        var wait = RunOnWorkerAsync(() => source.Task.ResultWithUnwrappedExceptions(milliseconds, token));

        // Assert.
        try
        {
            var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => wait);
            Assert.Equal(token, error.CancellationToken);
            Assert.False(source.Task.IsCompleted);
        }
        finally
        {
            source.TrySetResult(Result);
        }
    }

    [Fact]
    public async Task ResultWithUnwrappedExceptions_CanceledToken_ValidatesTimeoutFirst()
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        var token = new CancellationToken(canceled: true);

        // Act.
        var wait = RunOnWorkerAsync(() => source.Task.ResultWithUnwrappedExceptions(InvalidMilliseconds, token));

        // Assert.
        try
        {
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => wait);
        }
        finally
        {
            source.TrySetResult(Result);
        }
    }

    [Fact]
    public void ResultWithUnwrappedExceptions_CanceledToken_PreservesCompletedResultAndFault()
    {
        // Arrange.
        var token = new CancellationToken(canceled: true);
        var completed = Task.FromResult(Result);
        var failure = new InvalidOperationException();
        var faulted = Task.FromException<int>(failure);

        // Act.
        var faultedWait = () => { _ = faulted.ResultWithUnwrappedExceptions(0, token); };

        // Assert.
        Assert.Equal(Result, completed.ResultWithUnwrappedExceptions(0, token));
        Assert.Same(failure, Assert.Throws<InvalidOperationException>(faultedWait));
    }

    #endregion

    #region CancelIfFaulted Tests

    [Fact]
    public void CancelIfFaulted_NullArgument_ThrowsImmediately()
    {
        // Arrange.
        using var sibling = new CancellationTokenSource();
        Task<int> missing = null!;
        var completed = Task.FromResult(Result);

        // Act.
        var missingTask = () => { _ = missing.CancelIfFaulted(sibling); };
        var missingSource = () => { _ = completed.CancelIfFaulted(null!); };

        // Assert.
        Assert.Throws<ArgumentNullException>("task", missingTask);
        Assert.Throws<ArgumentNullException>("cancellationTokenSource", missingSource);
    }

    [Fact]
    public async Task CancelIfFaulted_CanceledTask_PropagatesCancellationAndLeavesSiblingRunning()
    {
        // Arrange.
        using var sibling = new CancellationTokenSource();
        using var caller = new CancellationTokenSource();
        caller.Cancel();
        var token = caller.Token;
        var task = Task.FromCanceled<int>(token);

        // Act.
        Task<int> wait = task.CancelIfFaulted(sibling);

        // Assert.
        await AssertCanceledAsync(wait, token, nameof(TaskExtensions.CancelIfFaulted));
        Assert.False(sibling.IsCancellationRequested);
    }

    [Fact]
    public async Task CancelIfFaulted_Success_ReturnsResultAndLeavesSiblingRunning()
    {
        // Arrange.
        using var sibling = new CancellationTokenSource();
        var source = new TaskCompletionSource<int>();

        // Act.
        Task<int> wait = source.Task.CancelIfFaulted(sibling);
        Assert.False(wait.IsCompleted);
        await RunOnWorkerAsync(() => source.SetResult(Result));

        // Assert.
        await AssertCompletesAsync(wait, nameof(TaskExtensions.CancelIfFaulted));
        Assert.Equal(Result, await wait);
        Assert.False(sibling.IsCancellationRequested);
    }

    [Fact]
    public async Task CancelIfFaulted_FaultedWithCancellationException_WrapsFaultAndCancelsSibling()
    {
        // Arrange.
        using var sibling = new CancellationTokenSource();
        var error = new OperationCanceledException();
        var source = new TaskCompletionSource<int>();

        // Act.
        Task<int> wait = source.Task.CancelIfFaulted(sibling);
        Assert.False(wait.IsCompleted);
        await RunOnWorkerAsync(() => source.SetException(error));

        // Assert.
        await AssertCompletesAsync(wait, nameof(TaskExtensions.CancelIfFaulted));
        var fault = await Assert.ThrowsAsync<TaskFaultedException>(() => wait);
        Assert.True(wait.IsFaulted);
        Assert.Same(error, fault.InnerException);
        Assert.True(sibling.IsCancellationRequested);
    }

    #endregion

    #region AwaitWithTimeout Tests

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_NullTask_RejectsTask(TimeoutOverload overload)
    {
        // Arrange.
        var start = () => StartWait(null!, overload, TimeSpan.Zero, () => Result);

        // Act & Assert.
        await AssertRejectsNullAsync("task", start);
    }

    [Fact]
    public async Task AwaitWithTimeoutAndFallbackAsync_NullFactory_RejectsFactoryEvenForCompletedTask()
    {
        // Arrange.
        var completed = Task.FromResult(Result);

        // Act.
        var start = () => completed.AwaitWithTimeoutAndFallbackAsync(TimeSpan.Zero, null!);

        // Assert.
        await AssertRejectsNullAsync("fallbackFactory", start);
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_ZeroTimeoutOnPendingTask_AppliesTimeoutPolicy(TimeoutOverload overload)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        int calls = 0;

        // Act.
        Task wait = StartWait(source.Task, overload, TimeSpan.Zero, () => ++calls);

        // Assert.
        await AssertCompletesAsync(wait, overload.ToString());
        switch (overload)
        {
            case TimeoutOverload.Task:
                await wait;
                break;
            case TimeoutOverload.Result:
                Assert.Equal(default, await (Task<int>) wait);
                break;
            case TimeoutOverload.TaskWithException:
            case TimeoutOverload.ResultWithException:
                await Assert.ThrowsAsync<TimeoutException>(() => wait);
                break;
            case TimeoutOverload.ResultWithFallback:
                Assert.Equal(1, await (Task<int>) wait);
                Assert.Equal(1, calls);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(overload));
        }
        Assert.False(source.Task.IsCompleted);
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_CanceledTokenAtZero_CancelsTheWait(TimeoutOverload overload)
    {
        // Arrange.
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var source = new TaskCompletionSource<int>();
        int calls = 0;

        // Act.
        Task wait = StartWait(source.Task, overload, TimeSpan.Zero, () => ++calls, cancellation.Token);

        // Assert.
        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => wait);
        Assert.Equal(cancellation.Token, error.CancellationToken);
        Assert.Equal(0, calls);
    }

    [Fact]
    public async Task AwaitWithTimeout_CompletedTaskWinsAtZero_SkipsFallback()
    {
        // Arrange.
        var task = Task.FromResult(Result);
        int calls = 0;

        // Act.
        Task<int> wait = task.AwaitWithTimeoutAndFallbackAsync(TimeSpan.Zero, () => ++calls);

        // Assert.
        Assert.True(wait.IsCompleted);
        Assert.Equal(Result, await wait);
        Assert.Equal(0, calls);
    }

    [Fact]
    public async Task AwaitWithTimeout_DelayFinishesFirst_PropagatesFallbackFailure()
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        var error = new InvalidOperationException();

        // Act.
        Task<int> wait = source.Task.AwaitWithTimeoutAndFallbackAsync(
            TimeSpan.FromMilliseconds(10),
            () => throw error
        );

        // Assert.
        await AssertCompletesAsync(wait, nameof(TaskExtensions.AwaitWithTimeoutAndFallbackAsync));
        Assert.Same(error, await Assert.ThrowsAsync<InvalidOperationException>(() => wait));
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_TaskFinishesRightAfterTheTimeout_KeepsTheTimeout(TimeoutOverload overload)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        const int fallback = -1;

        // Act.
        Task wait = RunOnResume(
            () => source.SetResult(Result),
            () => StartWait(source.Task, overload, TimeSpan.FromMilliseconds(20), () => fallback)
        );

        // Assert.
        await AssertCompletesAsync(wait, overload.ToString());
        Assert.True(source.Task.IsCompletedSuccessfully);
        Assert.Equal(
            overload is TimeoutOverload.TaskWithException or TimeoutOverload.ResultWithException,
            wait.Exception?.InnerException is TimeoutException
        );
        if (wait is Task<int> { IsCompletedSuccessfully: true } result)
        {
            Assert.Equal(overload == TimeoutOverload.ResultWithFallback ? fallback : 0, await result);
        }
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_TaskFailsRightAfterTheTimeout_StillReportsTheUnobservedFailure(
        TimeoutOverload overload)
    {
        // Arrange.
        var error = new InvalidOperationException();
        int reports = 0;
        EventHandler<UnobservedTaskExceptionEventArgs> count = (_, args) =>
        {
            if (args.Exception.InnerExceptions.Contains(error)) Interlocked.Increment(ref reports);
        };
        TaskScheduler.UnobservedTaskException += count;

        try
        {
            // Act.
            await RunOnWorkerAsync(() => WaitForTheTimeout(error, overload));
            bool reported = SpinWait.SpinUntil(
                () =>
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    return Volatile.Read(ref reports) > 0;
                },
                TestLimit
            );

            // Assert.
            Assert.True(reported, "The wait observed the failure of the task.");
        }
        finally
        {
            TaskScheduler.UnobservedTaskException -= count;
        }

        // A separate method leaves no reference to the failed task.
        [MethodImpl(MethodImplOptions.NoInlining)]
        static void WaitForTheTimeout(Exception error, TimeoutOverload overload)
        {
            var source = new TaskCompletionSource<int>();
            Task wait = RunOnResume(
                () => source.SetException(error),
                () => StartWait(source.Task, overload, TimeSpan.FromMilliseconds(20), () => 0)
            );
            Assert.True(((IAsyncResult) wait).AsyncWaitHandle.WaitOne(TestLimit));
            Assert.True(source.Task.IsFaulted);
            Assert.NotSame(error, wait.Exception?.InnerException);
        }
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_TaskFinishesRightAfterTheCancellation_KeepsTheCancellation(
        TimeoutOverload overload)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        using var cancellation = new CancellationTokenSource();

        // Act.
        Task wait = RunOnResume(
            () => source.SetResult(Result),
            () => StartWait(source.Task, overload, Timeout.InfiniteTimeSpan, () => 0, cancellation.Token)
        );
        cancellation.Cancel();

        // Assert.
        await AssertCanceledAsync(wait, cancellation.Token, overload.ToString());
        Assert.True(source.Task.IsCompletedSuccessfully);
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_TaskIsCanceledRightAfterTheCaller_KeepsTheTokenOfTheCaller(
        TimeoutOverload overload)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        using var caller = new CancellationTokenSource();
        var other = new CancellationToken(canceled: true);

        // Act.
        Task wait = RunOnResume(
            () => source.SetCanceled(other),
            () => StartWait(source.Task, overload, Timeout.InfiniteTimeSpan, () => 0, caller.Token)
        );
        caller.Cancel();

        // Assert.
        await AssertCanceledAsync(wait, caller.Token, overload.ToString());
        Assert.True(source.Task.IsCanceled);
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_CallerCancelsRightAfterTheTask_KeepsTheTokenOfTheTask(
        TimeoutOverload overload)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        using var caller = new CancellationTokenSource();
        var other = new CancellationToken(canceled: true);

        // Act.
        Task wait = RunOnResume(
            caller.Cancel,
            () => StartWait(source.Task, overload, Timeout.InfiniteTimeSpan, () => 0, caller.Token)
        );
        source.SetCanceled(other);

        // Assert.
        await AssertCanceledAsync(wait, other, overload.ToString());
        Assert.True(caller.IsCancellationRequested);
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_TaskObservesTheSameTokenFirst_PropagatesTheExceptionOfTheTask(
        TimeoutOverload overload)
    {
        // Arrange.
        using var caller = new CancellationTokenSource();
        var step = new TaskCompletionSource();
        var error = new OperationCanceledException(caller.Token);

        // Act.
        Task wait = StartWait(FailAfterStepAsync(), overload, Timeout.InfiniteTimeSpan, () => 0, caller.Token);
        // A token calls its newest callback first, so the task ends before the wait.
        using var registration = caller.Token.Register(step.SetResult);
        await RunOnWorkerAsync(caller.Cancel);

        // Assert.
        await AssertCompletesAsync(wait, overload.ToString());
        Assert.Same(error, await Assert.ThrowsAsync<OperationCanceledException>(() => wait));
        Assert.True(wait.IsCanceled);

        async Task<int> FailAfterStepAsync()
        {
            await step.Task.ConfigureAwait(false);
            throw error;
        }
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_TaskEndsInAnOlderCallbackOfTheToken_CanPropagateItsOutcome(
        TimeoutOverload overload)
    {
        // The wait observes the token on another thread, so the task almost always ends first.
        const int attempts = 100;

        for (int attempt = 0; attempt < attempts; attempt++)
        {
            // Arrange.
            using var caller = new CancellationTokenSource();
            var source = new TaskCompletionSource<int>();
            using var registration = caller.Token.Register(() => source.SetResult(Result));

            // Act.
            Task wait = StartWait(source.Task, overload, Timeout.InfiniteTimeSpan, () => 0, caller.Token);
            await RunOnWorkerAsync(caller.Cancel);
            await AssertCompletesAsync(wait, overload.ToString());

            // Assert.
            if (wait.IsCompletedSuccessfully) return;
        }

        Assert.Fail($"The cancellation replaced the result of the task in {attempts} attempts.");
    }

    [Fact]
    public async Task AwaitWithTimeout_TaskFailsWithItsOwnTimeout_ReportsTheFailureOfTheTask()
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        var error = new TimeoutException();

        // Act.
        Task<int> wait = source.Task.AwaitWithTimeoutAndFallbackAsync(Timeout.InfiniteTimeSpan, () => 0);
        source.SetException(error);

        // Assert.
        Assert.Same(error, await Assert.ThrowsAsync<TimeoutException>(() => wait));
    }

    [Fact]
    public async Task AwaitWithTimeout_TaskFinishesBeforeDelay_NeverCallsFallback()
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        var timeout = TimeSpan.FromSeconds(1);
        var fallback = new FallbackProbe();

        // Act.
        Task<int> wait = null!;
        bool completedBeforeResult = false;
        await RunOnWorkerAsync(() =>
        {
            wait = source.Task.AwaitWithTimeoutAndFallbackAsync(timeout, fallback.Invoke);
            completedBeforeResult = wait.IsCompleted;
            source.SetResult(Result);
        });

        // Assert.
        Assert.False(completedBeforeResult, "The wait finished before the source supplied its result.");
        await AssertCompletesAsync(wait, nameof(TaskExtensions.AwaitWithTimeoutAndFallbackAsync));
        Assert.Equal(Result, await wait);
        await fallback.ObserveAsync(timeout + timeout);
        Assert.Equal(0, fallback.Calls);
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_CallerCancelsInfiniteWait_PreservesTokenAndSkipsFallback(
        TimeoutOverload overload)
    {
        // Arrange.
        using var caller = new CancellationTokenSource();
        var source = new TaskCompletionSource<int>();
        var token = caller.Token;
        int calls = 0;

        // Act.
        Task wait = StartWait(source.Task, overload, Timeout.InfiniteTimeSpan, () => ++calls, token);
        Assert.False(wait.IsCompleted);
        await RunOnWorkerAsync(caller.Cancel);
        // A canceled delay can queue its continuation. Resume the test before timing the result.
        await Task.Yield();

        // Assert.
        await AssertCanceledAsync(wait, token, overload.ToString());
        Assert.Equal(0, calls);
        Assert.False(source.Task.IsCompleted);
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_PendingTaskFails_PropagatesOriginalFault(TimeoutOverload overload)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        var error = new InvalidOperationException();
        // Exercise a fault before the deadline as well as waits with no deadline.
        var timeout = overload == TimeoutOverload.ResultWithException ? TestLimit : Timeout.InfiniteTimeSpan;

        // Act.
        Task wait = StartWait(source.Task, overload, timeout, () => Result);
        Assert.False(wait.IsCompleted);
        await RunOnWorkerAsync(() => source.SetException(error));

        // Assert.
        await AssertCompletesAsync(wait, overload.ToString());
        Assert.Same(error, await Assert.ThrowsAsync<InvalidOperationException>(() => wait));
        Assert.True(wait.IsFaulted);
    }

    [Fact]
    public async Task AwaitWithTimeoutAsync_CanceledTaskAtZero_PreservesToken()
    {
        // Arrange.
        using var caller = new CancellationTokenSource();
        caller.Cancel();
        var token = caller.Token;
        var canceled = Task.FromCanceled<int>(token);

        // Act.
        var wait = canceled.AwaitWithTimeoutAsync(TimeSpan.Zero);

        // Assert.
        await AssertCanceledAsync(wait, token, nameof(TaskExtensions.AwaitWithTimeoutAsync));
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_CancellationExceptionAsFault_PreservesFaultedState(TimeoutOverload overload)
    {
        // Arrange.
        var source = new TaskCompletionSource<int>();
        var error = new OperationCanceledException();
        var timeout = Timeout.InfiniteTimeSpan;

        // Act.
        Task pending = StartWait(source.Task, overload, timeout, () => Result);
        Assert.False(pending.IsCompleted);
        await RunOnWorkerAsync(() => source.SetException(error));
        Task completed = StartWait(source.Task, overload, timeout, () => Result);

        // Assert.
        await AssertCancellationFaultAsync(pending, error, $"Pending {overload}");
        await AssertCancellationFaultAsync(completed, error, $"Completed {overload}");
    }

    [Theory]
    [ClassData(typeof(TimeoutOverloadCases))]
    public async Task AwaitWithTimeout_InvalidDelay_RejectsDelay(TimeoutOverload overload)
    {
        // Arrange.
        // Only the plain Task overload validates the delay before returning a completed task.
        var task = overload == TimeoutOverload.Task
            ? Task.FromResult(Result)
            : new TaskCompletionSource<int>().Task;
        var timeout = overload == TimeoutOverload.ResultWithException ? TimeSpan.MaxValue : InvalidDelay;

        // Act.
        Task wait = StartWait(task, overload, timeout, () => Result);

        // Assert.
        await AssertCompletesAsync(wait, overload.ToString());
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => wait);
    }

    [Fact]
    public async Task AwaitWithTimeout_CompletedResult_SkipsDelayValidation()
    {
        // Arrange.
        var completed = Task.FromResult(Result);

        // Act.
        var withException = completed.AwaitWithTimeoutAndExceptionAsync(InvalidDelay);
        var withFallback = completed.AwaitWithTimeoutAndFallbackAsync(InvalidDelay, () => 0);

        // Assert.
        await AssertCompletesAsync(withException, nameof(TaskExtensions.AwaitWithTimeoutAndExceptionAsync));
        await AssertCompletesAsync(withFallback, nameof(TaskExtensions.AwaitWithTimeoutAndFallbackAsync));
        Assert.Equal(Result, await withException);
        Assert.Equal(Result, await withFallback);
    }

    [Fact]
    public async Task AwaitWithTimeout_LargeDelay_UsesRuntimeLimit()
    {
        // Arrange.
        var timeout = TimeSpan.FromMilliseconds((long) int.MaxValue + 1);
        Task task = Task.CompletedTask;

        // Act.
        Task wait = task.AwaitWithTimeoutAsync(timeout);

        // Assert.
        await AssertCompletesAsync(wait, nameof(TaskExtensions.AwaitWithTimeoutAsync));
        await wait;
    }

    #endregion

    #region Helper Methods

    private static int ReadAtZero(Task<int> task, ResultOverload overload)
    {
        return overload switch
        {
            ResultOverload.TimeSpan => task.ResultWithUnwrappedExceptions(TimeSpan.Zero),
            ResultOverload.Milliseconds => task.ResultWithUnwrappedExceptions(0),
            ResultOverload.MillisecondsWithToken => task.ResultWithUnwrappedExceptions(0, CancellationToken.None),
            _ => throw new ArgumentOutOfRangeException(nameof(overload)),
        };
    }

    private static Task StartWait(
        Task<int> task, TimeoutOverload overload, TimeSpan timeout,
        Func<int> fallback, CancellationToken token = default)
    {
        Task withoutResult = task;
        return overload switch
        {
            TimeoutOverload.Task => withoutResult.AwaitWithTimeoutAsync(timeout, token),
            TimeoutOverload.TaskWithException => withoutResult.AwaitWithTimeoutAndExceptionAsync(timeout, token),
            TimeoutOverload.Result => task.AwaitWithTimeoutAsync(timeout, token),
            TimeoutOverload.ResultWithException => task.AwaitWithTimeoutAndExceptionAsync(timeout, token),
            TimeoutOverload.ResultWithFallback => task.AwaitWithTimeoutAndFallbackAsync(timeout, fallback, token),
            _ => throw new ArgumentOutOfRangeException(nameof(overload)),
        };
    }

    private static Task RunOnResume(Action change, Func<Task> start)
    {
        // The change arrives when the continuation of the wait restores its execution context.
        // At that moment the wait is over, but its code did not run yet.
        int calls = 0;
        var marker = new AsyncLocal<bool>(context =>
        {
            if (context is { ThreadContextChanged: true, CurrentValue: true }
                && Interlocked.Increment(ref calls) == 1)
            {
                change();
            }
        })
        {
            Value = true
        };
        Task wait = start();
        marker.Value = false;
        return wait;
    }

    private static async Task AssertCancellationFaultAsync(
        Task task, OperationCanceledException error, string operation)
    {
        await AssertCompletesAsync(task, operation);
        Assert.Same(error, await Assert.ThrowsAsync<OperationCanceledException>(() => task));
        Assert.True(task.IsFaulted, $"{operation} was {task.Status}.");
    }

    private static async Task AssertCanceledAsync(Task task, CancellationToken token, string operation)
    {
        await AssertCompletesAsync(task, operation);
        var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
        Assert.True(task.IsCanceled);
        Assert.Equal(token, error.CancellationToken);
    }

    #endregion
}
