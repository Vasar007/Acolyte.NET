using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Acolyte.Threading.Tasks.Extensions;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Threading.Tasks;

[MemoryDiagnoser]
public class PooledValueTaskBenchmarks
{
    private readonly CancellationTokenSource _cancellation = new();
    private readonly Channel<int> _channel = Channel.CreateBounded<int>(1);

    [GlobalSetup]
    public async Task Setup()
    {
        if (await Completed() != 1 || await Pending() != 1)
        {
            throw new InvalidOperationException("Unexpected channel result.");
        }
    }

    [Benchmark]
    public ValueTask<int> Completed() => new ValueTask<int>(1).CancelIfFaulted(_cancellation);

    [Benchmark]
    public async ValueTask<int> Pending()
    {
        ValueTask<int> value = _channel.Reader.ReadAsync().CancelIfFaulted(_cancellation);
        _channel.Writer.TryWrite(1);
        return await value.ConfigureAwait(false);
    }
}
