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

        /// <summary>
        /// Captures the result or the exception from a task, including cancellation.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="task">The task to await.</param>
        /// <returns>A task that returns the result on success or the caught exception on failure.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        public static async Task<Result<TResult, Exception>> WrapResultOrExceptionAsync<TResult>(
            this Task<TResult> task)
        {
            ArgumentNullException.ThrowIfNull(task);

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

        /// <summary>
        /// Captures successful completion or the exception from a task, including cancellation.
        /// </summary>
        /// <param name="task">The task to await.</param>
        /// <returns>A task that returns a success marker on success or the caught exception on failure.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        public static async Task<Result<NoneResult, Exception>> WrapResultOrExceptionAsync(
            this Task task)
        {
            ArgumentNullException.ThrowIfNull(task);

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

        /// <summary>
        /// Waits for all tasks and records failures and cancellations as individual outcomes.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="tasks">The array of tasks to observe.</param>
        /// <returns>A task that returns one result or exception per input, in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="tasks" /> or one of its elements is <see langword="null" />.
        /// </exception>
        public static Task<Result<TResult, Exception>[]> WhenAllResultsOrExceptions<TResult>(
            this Task<TResult>[] tasks)
        {
            ArgumentNullException.ThrowIfNull(tasks);

            return Task.WhenAll(tasks.Select(task => task.WrapResultOrExceptionAsync()));
        }

        /// <summary>
        /// Waits for all tasks and records failures and cancellations as individual outcomes.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="tasks">The sequence of tasks to observe.</param>
        /// <returns>A task that returns one result or exception per input, in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="tasks" /> or one of its elements is <see langword="null" />.
        /// </exception>
        public static Task<Result<TResult, Exception>[]> WhenAllResultsOrExceptions<TResult>(
            this IEnumerable<Task<TResult>> tasks)
        {
            ArgumentNullException.ThrowIfNull(tasks);

            return Task.WhenAll(tasks.Select(task => task.WrapResultOrExceptionAsync()));
        }

        /// <summary>
        /// Waits for all tasks and records failures and cancellations as individual outcomes.
        /// </summary>
        /// <param name="tasks">The array of tasks to observe.</param>
        /// <returns>A task that returns one success marker or exception per input, in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="tasks" /> or one of its elements is <see langword="null" />.
        /// </exception>
        public static Task<Result<NoneResult, Exception>[]> WhenAllResultsOrExceptions(
            this Task[] tasks)
        {
            ArgumentNullException.ThrowIfNull(tasks);

            return Task.WhenAll(tasks.Select(task => task.WrapResultOrExceptionAsync()));
        }

        /// <summary>
        /// Waits for all tasks and records failures and cancellations as individual outcomes.
        /// </summary>
        /// <param name="tasks">The sequence of tasks to observe.</param>
        /// <returns>A task that returns one success marker or exception per input, in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="tasks" /> or one of its elements is <see langword="null" />.
        /// </exception>
        public static Task<Result<NoneResult, Exception>[]> WhenAllResultsOrExceptions(
            this IEnumerable<Task> tasks)
        {
            ArgumentNullException.ThrowIfNull(tasks);

            return Task.WhenAll(tasks.Select(task => task.WrapResultOrExceptionAsync()));
        }

        /// <summary>
        /// Collects the exceptions from failed operations and skips missing exceptions.
        /// </summary>
        /// <param name="source">The outcomes to examine.</param>
        /// <returns>A read-only list of exceptions in input order.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="source" /> is <see langword="null" />.
        /// </exception>
        public static IReadOnlyList<Exception> UnwrapResultsOrExceptions(
            this IEnumerable<Result<NoneResult, Exception>> source)
        {
            ArgumentNullException.ThrowIfNull(source);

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

        /// <summary>
        /// Separates successful values from exceptions and preserves input order in each list.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="source">The outcomes to separate.</param>
        /// <returns>Two read-only lists. The first retains null results and the second skips null exceptions.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="source" /> is <see langword="null" />.
        /// </exception>
        public static (IReadOnlyList<TResult> taskResults, IReadOnlyList<Exception> taskExceptions)
            UnwrapResultsOrExceptions<TResult>(this IEnumerable<Result<TResult, Exception>> source)
        {
            ArgumentNullException.ThrowIfNull(source);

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

        /// <summary>
        /// Requests cancellation of related operations if the task faults.
        /// </summary>
        /// <remarks>
        /// Cancellation of the input alone does not trigger a cancellation request.
        /// </remarks>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="task">The task to observe.</param>
        /// <param name="cancellationTokenSource">The source that signals the related operations.</param>
        /// <returns>A task that returns the original result on success.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />. -or-
        /// <paramref name="cancellationTokenSource" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="TaskFaultedException">
        /// The input faulted and the cancellation request completed.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The input was canceled.
        /// </exception>
        /// <exception cref="ObjectDisposedException">
        /// The cancellation source was already disposed when the input faulted.
        /// </exception>
        /// <exception cref="AggregateException">
        /// A cancellation callback threw an exception.
        /// </exception>
        public static Task<TResult> CancelIfFaulted<TResult>(
            this Task<TResult> task, CancellationTokenSource cancellationTokenSource)
        {
            ArgumentNullException.ThrowIfNull(task);
            ArgumentNullException.ThrowIfNull(cancellationTokenSource);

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

        /// <summary>
        /// Runs a continuation after success or cancellation and skips it after a fault.
        /// </summary>
        /// <param name="task">The original task.</param>
        /// <param name="continuationAction">The action that receives the completed task.</param>
        /// <returns>A task that represents the continuation.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />. -or-
        /// <paramref name="continuationAction" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="TaskFaultedException">
        /// The original task faulted. The continuation task reports this exception.
        /// </exception>
        public static Task CheckedContinueWith(this Task task, Action<Task> continuationAction)
        {
            ArgumentNullException.ThrowIfNull(task);
            ArgumentNullException.ThrowIfNull(continuationAction);

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                continuationAction(p);
            });
        }

        /// <summary>
        /// Runs a continuation after success or cancellation and skips it after a fault.
        /// </summary>
        /// <typeparam name="TResult">The result type of the original task.</typeparam>
        /// <param name="task">The original task.</param>
        /// <param name="continuationAction">The action that receives the completed task.</param>
        /// <returns>A task that represents the continuation.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />. -or-
        /// <paramref name="continuationAction" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="TaskFaultedException">
        /// The original task faulted. The continuation task reports this exception.
        /// </exception>
        public static Task CheckedContinueWith<TResult>(this Task<TResult> task,
            Action<Task<TResult>> continuationAction)
        {
            ArgumentNullException.ThrowIfNull(task);
            ArgumentNullException.ThrowIfNull(continuationAction);

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                continuationAction(p);
            });
        }

        /// <summary>
        /// Runs a continuation after success or cancellation and skips it after a fault.
        /// </summary>
        /// <typeparam name="TResult">The result type of the original task.</typeparam>
        /// <typeparam name="TNewResult">The result type of the continuation.</typeparam>
        /// <param name="task">The original task.</param>
        /// <param name="continuationFunction">The function that receives the completed task.</param>
        /// <returns>A task that returns the result of the continuation.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />. -or-
        /// <paramref name="continuationFunction" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="TaskFaultedException">
        /// The original task faulted. The continuation task reports this exception.
        /// </exception>
        public static Task<TNewResult> CheckedContinueWith<TResult, TNewResult>(
            this Task<TResult> task, Func<Task<TResult>, TNewResult> continuationFunction)
        {
            ArgumentNullException.ThrowIfNull(task);
            ArgumentNullException.ThrowIfNull(continuationFunction);

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                return continuationFunction(p);
            });
        }

        /// <summary>
        /// Runs a continuation after success or cancellation and skips it after a fault.
        /// </summary>
        /// <typeparam name="TResult">The result type of the continuation.</typeparam>
        /// <param name="task">The original task.</param>
        /// <param name="continuationFunction">The function that receives the completed task.</param>
        /// <returns>A task that returns the result of the continuation.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />. -or-
        /// <paramref name="continuationFunction" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="TaskFaultedException">
        /// The original task faulted. The continuation task reports this exception.
        /// </exception>
        public static Task<TResult> CheckedContinueWith<TResult>(this Task task,
            Func<Task, TResult> continuationFunction)
        {
            ArgumentNullException.ThrowIfNull(task);
            ArgumentNullException.ThrowIfNull(continuationFunction);

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                return continuationFunction(p);
            });
        }

        /// <summary>
        /// Runs an asynchronous continuation after success or cancellation and skips it after a fault.
        /// </summary>
        /// <typeparam name="TNewResult">The result type of the continuation.</typeparam>
        /// <param name="task">The original task.</param>
        /// <param name="continuationFunction">The function that receives the completed task.</param>
        /// <returns>A task that follows the task from the continuation and returns its result.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />. -or-
        /// <paramref name="continuationFunction" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="TaskFaultedException">
        /// The original task faulted. The continuation task reports this exception.
        /// </exception>
        public static Task<TNewResult> CheckedContinueWith<TNewResult>(this Task task,
            Func<Task, Task<TNewResult>> continuationFunction)
        {
            ArgumentNullException.ThrowIfNull(task);
            ArgumentNullException.ThrowIfNull(continuationFunction);

            return task.ContinueWith(p =>
            {
                p.ThrowIfFaulted();
                return continuationFunction(p);
            }).Unwrap();
        }

        /// <summary>
        /// Runs an asynchronous continuation after success or cancellation and skips it after a fault.
        /// </summary>
        /// <typeparam name="TFirst">The result type of the original task.</typeparam>
        /// <typeparam name="TNewResult">The result type of the continuation.</typeparam>
        /// <param name="task">The original task.</param>
        /// <param name="continuationFunction">The function that receives the completed task.</param>
        /// <returns>A task that follows the task from the continuation and returns its result.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />. -or-
        /// <paramref name="continuationFunction" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="TaskFaultedException">
        /// The original task faulted. The continuation task reports this exception.
        /// </exception>
        public static Task<TNewResult> CheckedContinueWith<TFirst, TNewResult>(
            this Task<TFirst> task, Func<Task<TFirst>, Task<TNewResult>> continuationFunction)
        {
            ArgumentNullException.ThrowIfNull(task);
            ArgumentNullException.ThrowIfNull(continuationFunction);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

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
            ArgumentNullException.ThrowIfNull(task);

            task.WaitWithUnwrappedExceptions(cancellationToken);
            return task.Result;
        }

        #endregion

        #region Timeout

        /// <summary>
        /// Limits the wait without canceling the original task.
        /// </summary>
        /// <remarks>
        /// The wait validates the delay even for a completed task. If the task finishes first, its outcome propagates.
        /// </remarks>
        /// <param name="task">The task to await.</param>
        /// <param name="timeout">The maximum wait, or <see cref="Timeout.InfiniteTimeSpan" /> for no time limit.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that completes successfully on timeout or follows the original task if it finishes first.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The wait starts with a delay outside the range that <c>Task.Delay</c> accepts.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The original task was canceled or the token canceled the wait.
        /// </exception>
        public static Task AwaitWithTimeoutAsync(this Task task, TimeSpan timeout,
            CancellationToken cancellationToken = default)
        {
            // Only this overload validates the delay before it checks for a completed task.
            return task is { IsCompleted: true } && IsDelayValidOnAllRuntimes(timeout)
                ? task
                : WaitWithTimeoutAsync(task, timeout, cancellationToken, throwOnTimeout: false).Unwrap();
        }

        /// <summary>
        /// Limits the wait without canceling the original task.
        /// </summary>
        /// <remarks>
        /// A completed task bypasses the delay. If the task finishes first, its outcome propagates.
        /// </remarks>
        /// <param name="task">The task to await.</param>
        /// <param name="timeout">The maximum wait, or <see cref="Timeout.InfiniteTimeSpan" /> for no time limit.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that follows the original task until the timeout.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The wait starts with a delay outside the range that <c>Task.Delay</c> accepts.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The original task was canceled or the token canceled the wait.
        /// </exception>
        /// <exception cref="TimeoutException">
        /// The delay elapsed before the task completed.
        /// </exception>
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
            ArgumentNullException.ThrowIfNull(task);

            if (await CompletedBeforeTimeoutAsync(task, timeout, cancellationToken).ConfigureAwait(false))
            {
                // Awaiting a faulted task here can turn an OperationCanceledException into cancellation.
                return task;
            }

            if (throwOnTimeout) throw new TimeoutException();
            return Task.CompletedTask;
        }

        /// <summary>
        /// Limits the wait without canceling the original task.
        /// </summary>
        /// <remarks>
        /// A completed task bypasses the delay. If the task finishes first, its outcome propagates.
        /// </remarks>
        /// <typeparam name="T">The result type of the original task.</typeparam>
        /// <param name="task">The task to await.</param>
        /// <param name="timeout">The maximum wait, or <see cref="Timeout.InfiniteTimeSpan" /> for no time limit.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that returns the original result on success or the default value of <typeparamref name="T" /> on timeout.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The wait starts with a delay outside the range that <c>Task.Delay</c> accepts.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The original task was canceled or the token canceled the wait.
        /// </exception>
        public static Task<T?> AwaitWithTimeoutAsync<T>(this Task<T> task, TimeSpan timeout,
            CancellationToken cancellationToken = default)
        {
            return task.AwaitWithTimeoutAndFallbackAsync(timeout, static () => default!, cancellationToken)!;
        }

        /// <summary>
        /// Limits the wait without canceling the original task.
        /// </summary>
        /// <remarks>
        /// A completed task bypasses the delay. If the task finishes first, its outcome propagates.
        /// </remarks>
        /// <typeparam name="T">The result type of the original task.</typeparam>
        /// <param name="task">The task to await.</param>
        /// <param name="timeout">The maximum wait, or <see cref="Timeout.InfiniteTimeSpan" /> for no time limit.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that returns the original result on success.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The wait starts with a delay outside the range that <c>Task.Delay</c> accepts.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The original task was canceled or the token canceled the wait.
        /// </exception>
        /// <exception cref="TimeoutException">
        /// The delay elapsed before the task completed.
        /// </exception>
        public static Task<T> AwaitWithTimeoutAndExceptionAsync<T>(this Task<T> task,
            TimeSpan timeout, CancellationToken cancellationToken = default)
        {
            return task.AwaitWithTimeoutAndFallbackAsync(
                timeout,
                static () => throw new TimeoutException(),
                cancellationToken
            );
        }

        /// <summary>
        /// Limits the wait without canceling the original task.
        /// </summary>
        /// <remarks>
        /// A completed task bypasses the delay. If the task finishes first, its outcome propagates.
        /// </remarks>
        /// <typeparam name="T">The result type of the original task.</typeparam>
        /// <param name="task">The task to await.</param>
        /// <param name="timeout">The maximum wait, or <see cref="Timeout.InfiniteTimeSpan" /> for no time limit.</param>
        /// <param name="fallbackFactory">The function to call only when the wait times out.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive notice of cancellation.</param>
        /// <returns>A task that returns the original result on success or the fallback value on timeout.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />. -or-
        /// <paramref name="fallbackFactory" /> is <see langword="null" />.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The wait starts with a delay outside the range that <c>Task.Delay</c> accepts.
        /// </exception>
        /// <exception cref="OperationCanceledException">
        /// The original task was canceled or the token canceled the wait.
        /// </exception>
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
            ArgumentNullException.ThrowIfNull(task);
            ArgumentNullException.ThrowIfNull(fallbackFactory);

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

        /// <summary>
        /// Allows the continuation to resume without the captured context.
        /// </summary>
        /// <param name="task">The task to await.</param>
        /// <returns>An awaitable that uses this context policy.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredTaskAwaitable WithoutCapturedContext(this Task task)
        {
            ArgumentNullException.ThrowIfNull(task);

            return task.ConfigureAwait(false);
        }

        /// <summary>
        /// Allows the continuation to resume without the captured context.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="task">The task to await.</param>
        /// <returns>An awaitable that returns the original result and uses this context policy.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredTaskAwaitable<TResult> WithoutCapturedContext<TResult>(
            this Task<TResult> task)
        {
            ArgumentNullException.ThrowIfNull(task);

            return task.ConfigureAwait(false);
        }

        /// <summary>
        /// Requests that the continuation resume on the captured context, if available.
        /// </summary>
        /// <param name="task">The task to await.</param>
        /// <returns>An awaitable that uses this context policy.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredTaskAwaitable WithCapturedContext(this Task task)
        {
            ArgumentNullException.ThrowIfNull(task);

            return task.ConfigureAwait(true);
        }

        /// <summary>
        /// Requests that the continuation resume on the captured context, if available.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="task">The task to await.</param>
        /// <returns>An awaitable that returns the original result and uses this context policy.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="task" /> is <see langword="null" />.
        /// </exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredTaskAwaitable<TResult> WithCapturedContext<TResult>(
            this Task<TResult> task)
        {
            ArgumentNullException.ThrowIfNull(task);

            return task.ConfigureAwait(true);
        }

        #endregion
    }
}
