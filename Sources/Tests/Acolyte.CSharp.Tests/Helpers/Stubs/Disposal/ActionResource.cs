using System;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal sealed record ActionResource(Action OnDispose) : IDisposable
{
    public void Dispose() => OnDispose();
}
