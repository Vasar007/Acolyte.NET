using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Assertions;
using Acolyte.Common;
using Acolyte.Exceptions;

namespace Acolyte.Threading.Tasks.Extensions
{
    /// <summary>
    /// Captures value task outcomes and configures how continuations resume.
    /// </summary>
    public static class ValueTaskExtensions
    {
        #region Results Or Exceptions

        /// <summary>
        /// Captures the result or the exception from a value task, including cancellation.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="task">The value task to await.</param>
        /// <returns>A value task that returns the result on success or the caught exception on failure.</returns>
        public static async ValueTask<Result<TResult, Exception>> WrapResultOrExceptionAsync<TResult>(
            this ValueTask<TResult> task)
        {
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
        /// Captures successful completion or the exception from a value task, including cancellation.
        /// </summary>
        /// <param name="task">The value task to await.</param>
        /// <returns>A value task that returns a success marker on success or the caught exception on failure.</returns>
        public static async ValueTask<Result<NoneResult, Exception>> WrapResultOrExceptionAsync(
            this ValueTask task)
        {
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

        #endregion

        #region Cancellation

        /// <summary>
        /// Requests cancellation of related operations if the value task faults.
        /// </summary>
        /// <remarks>
        /// Cancellation of the input alone does not trigger a cancellation request.
        /// </remarks>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="task">The value task to observe.</param>
        /// <param name="cancellationTokenSource">The source that signals the related operations.</param>
        /// <returns>A value task that returns the original result on success.</returns>
        /// <exception cref="ArgumentNullException">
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
        public static async ValueTask<TResult> CancelIfFaulted<TResult>(
            this ValueTask<TResult> task, CancellationTokenSource cancellationTokenSource)
        {
            cancellationTokenSource.ThrowIfNull(nameof(cancellationTokenSource));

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

        #region Configure

        /// <summary>
        /// Allows the continuation to resume without the captured context.
        /// </summary>
        /// <param name="task">The value task to await.</param>
        /// <returns>An awaitable that uses this context policy.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredValueTaskAwaitable WithoutCapturedContext(this ValueTask task)
        {
            return task.ConfigureAwait(false);
        }

        /// <summary>
        /// Allows the continuation to resume without the captured context.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="task">The value task to await.</param>
        /// <returns>An awaitable that returns the original result and uses this context policy.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredValueTaskAwaitable<TResult> WithoutCapturedContext<TResult>(
            this ValueTask<TResult> task)
        {
            return task.ConfigureAwait(false);
        }

        /// <summary>
        /// Requests that the continuation resume on the captured context, if available.
        /// </summary>
        /// <param name="task">The value task to await.</param>
        /// <returns>An awaitable that uses this context policy.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredValueTaskAwaitable WithCapturedContext(this ValueTask task)
        {
            return task.ConfigureAwait(true);
        }

        /// <summary>
        /// Requests that the continuation resume on the captured context, if available.
        /// </summary>
        /// <typeparam name="TResult">The type of the task result.</typeparam>
        /// <param name="task">The value task to await.</param>
        /// <returns>An awaitable that returns the original result and uses this context policy.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ConfiguredValueTaskAwaitable<TResult> WithCapturedContext<TResult>(
            this ValueTask<TResult> task)
        {
            return task.ConfigureAwait(true);
        }

        #endregion
    }
}
