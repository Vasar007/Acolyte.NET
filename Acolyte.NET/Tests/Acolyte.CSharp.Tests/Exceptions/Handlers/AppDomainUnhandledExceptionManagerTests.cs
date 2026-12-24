using System;
using System.Runtime.CompilerServices;
using Acolyte.Exceptions.Handlers;
using Xunit;

namespace Acolyte.Tests.Exceptions.Handlers;

public sealed class AppDomainUnhandledExceptionManagerTests
{
    public AppDomainUnhandledExceptionManagerTests()
    {
    }

    [Fact]
    public void UnregisterHandler_EqualHandler_ReleasesTheRegisteredInstance()
    {
        // Act.
        WeakReference registered = Register("audit", "audit");
        Collect();

        // Assert.
        Assert.False(registered.IsAlive, "The event still refers to the removed handler.");
    }

    [Fact]
    public void UnregisterHandler_DifferentHandler_KeepsTheSubscription()
    {
        // Act.
        WeakReference registered = Register("first", "second");
        Collect();

        // Assert.
        Assert.True(registered.IsAlive);

        AppDomainUnhandledExceptionManager.UnregisterAllHandlers();
        Collect();
        Assert.False(registered.IsAlive);
    }

    // The handler must not stay in a local variable of the test method.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference Register(string registeredName, string removedName)
    {
        var handler = new Handler(registeredName);
        AppDomainUnhandledExceptionManager.RegisterHandler(handler);
        AppDomainUnhandledExceptionManager.UnregisterHandler(new Handler(removedName));
        return new WeakReference(handler);
    }

    private static void Collect()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    private sealed record Handler(string Name) : IUnhandledExceptionHandler
    {
        public void HandleUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
        }
    }
}
