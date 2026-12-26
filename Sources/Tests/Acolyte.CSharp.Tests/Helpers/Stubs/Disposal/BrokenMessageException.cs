using System;

namespace Acolyte.Tests.Helpers.Stubs.Disposal;

internal sealed class BrokenMessageException : Exception
{
    public override string Message => throw new InvalidOperationException();
}
