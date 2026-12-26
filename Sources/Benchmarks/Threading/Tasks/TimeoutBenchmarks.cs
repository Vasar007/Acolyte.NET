using System;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Threading.Tasks;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Threading.Tasks;

[MemoryDiagnoser]
public class TimeoutBenchmarks
{
    private static readonly TimeSpan Limit = TimeSpan.FromMinutes(1);
    private readonly CancellationTokenSource _cancellation = new();
    private readonly Task<int> _completed = Task.FromResult(1);
    private readonly Task<int> _never = new TaskCompletionSource<int>().Task;

    [GlobalSetup]
    public async Task Setup()
    {
        if (await Pending() != 1 || await PendingWithToken() != 1 || await Completed() != 1 || await Elapsed() != 0)
        {
            throw new InvalidOperationException("Unexpected task result.");
        }
    }

    [Benchmark]
    public Task<int> Pending() => Complete(default);

    [Benchmark]
    public Task<int> PendingWithToken() => Complete(_cancellation.Token);

    [Benchmark]
    public Task<int> Completed() => _completed.AwaitWithTimeoutAsync(Limit);

    [Benchmark]
    public Task<int> Elapsed() => _never.AwaitWithTimeoutAsync(TimeSpan.Zero);

    private static Task<int> Complete(CancellationToken cancellationToken)
    {
        var source = new TaskCompletionSource<int>();
        Task<int> guarded = source.Task.AwaitWithTimeoutAsync(Limit, cancellationToken);
        source.SetResult(1);
        return guarded;
    }
}
