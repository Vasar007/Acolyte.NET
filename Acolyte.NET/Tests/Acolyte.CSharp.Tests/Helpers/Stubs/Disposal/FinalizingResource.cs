using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;
using Acolyte.Basic.Disposal;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal sealed class FinalizingResource : FinalizingAsyncDisposable
{
    private readonly ConcurrentQueue<bool> _calls;
    private readonly ConcurrentQueue<bool> _asyncCalls;

    public FinalizingResource(ConcurrentQueue<bool> calls, ConcurrentQueue<bool> asyncCalls)
    {
        _calls = calls;
        _asyncCalls = asyncCalls;
    }

    public bool IsBroken { get; init; }

    protected override void Dispose(bool disposing)
    {
        _calls.Enqueue(disposing);
        if (disposing && IsBroken) throw new IOException();
    }

    protected override ValueTask DisposeAsync(bool disposing)
    {
        _asyncCalls.Enqueue(disposing);
        return IsBroken ? ValueTask.FromException(new IOException()) : default;
    }
}
