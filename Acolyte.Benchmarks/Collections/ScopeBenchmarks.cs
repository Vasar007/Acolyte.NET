using System;
using System.Linq;
using System.Threading.Tasks;
using Acolyte.Collections;
using BenchmarkDotNet.Attributes;

namespace Acolyte.Benchmarks.Collections;

[MemoryDiagnoser]
public class ScopeBenchmarks
{
    private Resource[] _items = [];
    private readonly Resource _missing = new();

    [Params(1, 16, 128)]
    public int Count { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _items = Enumerable.Range(0, Count).Select(_ => new Resource()).ToArray();
        Cleanup();
        if (!Release() || Miss() || !ReleaseAsync().GetAwaiter().GetResult())
        {
            throw new InvalidOperationException("Unexpected release result.");
        }

        for (int i = 0; i < Count; ++i)
        {
            bool released = i == Count / 2;
            if (_items[i].SyncCalls != (released ? 2 : 3) || _items[i].AsyncCalls != (released ? 0 : 1))
            {
                throw new InvalidOperationException("Unexpected cleanup count.");
            }
        }
    }

    [Benchmark]
    public void Cleanup()
    {
        using var scope = new DisposableScope();
        foreach (var item in _items) scope.Capture(item);
    }

    [Benchmark]
    public bool Release()
    {
        using var scope = new DisposableScope();
        foreach (var item in _items) scope.Capture(item);
        return scope.TryRelease(_items[Count / 2]);
    }

    [Benchmark]
    public bool Miss()
    {
        using var scope = new DisposableScope();
        foreach (var item in _items) scope.Capture(item);
        return scope.TryRelease(_missing);
    }

    [Benchmark]
    public async ValueTask<bool> ReleaseAsync()
    {
        await using var scope = new DisposableScope();
        foreach (IAsyncDisposable item in _items) scope.Capture(item);
        return scope.TryRelease(_items[Count / 2]);
    }

    private sealed class Resource : IDisposable, IAsyncDisposable
    {
        public int SyncCalls { get; private set; }
        public int AsyncCalls { get; private set; }

        public void Dispose() => ++SyncCalls;

        public ValueTask DisposeAsync()
        {
            ++AsyncCalls;
            return ValueTask.CompletedTask;
        }
    }
}
