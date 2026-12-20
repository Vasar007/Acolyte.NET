using System;
using System.Threading.Tasks;
using Acolyte.Basic.Disposal;
using Acolyte.Collections;
using Acolyte.Tests.Helpers.Collections.Concurrent;
using Xunit;

namespace Acolyte.Tests.Collections;

public sealed class ScopeFailureTests
{
    public ScopeFailureTests()
    {
    }

    [Fact]
    public void Dispose_ResourceCannotBeFormatted_ReleasesRemainingItems()
    {
        int calls = 0;
        var failure = new BrokenResource();
        using var scope = new DisposableScope();
        scope.Capture(new DisposableAction(() => ++calls));
        scope.Capture(failure);

        int disposed = WarningTraceListener.Capture(
            () =>
            {
                scope.Dispose();
                return calls;
            },
            out string warnings
        );

        Assert.Equal(1, disposed);
        Assert.Contains(nameof(BrokenResource), warnings);
        Assert.Contains("Failed to dispose", warnings);
        Assert.Equal(1, failure.Attempts);
        Assert.Equal(0, failure.FormatCalls);
    }

    [Fact]
    public async Task DisposeAsync_ExceptionMessageThrows_ReleasesRemainingItems()
    {
        int calls = 0;
        var failure = new BrokenResource();
        await using var scope = new AsyncDisposableScope();
        scope.CaptureSync(new DisposableAction(() => ++calls));
        scope.Capture(failure);

        await scope.DisposeAsync();

        Assert.Equal(1, calls);
        Assert.Equal(1, failure.Attempts);
    }

    private sealed class BrokenResource : IDisposable, IAsyncDisposable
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

    private sealed class BrokenMessageException : Exception
    {
        public override string Message => throw new InvalidOperationException();
    }
}
