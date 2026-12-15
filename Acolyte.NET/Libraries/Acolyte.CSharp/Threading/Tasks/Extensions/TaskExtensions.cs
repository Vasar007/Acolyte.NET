using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Assertions;
using Acolyte.Common;
using Acolyte.Exceptions;

namespace Acolyte.Threading.Tasks
{
    /// <summary>
    /// Contains extension methods to work with tasks.
    /// </summary>
    public static class TaskExtensions
    {
        #region Results Or Exceptions

        public static async Task<Result<TResult, Exception>> WrapResultOrExceptionAsync<TResult>(
            this Task<TResult> task)
        {
            task.ThrowIfNullDiscard(nameof(task));

            try
            {
                TResult taskResult = await task.ConfigureAwait(false);
                return Result.Ok(taskResult);
            }
            catch (Exception ex)
            {
                return Result.Error(ex);
            }
        }

        public static async Task<Result<NoneResult, Exception>> WrapResultOrExceptionAsync(
            this Task task)
        {
            task.ThrowIfNullDiscard(nameof(task));

            try
            {
                await task.ConfigureAwait(false);
                return Result.Ok(new NoneResult());
            }
            catch (Exception ex)
            {
                return Result.Error(ex);
            }
        }

        public static Task<Result<TResult, Exception>[]> WhenAllResultsOrExceptions<TResult>(
            this Task<TResult>[] tasks)
        {
            tasks.ThrowIfNull(nameof(tasks));

            return Task.WhenAll(tasks.Select(task => task.WrapResultOrExceptionAsync()));
        }

        public static Task<Result<TResult, Exception>[]> WhenAllResultsOrExceptions<TResult>(
            this IEnumerable<Task<TResult>> tasks)
        {
            tasks.ThrowIfNull(nameof(tasks));

            return Task.WhenAll(tasks.Select(task => task.WrapResultOrExceptionAsync()));
        }

        public static Task<Result<NoneResult, Exception>[]> WhenAllResultsOrExceptions(
            this Task[] tasks)
        {
            tasks.ThrowIfNull(nameof(tasks));

            return Task.WhenAll(tasks.Select(task => task.WrapResultOrExceptionAsync()));
        }

        public static Task<Result<NoneResult, Exception>[]> WhenAllResultsOrExceptions(
            this IEnumerable<Task> tasks)
        {
            tasks.ThrowIfNull(nameof(tasks));

            return Task.WhenAll(tasks.Select(task => task.WrapResultOrExceptionAsync()));
        }

        public static IReadOnlyList<Exception> UnwrapResultsOrExceptions(
            this IEnumerable<Result<NoneResult, Exception>> source)
        {
            source.ThrowIfNull(nameof(source));

            var exceptions = new List<Exception>();
            foreach (Result<NoneResult, Exception> result in source)
            {
                // Filter null exceptions.
                if (!result.IsSuccess && result.Error is not null)
                {
                    exceptions.Add(result.Error);
                }
            }

            return exceptions.AsReadOnly();
        }

        public static (IReadOnlyList<TResult> taskResults, IReadOnlyList<Exception> taskExceptions)
            UnwrapResultsOrExceptions<TResult>(this IEnumerable<Result<TResult, Exception>> source)
        {
            source.ThrowIfNull(nameof(source));

            var taskResults = new List<TResult>();
            var taskExceptions = new List<Exception>();
            foreach (Result<TResult, Exception> item in source)
            {
                if (item.IsSuccess)
                {
                    // List allows to pass null values.
                    taskResults.Add(item.Ok!);
                }
                else if (item.Error is not null) // Filter null exceptions.
                {
                    taskExceptions.Add(item.Error);
                }
            }

            return (taskResults.AsReadOnly(), taskExceptions.AsReadOnly());
        }

        #endregion

        #region Cancellation

        public static Task<TResult> CancelIfFaulted<TResult>(
            this Task<TResult> task, CancellationTokenSource cancellationTokenSource)
        {
            task.ThrowIfNullDiscard(nameof(task));
            cancellationTokenSource.ThrowIfNull(nameof(cancellationTokenSource));

            return CancelIfFaultedAsync(task, cancellationTokenSource);
        }

        private static async Task<TResult> CancelIfFaultedAsync<TResult>(
            Task<TResult> task, CancellationTokenSource cancellationTokenSource)
        {
            try
            {
                return await task.ConfigureAwait(false);
            }
            catch (Exception ex) when (task.IsFaulted)
            {
                cancellationTokenSource.Cancel();
                throw new TaskFaultedException(
                    "Request cancellation because a task is in the faulted state.",
                    ex
                );
            }
        }

        #endregion

        #region Checked Continue

        public static Task CheckedContinueWith(this Task task, Action<Task> continuationAction)
        {
            task.ThrowIfNullDiscard(nameof(task));
            continuationAction.ThrowIfNull(nameof(continuationAction));

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                continuationAction(p);
            });
        }

        public static Task CheckedContinueWith<TResult>(this Task<TResult> task,
            Action<Task<TResult>> continuationAction)
        {
            task.ThrowIfNullDiscard(nameof(task));
            continuationAction.ThrowIfNull(nameof(continuationAction));

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                continuationAction(p);
            });
        }

        public static Task<TNewResult> CheckedContinueWith<TResult, TNewResult>(
            this Task<TResult> task, Func<Task<TResult>, TNewResult> continuationFunction)
        {
            task.ThrowIfNullDiscard(nameof(task));
            continuationFunction.ThrowIfNull(nameof(continuationFunction));

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                return continuationFunction(p);
            });
        }

        public static Task<TResult> CheckedContinueWith<TResult>(this Task task,
            Func<Task, TResult> continuationFunction)
        {
            task.ThrowIfNullDiscard(nameof(task));
            continuationFunction.ThrowIfNull(nameof(continuationFunction));

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                return continuationFunction(p);
            });
        }

        public static Task<TNewResult> CheckedContinueWith<TNewResult>(this Task task,
            Func<Task, Task<TNewResult>> continuationFunction)
        {
            task.ThrowIfNullDiscard(nameof(task));
            continuationFunction.ThrowIfNull(nameof(continuationFunction));

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                return continuationFunction(p);
            }).Unwrap();
        }

        public static Task<TNewResult> CheckedContinueWith<TFirst, TNewResult>(
            this Task<TFirst> task, Func<Task<TFirst>, Task<TNewResult>> continuationFunction)
        {
            task.ThrowIfNullDiscard(nameof(task));
            continuationFunction.ThrowIfNull(nameof(continuationFunction));

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                return continuationFunction(p);
            }).Unwrap();
        }

        #endregion

        #region Wait And Unwrap

        /// <summary>
        /// Synchronously waits for the given task to complete.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <param name="task">The task to wait for.</param>
        public static void WaitWithUnwrappedExceptions(this Task task)
        {
            task.ThrowIfNullDiscard(nameof(task));

            try
            {
                task.Wait();
            }
            catch (AggregateException ex)
            {
                throw ExceptionsHelper.UnwrapAndThrow(ex);
            }
        }

        /// <summary>
        /// Synchronously waits for the given task to complete.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <param name="task">The task to wait for.</param>
        /// <param name="timeout">
        /// A TimeSpan that represents the number of milliseconds to wait, or
        /// -1 milliseconds to wait indefinitely.
        /// </param>
        public static bool WaitWithUnwrappedExceptions(this Task task, TimeSpan timeout)
        {
            task.ThrowIfNullDiscard(nameof(task));

            try
            {
                return task.Wait(timeout);
            }
            catch (AggregateException ex)
            {
                throw ExceptionsHelper.UnwrapAndThrow(ex);
            }
        }

        /// <summary>
        /// Synchronously waits for the given task to complete.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <param name="task">The task to wait for.</param>
        /// <param name="millisecondsTimeout">
        /// The number of milliseconds to wait, or -1 to wait indefinitely.
        /// </param>
        public static bool WaitWithUnwrappedExceptions(this Task task, int millisecondsTimeout)
        {
            task.ThrowIfNullDiscard(nameof(task));

            try
            {
                return task.Wait(millisecondsTimeout);
            }
            catch (AggregateException ex)
            {
                throw ExceptionsHelper.UnwrapAndThrow(ex);
            }
        }

        /// <summary>
        /// Synchronously waits for the given task to complete.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <param name="task">The task to wait for.</param>
        /// <param name="millisecondsTimeout">
        /// The number of milliseconds to wait, or -1 to wait indefinitely.
        /// </param>
        /// <param name="cancellationToken">
        /// A cancellation token to observe while waiting for the task to complete.
        /// </param>
        public static bool WaitWithUnwrappedExceptions(this Task task, int millisecondsTimeout,
            CancellationToken cancellationToken)
        {
            task.ThrowIfNullDiscard(nameof(task));

            try
            {
                return task.Wait(millisecondsTimeout, cancellationToken);
            }
            catch (AggregateException ex)
            {
                throw ExceptionsHelper.UnwrapAndThrow(ex);
            }
        }

        /// <summary>
        /// Synchronously waits for the given task to complete.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <param name="task">The task to wait for.</param>
        /// <param name="cancellationToken">
        /// A cancellation token to observe while waiting for the task to complete.
        /// </param>
        public static void WaitWithUnwrappedExceptions(this Task task,
            CancellationToken cancellationToken)
        {
            task.ThrowIfNullDiscard(nameof(task));

            try
            {
                task.Wait(cancellationToken);
            }
            catch (AggregateException ex)
            {
                throw ExceptionsHelper.UnwrapAndThrow(ex);
            }
        }

        /// <summary>
        /// Synchronously waits for the given task to complete, and returns the result.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <typeparam name="T">The result type of the task</typeparam>
        /// <param name="task">The task to wait for.</param>
        /// <returns>The result of the completed task.</returns>
        public static T ResultWithUnwrappedExceptions<T>(this Task<T> task)
        {
            task.ThrowIfNullDiscard(nameof(task));

            task.WaitWithUnwrappedExceptions();
            return task.Result;
        }

        /// <summary>
        /// Synchronously waits for the given task to complete, and returns the result.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <typeparam name="T">The result type of the task</typeparam>
        /// <param name="task">The task to wait for.</param>
        /// <param name="timeout"><inheritdoc cref="WaitWithUnwrappedExceptions(Task, TimeSpan)" path="/param[@name='timeout']"/></param>
        /// <returns>The result of the completed task.</returns>
        /// <exception cref="TimeoutException">
        /// The task did not finish before the timeout.
        /// </exception>
        public static T ResultWithUnwrappedExceptions<T>(this Task<T> task, TimeSpan timeout)
        {
            task.ThrowIfNullDiscard(nameof(task));

            if (!task.WaitWithUnwrappedExceptions(timeout))
            {
                throw new TimeoutException();
            }

            return task.Result;
        }

        /// <summary>
        /// Synchronously waits for the given task to complete, and returns the result.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <typeparam name="T">The result type of the task</typeparam>
        /// <param name="task">The task to wait for.</param>
        /// <param name="millisecondsTimeout"><inheritdoc cref="WaitWithUnwrappedExceptions(Task, int)" path="/param[@name='millisecondsTimeout']"/></param>
        /// <returns>The result of the completed task.</returns>
        /// <exception cref="TimeoutException">
        /// The task did not finish before the timeout.
        /// </exception>
        public static T ResultWithUnwrappedExceptions<T>(this Task<T> task, int millisecondsTimeout)
        {
            task.ThrowIfNullDiscard(nameof(task));

            if (!task.WaitWithUnwrappedExceptions(millisecondsTimeout))
            {
                throw new TimeoutException();
            }

            return task.Result;
        }

        /// <summary>
        /// Synchronously waits for the given task to complete, and returns the result.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <typeparam name="T">The result type of the task</typeparam>
        /// <param name="task">The task to wait for.</param>
        /// <param name="millisecondsTimeout"><inheritdoc cref="WaitWithUnwrappedExceptions(Task, int, CancellationToken)" path="/param[@name='millisecondsTimeout']"/></param>
        /// <param name="cancellationToken"><inheritdoc cref="WaitWithUnwrappedExceptions(Task, int, CancellationToken)" path="/param[@name='cancellationToken']"/></param>
        /// <returns>The result of the completed task.</returns>
        /// <exception cref="TimeoutException">
        /// The task did not finish before the timeout.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The caller canceled the wait. Prior cancellation takes precedence over a timeout on a pending task.
        /// </exception>
        public static T ResultWithUnwrappedExceptions<T>(this Task<T> task, int millisecondsTimeout,
            CancellationToken cancellationToken)
        {
            task.ThrowIfNullDiscard(nameof(task));

            // Task.Wait can exhaust a short timeout before it observes cancellation.
            if (millisecondsTimeout >= Timeout.Infinite && !task.IsCompleted)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            if (!task.WaitWithUnwrappedExceptions(millisecondsTimeout, cancellationToken))
            {
                throw new TimeoutException();
            }

            return task.Result;
        }

        /// <summary>
        /// Synchronously waits for the given task to complete, and returns the result.
        /// Any <see cref="AggregateException" /> thrown is unwrapped to the first inner exception.
        /// </summary>
        /// <typeparam name="T">The result type of the task</typeparam>
        /// <param name="task">The task to wait for.</param>
        /// <param name="cancellationToken"><inheritdoc cref="WaitWithUnwrappedExceptions(Task, CancellationToken)" path="/param[@name='cancellationToken']"/></param>
        /// <returns>The result of the completed task.</returns>
        public static T ResultWithUnwrappedExceptions<T>(this Task<T> task,
            CancellationToken cancellationToken)
        {
            task.ThrowIfNullDiscard(nameof(task));

            task.WaitWithUnwrappedExceptions(cancellationToken);
            return task.Result;
        }

        #endregion

        #region Timeout

        public static Task AwaitWithTimeoutAsync(this Task task, TimeSpan timeout,
            CancellationToken cancellationToken = default)
        {
            // Only this overload validates the delay before it checks for a completed task.
            return task is { IsCompleted: true } && IsDelayValidOnAllRuntimes(timeout)
                ? task
                : WaitWithTimeoutAsync(task, timeout, cancellationToken, throwOnTimeout: false).Unwrap();
        }

        public static Task AwaitWithTimeoutAndExceptionAsync(this Task task, TimeSpan timeout,
            CancellationToken cancellationToken = default)
        {
            return task is { IsCompleted: true }
                ? task
                : WaitWithTimeoutAsync(task, timeout, cancellationToken, throwOnTimeout: true).Unwrap();
        }

        private static async Task<Task> WaitWithTimeoutAsync(Task task, TimeSpan timeout,
            CancellationToken cancellationToken, bool throwOnTimeout)
        {
            task.ThrowIfNullDiscard(nameof(task));

            if (await CompletedBeforeTimeoutAsync(task, timeout, cancellationToken).ConfigureAwait(false))
            {
                // Awaiting a faulted task here can turn an OperationCanceledException into cancellation.
                return task;
            }

            if (throwOnTimeout) throw new TimeoutException();
            return Task.CompletedTask;
        }

        public static Task<T?> AwaitWithTimeoutAsync<T>(this Task<T> task, TimeSpan timeout,
            CancellationToken cancellationToken = default)
        {
            return task.AwaitWithTimeoutAndFallbackAsync(timeout, static () => default!, cancellationToken)!;
        }

        public static Task<T> AwaitWithTimeoutAndExceptionAsync<T>(this Task<T> task,
            TimeSpan timeout, CancellationToken cancellationToken = default)
        {
            return task.AwaitWithTimeoutAndFallbackAsync(
                timeout,
                static () => throw new TimeoutException(),
                cancellationToken
            );
        }

        public static Task<T> AwaitWithTimeoutAndFallbackAsync<T>(this Task<T> task,
            TimeSpan timeout, Func<T> fallbackFactory, CancellationToken cancellationToken = default)
        {
            return task is { IsCompleted: true } && fallbackFactory is not null
                ? task
                : WaitWithTimeoutAsync(task, timeout, fallbackFactory, cancellationToken).Unwrap();
        }

        private static async Task<Task<T>> WaitWithTimeoutAsync<T>(Task<T> task, TimeSpan timeout,
            Func<T>? fallbackFactory, CancellationToken cancellationToken)
        {
            task.ThrowIfNullDiscard(nameof(task));
            fallbackFactory.ThrowIfNull(nameof(fallbackFactory));

            return await CompletedBeforeTimeoutAsync(task, timeout, cancellationToken).ConfigureAwait(false)
                ? task
                : Task.FromResult(fallbackFactory());
        }

        private static bool IsDelayValidOnAllRuntimes(TimeSpan timeout)
        {
            // Let Task.Delay validate values outside the range that all runtimes accept.
            return timeout >= Timeout.InfiniteTimeSpan && timeout.TotalMilliseconds <= int.MaxValue;
        }

        private static async Task<bool> CompletedBeforeTimeoutAsync(Task task, TimeSpan timeout,
            CancellationToken cancellationToken)
        {
            using var timer = cancellationToken.CanBeCanceled
                ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)
                : new CancellationTokenSource();
            var delay = Task.Delay(timeout, timer.Token);
            Task winner = await Task.WhenAny(task, delay).ConfigureAwait(false);
            if (winner == task)
            {
                timer.Cancel();
                return true;
            }

            if (delay.IsCanceled)
            {
                cancellationToken.ThrowIfCancellationRequested();
            }

            return false;
        }

        #endregion

        #region Configure

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredTaskAwaitable WithoutCapturedContext(this Task task)
        {
            task.ThrowIfNullDiscard(nameof(task));

            return task.ConfigureAwait(false);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredTaskAwaitable<TResult> WithoutCapturedContext<TResult>(
            this Task<TResult> task)
        {
            task.ThrowIfNullDiscard(nameof(task));

            return task.ConfigureAwait(false);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredTaskAwaitable WithCapturedContext(this Task task)
        {
            task.ThrowIfNullDiscard(nameof(task));

            return task.ConfigureAwait(true);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredTaskAwaitable<TResult> WithCapturedContext<TResult>(
            this Task<TResult> task)
        {
            task.ThrowIfNullDiscard(nameof(task));

            return task.ConfigureAwait(true);
        }

        #endregion
    }
}
