using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// Gives items to a parallel loop and records what the loop does with them.
/// </summary>
public sealed class ParallelLoopRecorder
{
    public const int FirstItem = 10;
    public const int ItemCount = 5;
    public const int FailedIndex = 2;
    public static readonly TimeSpan LongWait = TimeSpan.FromSeconds(10);

    private readonly TaskCompletionSource _firstCall = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public ConcurrentQueue<Call> Calls { get; } = new();

    public int Count { get; init; } = ItemCount;

    public int? FailedCall { get; init; }

    public Exception? SourceFailure { get; init; }

    /// <summary>
    /// The callback of the first item waits for this task.
    /// </summary>
    public Task Release { get; init; } = Task.CompletedTask;

    public Action<int>? OnRead { get; set; }

    public bool IsPending { get; init; }

    public int Reads { get; private set; }

    public bool IsSourceDisposed { get; private set; }

    public Task FirstCall => _firstCall.Task;

    public IEnumerable<string> ExpectedResults =>
        Enumerable.Range(FirstItem, Count).Select(GetResult);

    public ParallelLoopRecorder()
    {
    }

    public string Visit(int item, int? index, CancellationToken? token)
    {
        Calls.Enqueue(new Call(item, index, token));
        _firstCall.TrySetResult();
        if (item == FirstItem) Assert.True(Release.Wait(LongWait));
        return item - FirstItem == FailedCall ? throw new FormatException() : GetResult(item);
    }

    public async Task<string> VisitAsync(int item, int? index, CancellationToken? token)
    {
        await Task.Yield();
        return Visit(item, index, token);
    }

    public IEnumerable<int> GetItems()
    {
        try
        {
            for (int index = 0; index < Count; ++index)
            {
                ++Reads;
                OnRead?.Invoke(index);
                yield return FirstItem + index;
            }

            if (SourceFailure is not null) throw SourceFailure;
        }
        finally
        {
            IsSourceDisposed = true;
        }
    }

    public IAsyncEnumerable<int> GetAsyncItems(CancellationToken token)
    {
        if (IsPending) return WaitForeverAsync();

        // A source that reports its reads ignores the token, so only the loop can stop the reads.
        return OnRead is null ? ReadAsync(token) : ReadWithoutTokenAsync();
    }

    private static string GetResult(int item) => $"r{item}";

    private static async IAsyncEnumerable<int> WaitForeverAsync([EnumeratorCancellation] CancellationToken token = default)
    {
        await Task.Delay(Timeout.Infinite, token);
        yield break;
    }

    private async IAsyncEnumerable<int> ReadWithoutTokenAsync()
    {
        await foreach (int item in ReadAsync(CancellationToken.None))
        {
            yield return item;
        }
    }

    private async IAsyncEnumerable<int> ReadAsync([EnumeratorCancellation] CancellationToken token)
    {
        await Task.Yield();
        foreach (int item in GetItems())
        {
            token.ThrowIfCancellationRequested();
            yield return item;
        }
    }

    public sealed record Call(int Item, int? Index, CancellationToken? Token);
}
