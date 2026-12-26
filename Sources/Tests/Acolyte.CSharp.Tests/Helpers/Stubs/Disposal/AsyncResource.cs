using System;
using System.Threading.Tasks;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal sealed record AsyncResource(Func<ValueTask> Cleanup) : IAsyncDisposable
{
    public ValueTask DisposeAsync() => Cleanup();
}
