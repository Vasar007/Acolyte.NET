using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Common;
using Acolyte.Threading.Tasks;

namespace Acolyte.Linq.Operators;

/// <summary>
/// Reads the source of a parallel loop, starts the callbacks and waits for all of them.
/// </summary>
/// <remarks>
/// A failure of the source comes first, then the failures of the callbacks, then a cancellation.
/// The safe forms return one result for each item, so they read the source to its end after a cancellation.
/// </remarks>
internal static class ParallelLoopOperator
{
    public static Task RunAsync<TSource>(IEnumerable<TSource> source,
        Func<TSource, int, Task> start, CancellationToken cancellationToken)
    {
        return EndAsync(StartAll(source, start, cancellationToken), cancellationToken);
    }

    public static Task<TResult[]> RunAsync<TSource, TResult>(IEnumerable<TSource> source,
        Func<TSource, int, Task<TResult>> start, CancellationToken cancellationToken)
    {
        return EndAsync(StartAll(source, start, cancellationToken), cancellationToken);
    }

    public static async Task RunAsync<TSource>(IAsyncEnumerable<TSource> source,
        Func<TSource, int, Task> start, CancellationToken cancellationToken)
    {
        StartedLoop<Task> loop = await StartAllAsync(source, start, isSafe: false, cancellationToken)
            .ConfigureAwait(false);
        await EndAsync(loop, cancellationToken).ConfigureAwait(false);
    }

    public static async Task<TResult[]> RunAsync<TSource, TResult>(IAsyncEnumerable<TSource> source,
        Func<TSource, int, Task<TResult>> start, CancellationToken cancellationToken)
    {
        StartedLoop<Task<TResult>> loop = await StartAllAsync(source, start, isSafe: false, cancellationToken)
            .ConfigureAwait(false);
        return await EndAsync(loop, cancellationToken).ConfigureAwait(false);
    }

    public static Task<Result<NoneResult, Exception>[]> RunSafeAsync<TSource>(IEnumerable<TSource> source,
        Func<TSource, int, Task> start)
    {
        return EndSafeAsync(StartAll(source, start, CancellationToken.None));
    }

    public static Task<Result<TResult, Exception>[]> RunSafeAsync<TSource, TResult>(
        IEnumerable<TSource> source, Func<TSource, int, Task<TResult>> start)
    {
        return EndSafeAsync(StartAll(source, start, CancellationToken.None));
    }

    public static async Task<Result<NoneResult, Exception>[]> RunSafeAsync<TSource>(
        IAsyncEnumerable<TSource> source, Func<TSource, int, Task> start,
        CancellationToken cancellationToken)
    {
        StartedLoop<Task> loop = await StartAllAsync(source, start, isSafe: true, cancellationToken)
            .ConfigureAwait(false);
        return await EndSafeAsync(loop).ConfigureAwait(false);
    }

    public static async Task<Result<TResult, Exception>[]> RunSafeAsync<TSource, TResult>(
        IAsyncEnumerable<TSource> source, Func<TSource, int, Task<TResult>> start,
        CancellationToken cancellationToken)
    {
        StartedLoop<Task<TResult>> loop = await StartAllAsync(source, start, isSafe: true, cancellationToken)
            .ConfigureAwait(false);
        return await EndSafeAsync(loop).ConfigureAwait(false);
    }

    private static StartedLoop<TTask> StartAll<TSource, TTask>(IEnumerable<TSource> source,
        Func<TSource, int, TTask> start, CancellationToken cancellationToken)
    {
        var tasks = new List<TTask>();
        try
        {
            if (cancellationToken.IsCancellationRequested) return new(tasks, IsCanceled: true);

            foreach (TSource item in source)
            {
                tasks.Add(start(item, tasks.Count));
                if (cancellationToken.IsCancellationRequested) return new(tasks, IsCanceled: true);
            }

            return new(tasks);
        }
        catch (Exception ex)
        {
            return new(tasks, Failure: ex);
        }
    }

    private static async Task<StartedLoop<TTask>> StartAllAsync<TSource, TTask>(
        IAsyncEnumerable<TSource> source, Func<TSource, int, TTask> start, bool isSafe,
        CancellationToken cancellationToken)
    {
        var tasks = new List<TTask>();
        try
        {
            if (!isSafe && cancellationToken.IsCancellationRequested) return new(tasks, IsCanceled: true);

            await foreach (TSource item in source.WithCancellation(cancellationToken).ConfigureAwait(false))
            {
                tasks.Add(start(item, tasks.Count));
                if (!isSafe && cancellationToken.IsCancellationRequested) return new(tasks, IsCanceled: true);
            }

            return new(tasks);
        }
        catch (Exception ex)
        {
            return new(tasks, Failure: ex);
        }
    }

    // WhenAll waits for each task and prefers a failure to a cancellation. It reports the failures in the order of their
    // completion, so the completed task of the source must be the first one.
    private static Task EndAsync(StartedLoop<Task> loop, CancellationToken cancellationToken)
    {
        if (loop.Failure is not null) return Task.WhenAll(loop.Tasks.Prepend(ToTask<NoneResult>(loop.Failure)));
        if (loop.IsCanceled) return Task.WhenAll(loop.Tasks.Append(Task.FromCanceled(cancellationToken)));

        return Task.WhenAll(loop.Tasks);
    }

    private static Task<TResult[]> EndAsync<TResult>(StartedLoop<Task<TResult>> loop,
        CancellationToken cancellationToken)
    {
        if (loop.Failure is not null) return Task.WhenAll(loop.Tasks.Prepend(ToTask<TResult>(loop.Failure)));
        if (loop.IsCanceled) return Task.WhenAll(loop.Tasks.Append(Task.FromCanceled<TResult>(cancellationToken)));

        return Task.WhenAll(loop.Tasks);
    }

    private static Task<Result<NoneResult, Exception>[]> EndSafeAsync(StartedLoop<Task> loop)
    {
        return loop.Failure is null
            ? TaskHelper.WhenAllResultsOrExceptions(loop.Tasks)
            : FailAsync<Result<NoneResult, Exception>[]>(loop.Tasks, loop.Failure);
    }

    private static Task<Result<TResult, Exception>[]> EndSafeAsync<TResult>(StartedLoop<Task<TResult>> loop)
    {
        return loop.Failure is null
            ? TaskHelper.WhenAllResultsOrExceptions(loop.Tasks)
            : FailAsync<Result<TResult, Exception>[]>(loop.Tasks, loop.Failure);
    }

    private static async Task<T> FailAsync<T>(IEnumerable<Task> tasks, Exception failure)
    {
        // A safe loop never throws the failure of a callback, also if the source ends with a cancellation.
        await Task.WhenAll(tasks).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        return await ToTask<T>(failure).ConfigureAwait(false);
    }

    private static Task<T> ToTask<T>(Exception failure)
    {
        // Like an async method, the builder turns an OperationCanceledException into a canceled task and keeps its token.
        var builder = AsyncTaskMethodBuilder<T>.Create();
        builder.SetException(failure);
        return builder.Task;
    }

    private readonly record struct StartedLoop<TTask>(List<TTask> Tasks, Exception? Failure = null,
        bool IsCanceled = false);
}
