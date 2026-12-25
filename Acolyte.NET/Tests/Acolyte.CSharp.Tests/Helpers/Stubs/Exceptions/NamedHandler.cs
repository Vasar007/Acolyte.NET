using System;
using Acolyte.Exceptions.Handlers;

namespace Acolyte.Tests.Helpers.Stubs.Exceptions;

internal sealed record NamedHandler(string Name) : IUnhandledExceptionHandler
{
    public void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
    }
}
