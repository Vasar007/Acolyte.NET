using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Assertions;
using Acolyte.Common;
using Acolyte.Linq.Operators;
using Acolyte.Threading.Tasks;

namespace Acolyte.Linq;

public static partial class AsyncEnumerableExtensions
{
    /// <summary>
    /// Performs the specified function on each element of the <paramref name="source" /> by
    /// incorporating element's index and wraps execution in
    /// <see cref="TaskHelper.WhenAllResultsOrExceptions(IEnumerable{Task})" /> to make task for
    /// every item in <paramref name="source" /> safe. You can unwrap results and process it.
    /// A cancellation token allows the work to be canceled.
    /// </summary>
    /// <remarks>
    /// If the source fails, the loop starts no more callbacks and waits for the running ones.
    /// The returned task then fails with the exception of the source.
    /// After a cancellation, the loop still reads the source, because each item needs a result. The source can stop itself.
    /// A callback that never ends keeps the loop running.
    /// </remarks>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">An asynchronous sequence of values to perform function.</param>
    /// <param name="function">
    /// A function to apply on each <paramref name="source" /> element.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional cancellation token for canceling the sequence at any time.
    /// This method passes <paramref name="cancellationToken" /> to
    /// <paramref name="function" />.
    /// </param>
    /// <returns>
    /// A task that represents the completion of work on each item of <paramref name="source" />
    /// queued to execute in the thread pool. Task contains results from function invocation on
    /// each item of <paramref name="source" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="function" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="TaskCanceledException">The task has been canceled.</exception>
    /// <exception cref="ObjectDisposedException">
    /// The <see cref="CancellationTokenSource" /> associated with
    /// <paramref name="cancellationToken" /> was disposed.
    /// </exception>
    public static Task<Result<NoneResult, Exception>[]> SafeParallelForEachAwaitWithCancellationAsync<TSource>(
        this IAsyncEnumerable<TSource> source, Func<TSource, CancellationToken, Task> function,
        CancellationToken cancellationToken = default)
    {
        source.ThrowIfNull();
        function.ThrowIfNull();

        return ParallelLoopOperator.RunSafeAsync(
            source,
            (item, _) => ForEachAwaitWithCancallationAsyncOperator.PerformFuncWithCancellation(
                item, function, cancellationToken
            ),
            cancellationToken
        );
    }

    /// <summary>
    /// Performs the specified function on each element of the <paramref name="source" /> by
    /// incorporating element's index and wraps execution in
    /// <see cref="TaskHelper.WhenAllResultsOrExceptions(IEnumerable{Task})" /> to make task for
    /// every item in <paramref name="source" /> safe. You can unwrap results and process it.
    /// A cancellation token allows the work to be canceled.
    /// </summary>
    /// <remarks>
    /// If the source fails, the loop starts no more callbacks and waits for the running ones.
    /// The returned task then fails with the exception of the source.
    /// After a cancellation, the loop still reads the source, because each item needs a result. The source can stop itself.
    /// A callback that never ends keeps the loop running.
    /// </remarks>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <param name="source">An asynchronous sequence of values to perform function.</param>
    /// <param name="function">
    /// A transform function to apply on each <paramref name="source" /> element; the second
    /// parameter of the <paramref name="function" /> represents the index of the
    /// <paramref name="source" /> element.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional cancellation token for canceling the sequence at any time.
    /// This method passes <paramref name="cancellationToken" /> to
    /// <paramref name="function" />.
    /// </param>
    /// <returns>
    /// A task that represents the completion of work on each item of <paramref name="source" />
    /// queued to execute in the thread pool. Task contains results from function invocation on
    /// each item of <paramref name="source" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="function" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="TaskCanceledException">The task has been canceled.</exception>
    /// <exception cref="ObjectDisposedException">
    /// The <see cref="CancellationTokenSource" /> associated with
    /// <paramref name="cancellationToken" /> was disposed.
    /// </exception>
    public static Task<Result<NoneResult, Exception>[]> SafeParallelForEachAwaitWithCancellationAsync<TSource>(
        this IAsyncEnumerable<TSource> source,
        Func<TSource, int, CancellationToken, Task> function,
        CancellationToken cancellationToken = default)
    {
        source.ThrowIfNull();
        function.ThrowIfNull();

        return ParallelLoopOperator.RunSafeAsync(
            source,
            (item, index) => ForEachAwaitWithCancallationAsyncOperator.PerformFuncWithCancellation(
                item, index, function, cancellationToken
            ),
            cancellationToken
        );
    }

    /// <summary>
    /// Performs the specified function on each element of the <paramref name="source" /> by
    /// incorporating element's index and wraps execution in
    /// <see cref="TaskHelper.WhenAllResultsOrExceptions(IEnumerable{Task})" /> to make task for
    /// every item in <paramref name="source" /> safe. You can unwrap results and process it.
    /// A cancellation token allows the work to be canceled.
    /// </summary>
    /// <remarks>
    /// If the source fails, the loop starts no more callbacks and waits for the running ones.
    /// The returned task then fails with the exception of the source.
    /// After a cancellation, the loop still reads the source, because each item needs a result. The source can stop itself.
    /// A callback that never ends keeps the loop running.
    /// </remarks>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <typeparam name="TResult">
    /// The type of element that <paramref name="function" /> returns.
    /// </typeparam>
    /// <param name="source">An asynchronous sequence of values to perform function.</param>
    /// <param name="function">
    /// A transform function to apply on each <paramref name="source" /> element.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional cancellation token for canceling the sequence at any time.
    /// This method passes <paramref name="cancellationToken" /> to
    /// <paramref name="function" />.
    /// </param>
    /// <returns>
    /// A task that represents the completion of work on each item of <paramref name="source" />
    /// queued to execute in the thread pool. Task contains results from function invocation on
    /// each item of <paramref name="source" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="function" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="TaskCanceledException">The task has been canceled.</exception>
    /// <exception cref="ObjectDisposedException">
    /// The <see cref="CancellationTokenSource" /> associated with
    /// <paramref name="cancellationToken" /> was disposed.
    /// </exception>
    public static Task<Result<TResult, Exception>[]> SafeParallelForEachAwaitWithCancellationAsync<TSource, TResult>(
        this IAsyncEnumerable<TSource> source,
        Func<TSource, CancellationToken, Task<TResult>> function,
        CancellationToken cancellationToken = default)
    {
        source.ThrowIfNull();
        function.ThrowIfNull();

        return ParallelLoopOperator.RunSafeAsync(
            source,
            (item, _) => ForEachAwaitWithCancallationAsyncOperator.PerformFuncWithCancellation(
                item, function, cancellationToken
            ),
            cancellationToken
        );
    }

    /// <summary>
    /// Performs the specified function on each element of the <paramref name="source" /> by
    /// incorporating element's index and wraps execution in
    /// <see cref="TaskHelper.WhenAllResultsOrExceptions(IEnumerable{Task})" /> to make task for
    /// every item in <paramref name="source" /> safe. You can unwrap results and process it.
    /// A cancellation token allows the work to be canceled.
    /// </summary>
    /// <remarks>
    /// If the source fails, the loop starts no more callbacks and waits for the running ones.
    /// The returned task then fails with the exception of the source.
    /// After a cancellation, the loop still reads the source, because each item needs a result. The source can stop itself.
    /// A callback that never ends keeps the loop running.
    /// </remarks>
    /// <typeparam name="TSource">
    /// The type of the elements of <paramref name="source" />.
    /// </typeparam>
    /// <typeparam name="TResult">
    /// The type of element that <paramref name="function" /> returns.
    /// </typeparam>
    /// <param name="source">An asynchronous sequence of values to perform function.</param>
    /// <param name="function">
    /// A transform function to apply on each <paramref name="source" /> element; the second
    /// parameter of the <paramref name="function" /> represents the index of the
    /// <paramref name="source" /> element.
    /// </param>
    /// <param name="cancellationToken">
    /// Optional cancellation token for canceling the sequence at any time.
    /// This method passes <paramref name="cancellationToken" /> to
    /// <paramref name="function" />.
    /// </param>
    /// <returns>
    /// A task that represents the completion of work on each item of <paramref name="source" />
    /// queued to execute in the thread pool. Task contains results from function invocation on
    /// each item of <paramref name="source" />.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="source" /> is <see langword="null" />. -or-
    /// <paramref name="function" /> is <see langword="null" />.
    /// </exception>
    /// <exception cref="TaskCanceledException">The task has been canceled.</exception>
    /// <exception cref="ObjectDisposedException">
    /// The <see cref="CancellationTokenSource" /> associated with
    /// <paramref name="cancellationToken" /> was disposed.
    /// </exception>
    public static Task<Result<TResult, Exception>[]> SafeParallelForEachAwaitWithCancellationAsync<TSource, TResult>(
        this IAsyncEnumerable<TSource> source,
        Func<TSource, int, CancellationToken, Task<TResult>> function,
        CancellationToken cancellationToken = default)
    {
        source.ThrowIfNull();
        function.ThrowIfNull();

        return ParallelLoopOperator.RunSafeAsync(
            source,
            (item, index) => ForEachAwaitWithCancallationAsyncOperator.PerformFuncWithCancellation(
                item, index, function, cancellationToken
            ),
            cancellationToken
        );
    }
}
