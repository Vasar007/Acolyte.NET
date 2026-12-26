using System;
using System.Threading;
using System.Threading.Tasks;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal sealed class CountingContext : SynchronizationContext
{
    private int _posts;

    private CountingContext()
    {
    }

    public static async Task<int> CountPostsAsync(Func<Task> start, Action release)
    {
        var context = new CountingContext();
        Task task = context.Run(start);
        release();
        await task.ConfigureAwait(false);
        return Volatile.Read(ref context._posts);
    }

    public override void Post(SendOrPostCallback d, object? state)
    {
        Interlocked.Increment(ref _posts);
        base.Post(_ => Run(() => d(state)), null);
    }

    private void Run(Action action)
    {
        Run<object?>(() =>
        {
            action();
            return null;
        });
    }

    private T Run<T>(Func<T> function)
    {
        SynchronizationContext? previous = Current;
        try
        {
            SetSynchronizationContext(this);
            return function();
        }
        finally
        {
            SetSynchronizationContext(previous);
        }
    }
}
