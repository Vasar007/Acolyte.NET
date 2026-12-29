using System;
using System.Collections.Generic;
using System.Threading;
using Acolyte.Basic.Laziness;
using Acolyte.Tests.Collections.Concurrent;
using Xunit;

namespace Acolyte.Tests.Basic.Laziness;

public sealed class ResetableLazyTests
{
    private const int SampleValue = 42;

    public ResetableLazyTests()
    {
    }

    [Theory]
    [InlineData(LazyThreadSafetyMode.None)]
    [InlineData(LazyThreadSafetyMode.ExecutionAndPublication)]
    [InlineData(LazyThreadSafetyMode.PublicationOnly)]
    public void Value_ConcurrentReaders_ShareOneFactoryResult(LazyThreadSafetyMode mode)
    {
        int calls = 0;
        object? first = null;
        object? second = null;
        ResetableLazy<object> lazy = null!;

        ConcurrentWrite.Run(start =>
        {
            lazy = new ResetableLazy<object>(() =>
            {
                if (Interlocked.Increment(ref calls) == 1) start();
                return new object();
            }, mode);
            first = lazy.Value;
        }, () => second = lazy.Value);

        Assert.Same(first, second);
        Assert.Equal(1, calls);
    }

    [Theory]
    [InlineData(LazyThreadSafetyMode.None)]
    [InlineData(LazyThreadSafetyMode.ExecutionAndPublication)]
    [InlineData(LazyThreadSafetyMode.PublicationOnly)]
    public void Reset_DuringCreation_ReleasesTheFirstResultAndDefersTheNext(LazyThreadSafetyMode mode)
    {
        int calls = 0;
        var disposed = new List<object>();
        object? first = null;
        ResetableLazy<object> lazy = null!;

        ConcurrentWrite.Run(start =>
        {
            lazy = new ResetableLazy<object>(() =>
            {
                if (++calls == 1) start();
                return new object();
            }, mode, null, disposed.Add);
            first = lazy.Value;
        }, () => lazy.Reset());

        Assert.Same(first, Assert.Single(disposed));
        Assert.False(lazy.IsValueCreated);
        Assert.Equal(1, calls);
        Assert.NotSame(first, lazy.Value);
        Assert.Equal(2, calls);
    }

    [Theory]
    [InlineData(LazyThreadSafetyMode.None)]
    [InlineData(LazyThreadSafetyMode.ExecutionAndPublication)]
    public void Value_CachesFactoryFailureUntilReset(LazyThreadSafetyMode mode)
    {
        int calls = 0;
        var lazy = new ResetableLazy<int>(() =>
            ++calls == 1 ? throw new FormatException() : SampleValue, mode);

        var failure = Assert.Throws<FormatException>(() => lazy.Value);
        Assert.Same(failure, Assert.Throws<FormatException>(() => lazy.Value));
        Assert.False(lazy.IsValueCreated);
        Assert.Equal(1, calls);

        lazy.Reset();

        Assert.Equal(SampleValue, lazy.Value);
        Assert.Equal(2, calls);
    }

    [Fact]
    public void Value_RetriesCancellationOnlyOncePerRead()
    {
        const int successfulAttempt = 3;
        int calls = 0;
        var lazy = new ResetableLazy<int>(() =>
            ++calls < successfulAttempt ? throw new OperationCanceledException() : SampleValue);

        Assert.Throws<OperationCanceledException>(() => lazy.Value);
        Assert.Equal(2, calls);
        Assert.False(lazy.IsValueCreated);

        Assert.Equal(SampleValue, lazy.Value);
        Assert.Equal(successfulAttempt, calls);
    }

    [Fact]
    public void Reset_WhenDisposalFails_KeepsTheCreatedValue()
    {
        var lazy = new ResetableLazy<object>(
            () => new object(), LazyThreadSafetyMode.ExecutionAndPublication, null,
            _ => throw new InvalidOperationException()
        );
        object original = lazy.Value;

        Assert.Throws<InvalidOperationException>(lazy.Reset);

        Assert.True(lazy.IsValueCreated);
        Assert.Same(original, lazy.Value);
    }

    [Fact]
    public void Reset_DisposesOnlyTheCreatedValueAndReturnsToTheFactory()
    {
        int calls = 0;
        int? validated = null;
        int? disposed = null;
        var lazy = new ResetableLazy<int>(
            () => ++calls,
            LazyThreadSafetyMode.ExecutionAndPublication,
            value => validated = value,
            value => disposed = value
        );

        lazy.Reset();
        Assert.Null(disposed);
        Assert.Equal(0, calls);
        lazy.Value = SampleValue;
        Assert.Equal(SampleValue, validated);
        Assert.Equal(SampleValue, lazy.Value);
        lazy.Reset();

        Assert.Equal(SampleValue, disposed);
        Assert.False(lazy.IsValueCreated);
        Assert.Equal(1, lazy.Value);
        Assert.Equal(1, lazy.Value);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Reset_DisposesTheOriginalStreamWithDefaultSettings()
    {
        var lazy = new ResetableLazy<System.IO.MemoryStream>(() => new System.IO.MemoryStream());
        using var stream = lazy.Value;
        Assert.True(stream.CanRead);

        lazy.Reset();

        Assert.False(stream.CanRead);
        Assert.False(lazy.IsValueCreated);
    }

    [Fact]
    public void Value_RejectsAnInvalidReplacementBeforeChangingTheValue()
    {
        var lazy = new ResetableLazy<int>(
            () => 1,
            LazyThreadSafetyMode.None,
            value => throw new ArgumentOutOfRangeException(nameof(value))
        );

        Assert.Throws<ArgumentOutOfRangeException>("value", () => lazy.Value = 2);
        Assert.Equal(1, lazy.Value);
    }

    [Fact]
    public void Constructor_IdentifiesTheMissingDisposalAction()
    {
        Assert.Throws<ArgumentNullException>(
            "disposeAction",
            () => new ResetableLazy<int>(() => 1, LazyThreadSafetyMode.None, null, null!)
        );
    }

    [Fact]
    public void PublicationOnly_RetriesAfterFactoryFailureOnEachReset()
    {
        int calls = 0;
        var lazy = new ResetableLazy<int>(
            () => ++calls % 2 == 0 ? calls : throw new InvalidOperationException(),
            LazyThreadSafetyMode.PublicationOnly
        );

        Assert.Throws<InvalidOperationException>(() => lazy.Value);
        Assert.Equal(2, lazy.Value);
        lazy.Reset();
        Assert.Throws<InvalidOperationException>(() => lazy.Value);
        Assert.Equal(4, lazy.Value);
    }

    [Fact]
    public void Constructor_IdentifiesTheMissingFactory()
    {
        Assert.Throws<ArgumentNullException>("valueFactory", () => new ResetableLazy<int>(null!));
    }

    [Theory]
    [InlineData(LazyThreadSafetyMode.None)]
    [InlineData(LazyThreadSafetyMode.ExecutionAndPublication)]
    [InlineData(LazyThreadSafetyMode.PublicationOnly)]
    public void Reset_InsideFactory_ThrowsAndKeepsActiveLazyValue(LazyThreadSafetyMode mode)
    {
        var disposed = new List<object>();
        ResetableLazy<object> lazy = null!;
        lazy = new ResetableLazy<object>(() =>
        {
            lazy.Reset();
            return new object();
        }, mode, null, disposed.Add);

        Assert.Throws<InvalidOperationException>(() => lazy.Value);
        Assert.False(lazy.IsValueCreated);
        Assert.Empty(disposed);

        ResetableLazy<object> guarded = null!;
        guarded = new ResetableLazy<object>(() =>
        {
            Assert.Throws<InvalidOperationException>(guarded.Reset);
            return new object();
        }, mode, null, disposed.Add);

        object created = guarded.Value;
        Assert.True(guarded.IsValueCreated);
        Assert.Empty(disposed);

        guarded.Reset();

        Assert.Same(created, Assert.Single(disposed));
        Assert.False(guarded.IsValueCreated);
    }

    [Theory]
    [InlineData(LazyThreadSafetyMode.None)]
    [InlineData(LazyThreadSafetyMode.ExecutionAndPublication)]
    [InlineData(LazyThreadSafetyMode.PublicationOnly)]
    public void Value_SetInsideFactory_ThrowsBeforeValidationAndKeepsActiveLazyValue(
        LazyThreadSafetyMode mode)
    {
        int validations = 0;
        var disposed = new List<object>();
        ResetableLazy<object> lazy = null!;
        lazy = new ResetableLazy<object>(() =>
        {
            lazy.Value = new object();
            return new object();
        }, mode, _ => ++validations, disposed.Add);

        Assert.Throws<InvalidOperationException>(() => lazy.Value);
        Assert.Equal(0, validations);
        Assert.False(lazy.IsValueCreated);
        Assert.Empty(disposed);

        ResetableLazy<object> guarded = null!;
        guarded = new ResetableLazy<object>(() =>
        {
            Assert.Throws<InvalidOperationException>(() => guarded.Value = new object());
            return new object();
        }, mode, _ => ++validations, disposed.Add);

        object created = guarded.Value;
        Assert.Equal(0, validations);
        Assert.True(guarded.IsValueCreated);

        guarded.Reset();

        Assert.Same(created, Assert.Single(disposed));
        Assert.False(guarded.IsValueCreated);
    }

    [Theory]
    [InlineData(LazyThreadSafetyMode.None)]
    [InlineData(LazyThreadSafetyMode.ExecutionAndPublication)]
    [InlineData(LazyThreadSafetyMode.PublicationOnly)]
    public void IsValueCreated_SetFalseInsideFactory_ThrowsAndKeepsActiveLazyValue(
        LazyThreadSafetyMode mode)
    {
        var disposed = new List<object>();
        ResetableLazy<object> lazy = null!;
        lazy = new ResetableLazy<object>(() =>
        {
            lazy.IsValueCreated = false;
            return new object();
        }, mode, null, disposed.Add);

        Assert.Throws<InvalidOperationException>(() => lazy.IsValueCreated = true);
        Assert.False(lazy.IsValueCreated);
        Assert.Empty(disposed);

        ResetableLazy<object> guarded = null!;
        guarded = new ResetableLazy<object>(() =>
        {
            Assert.Throws<InvalidOperationException>(() => guarded.IsValueCreated = false);
            return new object();
        }, mode, null, disposed.Add);

        object created = guarded.Value;
        Assert.True(guarded.IsValueCreated);

        guarded.Reset();

        Assert.Same(created, Assert.Single(disposed));
        Assert.False(guarded.IsValueCreated);
    }

    [Theory]
    [InlineData(null, 2)]
    [InlineData(typeof(FormatException), 2)]
    [InlineData(typeof(OperationCanceledException), 3)]
    [InlineData(typeof(ThreadInterruptedException), 3)]
    public void PublicationOnly_AfterNestedRead_StillRejectsChangesInsideFactory(
        Type? nestedFailure, int expectedCalls)
    {
        int calls = 0;
        int validations = 0;
        var disposed = new List<object>();
        ResetableLazy<object> lazy = null!;
        lazy = new ResetableLazy<object>(() =>
        {
            if (++calls == 1)
            {
                Exception? failure = Record.Exception(() => lazy.Value);
                Assert.Equal(nestedFailure, failure?.GetType());
                Assert.Throws<InvalidOperationException>(lazy.Reset);
                Assert.Throws<InvalidOperationException>(() => lazy.Value = new object());
                Assert.Throws<InvalidOperationException>(() => lazy.IsValueCreated = false);
            }
            else if (nestedFailure is not null)
            {
                throw (Exception) Activator.CreateInstance(nestedFailure)!;
            }

            return new object();
        }, LazyThreadSafetyMode.PublicationOnly, _ => ++validations, disposed.Add);

        object created = lazy.Value;
        Assert.Equal(expectedCalls, calls);
        Assert.Equal(0, validations);
        Assert.True(lazy.IsValueCreated);
        Assert.Empty(disposed);

        lazy.Reset();

        Assert.Same(created, Assert.Single(disposed));
    }

    [Theory]
    [InlineData(LazyThreadSafetyMode.None)]
    [InlineData(LazyThreadSafetyMode.ExecutionAndPublication)]
    [InlineData(LazyThreadSafetyMode.PublicationOnly)]
    public void Value_SetDuringCreation_ReplacesTheFirstResultAfterwards(LazyThreadSafetyMode mode)
    {
        var original = new object();
        var replacement = new object();
        object? first = null;
        ResetableLazy<object> lazy = null!;

        ConcurrentWrite.Run(start =>
        {
            lazy = new ResetableLazy<object>(() =>
            {
                start();
                return original;
            }, mode);
            first = lazy.Value;
        }, () => lazy.Value = replacement);

        Assert.Same(original, first);
        Assert.Same(replacement, lazy.Value);
    }

    [Theory]
    [InlineData(LazyThreadSafetyMode.None)]
    [InlineData(LazyThreadSafetyMode.ExecutionAndPublication)]
    [InlineData(LazyThreadSafetyMode.PublicationOnly)]
    public void IsValueCreated_SetFalseDuringCreation_ReleasesTheFirstResultAndDefersTheNext(
        LazyThreadSafetyMode mode)
    {
        int calls = 0;
        var disposed = new List<object>();
        object? first = null;
        ResetableLazy<object> lazy = null!;

        ConcurrentWrite.Run(start =>
        {
            lazy = new ResetableLazy<object>(() =>
            {
                if (++calls == 1) start();
                return new object();
            }, mode, null, disposed.Add);
            first = lazy.Value;
        }, () => lazy.IsValueCreated = false);

        Assert.Same(first, Assert.Single(disposed));
        Assert.False(lazy.IsValueCreated);
        Assert.Equal(1, calls);
        Assert.NotSame(first, lazy.Value);
        Assert.Equal(2, calls);
    }
}
