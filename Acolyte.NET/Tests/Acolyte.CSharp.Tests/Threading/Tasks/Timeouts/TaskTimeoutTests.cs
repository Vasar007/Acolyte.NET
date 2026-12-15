using System;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Exceptions;
using Acolyte.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Threading.Tasks.Timeouts
{
    public sealed class TaskTimeoutTests
    {
        private const int Result = 42;
        private static readonly TimeSpan TestLimit = TimeSpan.FromSeconds(5);

        public TaskTimeoutTests()
        {
        }

        #region ResultWithUnwrappedExceptions Tests

        [Fact]
        public void ResultWithUnwrappedExceptions_NullTask_ThrowsImmediately()
        {
            // Arrange.
            Task<int> task = null!;
            var calls = new Action[]
            {
                () => task.ResultWithUnwrappedExceptions(TimeSpan.Zero),
                () => task.ResultWithUnwrappedExceptions(0),
                () => task.ResultWithUnwrappedExceptions(0, CancellationToken.None),
            };

            // Act & Assert.
            foreach (Action call in calls)
            {
                Assert.Throws<ArgumentNullException>("task", call);
            }
        }

        [Fact]
        public Task ResultWithUnwrappedExceptions_ZeroTimeSpan_StopsWaiting()
        {
            // Arrange, Act & Assert.
            return AssertTimeoutAsync(task => task.ResultWithUnwrappedExceptions(TimeSpan.Zero));
        }

        [Fact]
        public Task ResultWithUnwrappedExceptions_ZeroMilliseconds_StopsWaiting()
        {
            // Arrange, Act & Assert.
            return AssertTimeoutAsync(task => task.ResultWithUnwrappedExceptions(0));
        }

        [Fact]
        public Task ResultWithUnwrappedExceptions_ZeroMillisecondsWithToken_StopsWaiting()
        {
            // Arrange, Act & Assert.
            return AssertTimeoutAsync(task => task.ResultWithUnwrappedExceptions(0, CancellationToken.None));
        }

        [Fact]
        public void ResultWithUnwrappedExceptions_CompletedTask_ReturnsResultOrOriginalFault()
        {
            // Arrange.
            var error = new InvalidOperationException();
            var failed = Task.FromException<int>(error);
            var completed = Task.FromResult(Result);

            var act = () =>
            {
                _ = failed.ResultWithUnwrappedExceptions(0, CancellationToken.None);
            };

            // Act & Assert.
            Assert.Equal(Result, completed.ResultWithUnwrappedExceptions(TimeSpan.Zero));
            Assert.Equal(Result, completed.ResultWithUnwrappedExceptions(Timeout.Infinite));
            Assert.Same(error, Assert.Throws<InvalidOperationException>(act));
        }

        [Fact]
        public void ResultWithUnwrappedExceptions_AlreadyCanceledZeroWait_PreservesCallerToken()
        {
            // Arrange.
            var source = new TaskCompletionSource<int>();
            using var caller = new CancellationTokenSource();
            caller.Cancel();
            var token = caller.Token;

            // Act.
            var wait = () =>
            {
                _ = source.Task.ResultWithUnwrappedExceptions(0, token);
            };

            // Assert.
            var error = Assert.ThrowsAny<OperationCanceledException>(wait);
            Assert.Equal(token, error.CancellationToken);
            Assert.False(source.Task.IsCompleted);
        }

        [Fact]
        public void ResultWithUnwrappedExceptions_CanceledToken_PreservesValidationAndCompletedResult()
        {
            // Arrange.
            var source = new TaskCompletionSource<int>();
            var token = new CancellationToken(canceled: true);
            var completed = Task.FromResult(Result);
            var failure = new InvalidOperationException();
            var faulted = Task.FromException<int>(failure);

            // Act.
            var invalidWait = () =>
            {
                _ = source.Task.ResultWithUnwrappedExceptions(-2, token);
            };
            var faultedWait = () =>
            {
                _ = faulted.ResultWithUnwrappedExceptions(0, token);
            };

            // Assert.
            Assert.Throws<ArgumentOutOfRangeException>(invalidWait);
            Assert.Equal(Result, completed.ResultWithUnwrappedExceptions(0, token));
            Assert.Same(failure, Assert.Throws<InvalidOperationException>(faultedWait));
        }

        [Fact]
        public async Task ResultWithUnwrappedExceptions_CanceledWait_PreservesCallerToken()
        {
            // Arrange.
            var source = new TaskCompletionSource<int>();
            var token = new CancellationToken(canceled: true);

            // Act.
            var wait = RunOnWorkerAsync(() => source.Task.ResultWithUnwrappedExceptions(1000, token));

            // Assert.
            try
            {
                var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => wait);
                Assert.Equal(token, error.CancellationToken);
            }
            finally
            {
                source.TrySetResult(Result);
            }
        }

        #endregion

        #region CancelIfFaulted Tests

        [Fact]
        public void CancelIfFaulted_NullArgument_ThrowsImmediately()
        {
            // Arrange.
            using var sibling = new CancellationTokenSource();
            Task<int> missing = null!;
            var calls = new Action[]
            {
                () => missing.CancelIfFaulted(sibling),
                () => Task.FromResult(Result).CancelIfFaulted(null!),
            };

            // Act & Assert.
            foreach (Action call in calls)
            {
                Assert.Throws<ArgumentNullException>(call);
            }
        }

        [Fact]
        public async Task CancelIfFaulted_CanceledTask_PropagatesCancellationAndLeavesSiblingRunning()
        {
            // Arrange.
            using var sibling = new CancellationTokenSource();
            var token = new CancellationToken(canceled: true);
            var task = Task.FromCanceled<int>(token);

            // Act.
            Task<int> wait = task.CancelIfFaulted(sibling);

            // Assert.
            await AssertCanceledAsync(wait, token);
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
            await AssertCompletesAsync(wait);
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
            await AssertCompletesAsync(wait);
            var fault = await Assert.ThrowsAsync<TaskFaultedException>(() => wait);
            Assert.Same(error, fault.InnerException);
            Assert.True(sibling.IsCancellationRequested);
        }

        #endregion

        #region AwaitWithTimeout Tests

        [Fact]
        public async Task AwaitWithTimeout_NullArgument_RejectsEachMissingInput()
        {
            // Arrange.
            Task missing = null!;
            Task<int> missingResult = null!;
            var calls = new Func<Task>[]
            {
                () => missing.AwaitWithTimeoutAsync(TimeSpan.Zero),
                () => missing.AwaitWithTimeoutAndExceptionAsync(TimeSpan.Zero),
                () => missingResult.AwaitWithTimeoutAsync(TimeSpan.Zero),
                () => missingResult.AwaitWithTimeoutAndExceptionAsync(TimeSpan.Zero),
                () => missingResult.AwaitWithTimeoutAndFallbackAsync(TimeSpan.Zero, () => Result),
                () => Task.FromResult(Result).AwaitWithTimeoutAndFallbackAsync(TimeSpan.Zero, null!),
            };

            // Act & Assert.
            foreach (Func<Task> call in calls)
            {
                await Assert.ThrowsAsync<ArgumentNullException>(call);
            }
        }

        [Fact]
        public async Task AwaitWithTimeout_ZeroTimeoutOnPendingTask_AppliesEachTimeoutPolicy()
        {
            // Arrange.
            var source = new TaskCompletionSource<int>();
            Task task = source.Task;
            int calls = 0;

            // Act.
            Task silent = task.AwaitWithTimeoutAsync(TimeSpan.Zero);
            Task<int> value = source.Task.AwaitWithTimeoutAsync(TimeSpan.Zero);
            Task failure = task.AwaitWithTimeoutAndExceptionAsync(TimeSpan.Zero);
            Task<int> failedResult = source.Task.AwaitWithTimeoutAndExceptionAsync(TimeSpan.Zero);
            Task<int> fallback = source.Task.AwaitWithTimeoutAndFallbackAsync(
                TimeSpan.Zero,
                () => ++calls
            );

            // Assert.
            foreach (Task wait in new Task[] { silent, value, failure, failedResult, fallback })
            {
                await AssertCompletesAsync(wait);
            }

            await silent;
            Assert.Equal(default, await value);
            await Assert.ThrowsAsync<TimeoutException>(() => failure);
            await Assert.ThrowsAsync<TimeoutException>(() => failedResult);
            Assert.Equal(1, await fallback);
            Assert.Equal(1, calls);
            Assert.False(task.IsCompleted);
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
            await AssertCompletesAsync(wait);
            Assert.Same(error, await Assert.ThrowsAsync<InvalidOperationException>(() => wait));
        }

        [Fact]
        public async Task AwaitWithTimeout_TaskFinishesBeforeDelay_NeverCallsFallback()
        {
            // Arrange.
            var source = new TaskCompletionSource<int>();
            var timeout = TimeSpan.FromMilliseconds(100);
            int calls = 0;

            // Act.
            Task<int> wait = null!;
            await RunOnWorkerAsync(() =>
            {
                wait = source.Task.AwaitWithTimeoutAndFallbackAsync(
                    timeout,
                    () => Interlocked.Increment(ref calls)
                );
                Assert.False(wait.IsCompleted);
                source.SetResult(Result);
            });

            // Assert.
            await AssertCompletesAsync(wait);
            Assert.Equal(Result, await wait);
            await Task.Delay(timeout + timeout);
            Assert.Equal(0, Volatile.Read(ref calls));
        }

        [Fact]
        public async Task AwaitWithTimeout_CallerCancelsInfiniteWait_PreservesTokenAndSkipsFallback()
        {
            // Arrange.
            using var caller = new CancellationTokenSource();
            var source = new TaskCompletionSource<int>();
            Task task = source.Task;
            TimeSpan timeout = Timeout.InfiniteTimeSpan;
            CancellationToken token = caller.Token;
            int calls = 0;

            // Act.
            var waits = new Task[]
            {
                task.AwaitWithTimeoutAsync(timeout, token),
                task.AwaitWithTimeoutAndExceptionAsync(timeout, token),
                source.Task.AwaitWithTimeoutAsync(timeout, token),
                source.Task.AwaitWithTimeoutAndExceptionAsync(timeout, token),
                source.Task.AwaitWithTimeoutAndFallbackAsync(timeout, () => ++calls, token),
            };
            await RunOnWorkerAsync(caller.Cancel);

            // Assert.
            foreach (Task wait in waits)
            {
                await AssertCanceledAsync(wait, token);
            }
            Assert.Equal(0, calls);
            Assert.False(task.IsCompleted);
        }

        [Fact]
        public async Task AwaitWithTimeout_OriginalTaskFailsOrCancels_PreservesOutcome()
        {
            // Arrange.
            var source = new TaskCompletionSource<int>();
            var error = new InvalidOperationException();
            var token = new CancellationToken(canceled: true);
            var canceled = Task.FromCanceled<int>(token);
            Task task = source.Task;

            // Act.
            Task failure = task.AwaitWithTimeoutAsync(Timeout.InfiniteTimeSpan);
            Task<int> failedResult = source.Task.AwaitWithTimeoutAndExceptionAsync(TestLimit);
            Task<int> cancellation = canceled.AwaitWithTimeoutAsync(TimeSpan.Zero);
            Assert.False(failure.IsCompleted);
            Assert.False(failedResult.IsCompleted);
            await RunOnWorkerAsync(() => source.SetException(error));

            // Assert.
            await AssertCompletesAsync(failure);
            await AssertCompletesAsync(failedResult);
            Assert.Same(error, await Assert.ThrowsAsync<InvalidOperationException>(() => failure));
            Assert.Same(error, await Assert.ThrowsAsync<InvalidOperationException>(() => failedResult));
            await AssertCanceledAsync(cancellation, token);
        }

        [Fact]
        public async Task AwaitWithTimeout_CancellationExceptionAsFault_PreservesFaultedState()
        {
            // Arrange.
            var source = new TaskCompletionSource<int>();
            var error = new OperationCanceledException();
            Task task = source.Task;
            var timeout = Timeout.InfiniteTimeSpan;

            // Act.
            Task pending = task.AwaitWithTimeoutAsync(timeout);
            Task<int> pendingResult = source.Task.AwaitWithTimeoutAndExceptionAsync(timeout);
            Assert.False(pending.IsCompleted);
            Assert.False(pendingResult.IsCompleted);
            await RunOnWorkerAsync(() => source.SetException(error));
            Task completed = task.AwaitWithTimeoutAsync(timeout);
            Task<int> completedResult = source.Task.AwaitWithTimeoutAndExceptionAsync(timeout);

            // Assert.
            foreach (Task wait in new[] { pending, pendingResult, completed, completedResult })
            {
                await AssertCompletesAsync(wait);
                Assert.Same(error, await Assert.ThrowsAsync<OperationCanceledException>(() => wait));
                Assert.True(wait.IsFaulted);
            }
        }

        [Fact]
        public async Task AwaitWithTimeout_InvalidDelay_PreservesValidationOrder()
        {
            // Arrange.
            var invalid = TimeSpan.FromMilliseconds(-2);
            var source = new TaskCompletionSource<int>();
            var completed = Task.FromResult(Result);
            var calls = new Func<Task>[]
            {
                () => ((Task) completed).AwaitWithTimeoutAsync(invalid),
                () => source.Task.AwaitWithTimeoutAndExceptionAsync(TimeSpan.MaxValue),
                () => source.Task.AwaitWithTimeoutAndFallbackAsync(invalid, () => Result),
                () => source.Task.AwaitWithTimeoutAsync(invalid),
                () => ((Task) source.Task).AwaitWithTimeoutAndExceptionAsync(invalid),
            };

            // Act & Assert.
            foreach (Func<Task> call in calls)
            {
                Task wait = call();
                await AssertCompletesAsync(wait);
                await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => wait);
            }

            Assert.Equal(Result, await completed.AwaitWithTimeoutAndExceptionAsync(invalid));
            Assert.Equal(Result, await completed.AwaitWithTimeoutAndFallbackAsync(invalid, () => 0));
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
            await AssertCompletesAsync(wait);
#if NETFRAMEWORK
            await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => wait);
#else
            await wait;
#endif
        }

        #endregion

        #region Helper Methods

        private static async Task AssertTimeoutAsync(Func<Task<int>, int> getResult)
        {
            var source = new TaskCompletionSource<int>();
            var wait = RunOnWorkerAsync(() => getResult(source.Task));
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

        private static async Task AssertCanceledAsync(Task task, CancellationToken token)
        {
            await AssertCompletesAsync(task);
            var error = await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);
            Assert.True(task.IsCanceled);
            Assert.Equal(token, error.CancellationToken);
        }

        private static async Task RunOnWorkerAsync(Action operation)
        {
            // A busy test pool can delay both Task.Run and continuations of a source completed under xUnit.
            using var started = new ManualResetEventSlim();
            Task worker = Task.Factory.StartNew(
                () =>
                {
                    started.Set();
                    operation();
                },
                CancellationToken.None,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default
            );

            Assert.True(started.Wait(TestLimit));
            await AssertCompletesAsync(worker);
            await worker;
        }

        private static async Task AssertCompletesAsync(Task task)
        {
            using var limit = new CancellationTokenSource();
            Task winner = await Task.WhenAny(task, Task.Delay(TestLimit, limit.Token));
            limit.Cancel();
            Assert.Same(task, winner);
        }

        #endregion
    }
}
