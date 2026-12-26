using System;
using System.Threading.Tasks;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal sealed class PendingResource : IDisposable, IAsyncDisposable
{
    private readonly TaskCompletionSource<bool> _release = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public int Disposals { get; private set; }

    public PendingResource()
    {
    }

    public void Dispose()
    {
        ++Disposals;
    }

    public async ValueTask DisposeAsync()
    {
        await _release.Task.ConfigureAwait(false);
        ++Disposals;
    }

    public void Release()
    {
        _release.SetResult(true);
    }
}
