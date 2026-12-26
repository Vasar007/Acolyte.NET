using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Basic.Disposal;
using Acolyte.Basic.Laziness;
using Acolyte.Tests.Helpers.Stubs.Disposal;
using Xunit;

namespace Acolyte.Tests.Basic.Disposal;

/// <summary>
/// Disposal of one resource must not post back to the context of the caller.
/// A caller that blocks this context would wait forever.
/// </summary>
public sealed class AsyncDisposalContextTests
{
    private static readonly Dictionary<string, Func<PendingResource, Task>> Disposals = new()
    {
        ["Task callback"] = resource => new AsyncDisposableAction(
            async () => await resource.DisposeAsync().ConfigureAwait(false)
        ).DisposeAsync().AsTask(),
        ["ValueTask callback"] = resource => new AsyncDisposableActionValue(resource.DisposeAsync)
            .DisposeAsync().AsTask(),
        ["Resource"] = resource => resource.DisposeSafeAsync().AsTask(),
        ["Lazy resource"] = resource => CreateLazy(resource).DisposeSafeAsync().AsTask(),
        ["Resettable resource"] = resource => CreateResetable(resource).DisposeSafeAsync().AsTask(),
        ["Selected method"] = resource => resource.DisposeSyncOrAsync(isAsync: true),
    };

    public static TheoryData<string> DisposalNames => new(Disposals.Keys);

    public AsyncDisposalContextTests()
    {
    }

    [Theory]
    [MemberData(nameof(DisposalNames))]
    public async Task Dispose_PendingResource_DoesNotReturnToTheContext(string name)
    {
        // Arrange.
        var resource = new PendingResource();

        // Act.
        int posts = await CountingContext.CountPostsAsync(() => Disposals[name](resource), resource.Release);

        // Assert.
        Assert.Equal(1, resource.Disposals);
        Assert.Equal(0, posts);
    }

    [Fact]
    public async Task DisposeSafeAsync_SequenceWithAPendingResource_ReturnsToTheContextForTheNextOne()
    {
        // Arrange.
        var first = new PendingResource();
        SynchronizationContext? context = null;
        SynchronizationContext? nextContext = null;
        var next = new AsyncDisposableAction(() =>
        {
            nextContext = SynchronizationContext.Current;
            return Task.CompletedTask;
        });

        // Act.
        await CountingContext.CountPostsAsync(
            () =>
            {
                context = SynchronizationContext.Current;
                return new IAsyncDisposable?[] { null, first, next }.DisposeSafeAsync().AsTask();
            },
            first.Release
        );

        // Assert.
        Assert.NotNull(context);
        Assert.Same(context, nextContext);
    }

    private static Lazy<PendingResource?> CreateLazy(PendingResource resource)
    {
        var lazy = new Lazy<PendingResource?>(() => resource);
        _ = lazy.Value;
        return lazy;
    }

    private static ResetableLazy<PendingResource?> CreateResetable(PendingResource resource)
    {
        var lazy = new ResetableLazy<PendingResource?>(() => resource);
        _ = lazy.Value;
        return lazy;
    }

    [Fact]
    public async Task DisposeSafe_EarlierNames_DisposeEachResource()
    {
        // Arrange.
        var disposed = new List<string>();
        AsyncDisposableAction Create(string name)
        {
            return new AsyncDisposableAction(() =>
            {
                disposed.Add(name);
                return Task.CompletedTask;
            });
        }

        var lazy = new Lazy<AsyncDisposableAction?>(() => Create("lazy"));
        var resettable = new ResetableLazy<AsyncDisposableAction?>(() => Create("resettable"));
        _ = lazy.Value;
        _ = resettable.Value;

        // Act. AsyncDisposableAction implements both interfaces, so the earlier names need the class name.
#pragma warning disable CS0618 // The earlier names work until version 5.0.
        await AsyncDisposableExtensions.DisposeSafe(Create("single"));
        await AsyncDisposableExtensions.DisposeSafe(lazy);
        await AsyncDisposableExtensions.DisposeSafe(resettable);
        await AsyncDisposableExtensions.DisposeSafe(new IAsyncDisposable?[] { null, Create("sequence") });
        await AsyncDisposableExtensions.DisposeSafe((IAsyncDisposable?) null);
#pragma warning restore CS0618

        // Assert.
        Assert.Equal(["single", "lazy", "resettable", "sequence"], disposed);
    }

    [Fact]
    public async Task DisposeSafeAsync_FailingResource_DisposesTheNextOne()
    {
        // Arrange.
        bool isDisposed = false;
        var failing = new AsyncDisposableAction(() => throw new InvalidOperationException());
        var next = new AsyncDisposableAction(() =>
        {
            isDisposed = true;
            return Task.CompletedTask;
        });

        // Act.
        await new[] { failing, next }.DisposeSafeAsync();

        // Assert.
        Assert.True(isDisposed);
    }
}
