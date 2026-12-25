using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal sealed record DualResource(List<string> Calls) : IDisposable, IAsyncDisposable
{
    public const string SyncCall = "sync";
    public const string AsyncCall = "async";

    public void Dispose() => Calls.Add(SyncCall);

    public ValueTask DisposeAsync()
    {
        Calls.Add(AsyncCall);
        return ValueTask.CompletedTask;
    }
}
