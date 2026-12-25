using System;
using System.Threading.Tasks;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal sealed class BrokenResource : IDisposable, IAsyncDisposable
{
    public int Attempts { get; private set; }
    public int FormatCalls { get; private set; }

    public void Dispose()
    {
        ++Attempts;
        throw new FormatException();
    }

    public ValueTask DisposeAsync()
    {
        ++Attempts;
        return ValueTask.FromException(new BrokenMessageException());
    }

    public override string ToString()
    {
        ++FormatCalls;
        throw new ObjectDisposedException(nameof(BrokenResource));
    }
}
