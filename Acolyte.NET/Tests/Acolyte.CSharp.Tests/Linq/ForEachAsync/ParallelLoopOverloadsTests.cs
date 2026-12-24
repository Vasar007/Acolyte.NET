using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Acolyte.Common;
using Acolyte.Linq;
using Xunit;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// Runs the same cases for each public overload of the parallel loops.
/// </summary>
public sealed class ParallelLoopOverloadsTests
{
    private const int FirstItem = 10;
    private const int ItemCount = 5;
    private const int FailedIndex = 2;
    private static readonly TimeSpan ShortWait = TimeSpan.FromMilliseconds(20);
    private static readonly TimeSpan LongWait = TimeSpan.FromSeconds(10);

    private static readonly string[] AllOverloads =
        new[] { typeof(EnumerableExtensions), typeof(AsyncEnumerableExtensions) }
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Where(method => method.Name.Contains("ParallelForEach"))
            .Select(method => $"{method.DeclaringType!.FullName}|{method}")
            .ToArray();

    public static TheoryData<string> Overloads { get; } = new(AllOverloads);

    public static TheoryData<string> ThrowingOverloads { get; } = new(
        AllOverloads.Where(overload => !overload.Contains("Safe"))
    );

    public static TheoryData<string> AsyncOverloads { get; } = new(
        AllOverloads.Where(overload => overload.StartsWith(typeof(AsyncEnumerableExtensions).FullName!, StringComparison.Ordinal))
    );

    public static TheoryData<string> SafeOverloads { get; } = new(
        AllOverloads.Where(overload => overload.Contains("Safe"))
    );

    public ParallelLoopOverloadsTests()
    {
    }

    [Fact]
    public void Overloads_PublicSurface_AreAllCovered()
    {
        Assert.Equal(40, Overloads.Count);
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    public async Task Overload_AllItemsSucceed_VisitsEachItemOnceAndKeepsTheOrder(string overload)
    {
        using var cancellation = new CancellationTokenSource();
        var loop = new Loop(overload, failedIndex: null);

        object? result = await loop.RunAsync(cancellation.Token);

        Assert.Equal(Enumerable.Range(0, ItemCount), loop.Calls.Select(call => call.Item - FirstItem).Order());
        Assert.All(loop.Calls, call => Assert.Equal(call.Item - FirstItem, call.Index ?? call.Item - FirstItem));
        Assert.All(loop.Calls, call => Assert.Equal(cancellation.Token, call.Token ?? cancellation.Token));
        string[] expected = Enumerable.Range(FirstItem, ItemCount).Select(item => $"r{item}").ToArray();
        if (result is string[] values) Assert.Equal(expected, values);
        if (result is Result<string, Exception>[] outcomes) Assert.Equal(expected, outcomes.Select(outcome => outcome.Ok!));
        if (result is Result<NoneResult, Exception>[] empty) Assert.Equal(ItemCount, empty.Count(outcome => outcome.IsSuccess));
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    public async Task Overload_OneItemFails_ReportsItAfterAllItemsRan(string overload)
    {
        var loop = new Loop(overload, FailedIndex);

        if (!loop.IsSafe)
        {
            await Assert.ThrowsAsync<FormatException>(() => loop.RunAsync(CancellationToken.None));
            Assert.Equal(ItemCount, loop.Calls.Count);
            return;
        }

        object? result = await loop.RunAsync(CancellationToken.None);

        Assert.Equal(ItemCount, loop.Calls.Count);
        var errors = result switch
        {
            Result<string, Exception>[] outcomes => outcomes.Select(outcome => outcome.IsSuccess ? null : outcome.Error),
            Result<NoneResult, Exception>[] outcomes => outcomes.Select(outcome => outcome.IsSuccess ? null : outcome.Error),
            _ => throw new InvalidOperationException($"Unexpected result {result}.")
        };
        Assert.Collection(
            errors, Assert.Null, Assert.Null, error => Assert.IsType<FormatException>(error), Assert.Null, Assert.Null
        );
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    public async Task Overload_CanceledToken_RunsNoCallback(string overload)
    {
        var loop = new Loop(overload, failedIndex: null);
        var token = new CancellationToken(canceled: true);

        object? result = null;
        var exception = await Record.ExceptionAsync(async () => result = await loop.RunAsync(token));

        Assert.Empty(loop.Calls);
        if (!loop.IsSafe) Assert.Equal(0, loop.Reads);
        if (exception is null)
        {
            // A safe loop over a synchronous source reports the cancellation for each item.
            Assert.True(loop.IsSafe);
            var outcomes = Assert.IsAssignableFrom<Array>(result);
            Assert.Equal(ItemCount, outcomes.Length);
        }
        else
        {
            Assert.IsAssignableFrom<OperationCanceledException>(exception);
        }
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    public async Task Overload_SourceFails_ReportsItAfterTheRunningCallbacks(string overload)
    {
        // Arrange. The callback of the first item runs until the test releases it.
        var release = new TaskCompletionSource();
        var loop = new Loop(overload, failedIndex: null) { SourceFailure = new FormatException(), Release = release.Task };

        // Act.
        var task = loop.RunAsync(CancellationToken.None);
        bool endedEarly;
        try
        {
            await loop.FirstCall.WaitAsync(LongWait);
            await Task.Delay(ShortWait);
            endedEarly = task.IsCompleted;
        }
        finally
        {
            release.SetResult();
        }

        // Assert.
        Assert.False(endedEarly);
        var error = await Assert.ThrowsAsync<FormatException>(() => task);
        Assert.Same(loop.SourceFailure, error);
        Assert.Equal(ItemCount, loop.Calls.Count);
        Assert.True(loop.IsSourceDisposed);
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    public async Task Overload_SourceAndCallbackFail_ReportsTheSourceFirst(string overload)
    {
        var loop = new Loop(overload, FailedIndex) { SourceFailure = new InvalidOperationException("source") };

        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => loop.RunAsync(CancellationToken.None));

        Assert.Same(loop.SourceFailure, error);
        Assert.Equal(ItemCount, loop.Calls.Count);
    }

    [Theory]
    [MemberData(nameof(SafeOverloads))]
    public async Task SafeOverload_CallbackFailsAndSourceIsCanceled_EndsAsCanceled(string overload)
    {
        var loop = new Loop(overload, FailedIndex) { SourceFailure = new OperationCanceledException("source") };

        var error = await Assert.ThrowsAsync<OperationCanceledException>(() => loop.RunAsync(CancellationToken.None));

        Assert.Same(loop.SourceFailure, error);
        Assert.Equal(ItemCount, loop.Calls.Count);
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    public async Task Overload_TokenIsCanceledDuringTheRead_StopsUnlessEachItemNeedsAResult(string overload)
    {
        // Arrange. The source itself ignores the token.
        using var cancellation = new CancellationTokenSource();
        var loop = new Loop(overload, failedIndex: null)
        {
            Count = 100,
            OnRead = index =>
            {
                if (index == 1) cancellation.Cancel();
            }
        };

        // Act.
        object? result = null;
        var error = await Record.ExceptionAsync(async () => result = await loop.RunAsync(cancellation.Token));

        // Assert.
        Assert.True(loop.IsSourceDisposed);
        if (loop.IsSafe)
        {
            Assert.Equal(loop.Count, Assert.IsAssignableFrom<Array>(result).Length);
            Assert.Equal(loop.Count, loop.Reads);
            return;
        }

        Assert.Equal(cancellation.Token, Assert.IsAssignableFrom<OperationCanceledException>(error).CancellationToken);
        Assert.Equal(2, loop.Reads);
    }

    [Theory]
    [MemberData(nameof(ThrowingOverloads))]
    public async Task Overload_CallbackFailsAndTokenIsCanceled_ReportsTheFailure(string overload)
    {
        // Arrange. The failing callback runs before the cancellation.
        using var cancellation = new CancellationTokenSource();
        var loop = new Loop(overload, failedIndex: 0);
        loop.OnRead = index =>
        {
            if (index != 1) return;
            Assert.True(loop.FirstCall.Wait(LongWait));
            cancellation.Cancel();
        };

        // Act & Assert.
        await Assert.ThrowsAsync<FormatException>(() => loop.RunAsync(cancellation.Token));
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    public void Overload_NullArgument_IsRejectedBeforeTheLoop(string overload)
    {
        Assert.Throws<ArgumentNullException>("source", () => Loop.InvokeWithNull(overload, argumentIndex: 0));
        string callback = overload.Contains("Await") ? "function" : "action";
        Assert.Throws<ArgumentNullException>(callback, () => Loop.InvokeWithNull(overload, argumentIndex: 1));
    }

    [Theory]
    [MemberData(nameof(AsyncOverloads))]
    public async Task Overload_TokenIsCanceledDuringAPendingRead_CancelsTheRead(string overload)
    {
        // Arrange. Only the loop can pass its token to this source.
        using var cancellation = new CancellationTokenSource();
        var loop = new Loop(overload, failedIndex: null) { IsPending = true };

        // Act.
        var task = loop.RunAsync(cancellation.Token);
        cancellation.Cancel();

        // Assert.
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task.WaitAsync(LongWait));
        Assert.Empty(loop.Calls);
    }

    [Fact]
    public async Task ParallelForEachAsync_SourceCannotStart_FailsTheReturnedTask()
    {
        var task = new BrokenSource().ParallelForEachAsync(_ => { });
        var safeTask = new BrokenSource().SafeParallelForEachAsync(_ => { });

        await Assert.ThrowsAsync<NotSupportedException>(() => task);
        await Assert.ThrowsAsync<NotSupportedException>(() => safeTask);
    }

    [Fact]
    public async Task ParallelForEachAsync_SourceAndCallbacksFail_KeepsAllFailuresInTheTask()
    {
        static IEnumerable<string> GetItems()
        {
            yield return "1";
            yield return "2";
            throw new FormatException("source");
        }

        var task = GetItems().ParallelForEachAsync(item => throw new FormatException(item));

        await Assert.ThrowsAsync<FormatException>(() => task);

        string[] messages = task.Exception!.InnerExceptions.Select(error => error.Message).ToArray();
        Assert.Equal("source", messages[0]);
        Assert.Equal(["1", "2"], messages[1..].Order());
    }

    [Fact]
    public async Task ParallelForEachAsync_TwoCallbacksFail_KeepsBothFailuresInTheTask()
    {
        var task = new[] { 1, 2 }.ParallelForEachAsync(item => throw new FormatException(item.ToString()));

        await Assert.ThrowsAsync<FormatException>(() => task);

        Assert.Equal(["1", "2"], task.Exception!.InnerExceptions.Select(error => error.Message).Order());
    }

    [Theory]
    [MemberData(nameof(Overloads))]
    public async Task Overload_EmptySource_Completes(string overload)
    {
        var loop = new Loop(overload, failedIndex: null) { Count = 0 };

        object? result = await loop.RunAsync(CancellationToken.None);

        Assert.Empty(loop.Calls);
        Assert.True(result is null or Array { Length: 0 });
    }

    private sealed class BrokenSource : IEnumerable<int>
    {
        public IEnumerator<int> GetEnumerator() => throw new NotSupportedException();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    private sealed record Call(int Item, int? Index, CancellationToken? Token);

    private sealed class Loop
    {
        private readonly MethodInfo _method;
        private readonly int? _failedIndex;
        private readonly TaskCompletionSource _firstCall = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public ConcurrentQueue<Call> Calls { get; } = new();

        public int Count { get; init; } = ItemCount;

        public Exception? SourceFailure { get; init; }

        public Task Release { get; init; } = Task.CompletedTask;

        public Action<int>? OnRead { get; set; }

        public bool IsPending { get; init; }

        public int Reads { get; private set; }

        public bool IsSourceDisposed { get; private set; }

        public Task FirstCall => _firstCall.Task;

        public bool IsSafe => _method.Name.StartsWith("Safe", StringComparison.Ordinal);

        public Loop(string overload, int? failedIndex)
        {
            _method = FindMethod(overload);
            _failedIndex = failedIndex;
        }

        public static void InvokeWithNull(string overload, int argumentIndex)
        {
            var loop = new Loop(overload, failedIndex: null);
            var parameters = loop._method.GetParameters();
            object?[] arguments =
            [
                loop.CreateSource(parameters[0].ParameterType, CancellationToken.None),
                loop.CreateCallback(parameters[1].ParameterType),
                CancellationToken.None
            ];
            arguments[argumentIndex] = null;
            loop._method.Invoke(null, BindingFlags.DoNotWrapExceptions, null, arguments, null);
        }

        public async Task<object?> RunAsync(CancellationToken token)
        {
            var parameters = _method.GetParameters();
            object source = CreateSource(parameters[0].ParameterType, token);
            var task = (Task) _method.Invoke(null, [source, CreateCallback(parameters[1].ParameterType), token])!;
            await task;
            return _method.ReturnType == typeof(Task)
                ? null
                : _method.ReturnType.GetProperty(nameof(Task<int>.Result))!.GetValue(task);
        }

        private static MethodInfo FindMethod(string overload)
        {
            string[] parts = overload.Split('|');
            var method = typeof(EnumerableExtensions).Assembly.GetType(parts[0], throwOnError: true)!
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Single(candidate => candidate.ToString() == parts[1]);
            var arguments = new[] { typeof(int), typeof(string) };
            return method.MakeGenericMethod(arguments[..method.GetGenericArguments().Length]);
        }

        private object CreateSource(Type type, CancellationToken token)
        {
            if (type == typeof(IEnumerable<int>)) return GetItems();

            if (IsPending) return WaitForeverAsync();

            return OnRead is null ? GetItemsAsync(token) : GetItemsWithoutTokenAsync();
        }

        private Delegate CreateCallback(Type type)
        {
            // The type of the callback decides which arguments the loop passes.
            Delegate[] callbacks =
            [
                new Action<int>(item => Visit(item, null, null)),
                new Action<int, int>((item, index) => Visit(item, index, null)),
                new Func<int, Task>(item => VisitAsync(item, null, null)),
                new Func<int, int, Task>((item, index) => VisitAsync(item, index, null)),
                new Func<int, CancellationToken, Task>((item, token) => VisitAsync(item, null, token)),
                new Func<int, int, CancellationToken, Task>((item, index, token) => VisitAsync(item, index, token)),
                new Func<int, Task<string>>(item => VisitAsync(item, null, null)),
                new Func<int, int, Task<string>>((item, index) => VisitAsync(item, index, null)),
                new Func<int, CancellationToken, Task<string>>((item, token) => VisitAsync(item, null, token)),
                new Func<int, int, CancellationToken, Task<string>>((item, index, token) => VisitAsync(item, index, token)),
            ];
            return callbacks.Single(callback => callback.GetType() == type);
        }

        private string Visit(int item, int? index, CancellationToken? token)
        {
            Calls.Enqueue(new Call(item, index, token));
            _firstCall.TrySetResult();
            if (item == FirstItem) Assert.True(Release.Wait(LongWait));
            return item - FirstItem == _failedIndex ? throw new FormatException() : $"r{item}";
        }

        private async Task<string> VisitAsync(int item, int? index, CancellationToken? token)
        {
            await Task.Yield();
            return Visit(item, index, token);
        }

        private IEnumerable<int> GetItems()
        {
            try
            {
                for (int index = 0; index < Count; ++index)
                {
                    ++Reads;
                    OnRead?.Invoke(index);
                    yield return FirstItem + index;
                }

                if (SourceFailure is not null) throw SourceFailure;
            }
            finally
            {
                IsSourceDisposed = true;
            }
        }

        private static async IAsyncEnumerable<int> WaitForeverAsync([EnumeratorCancellation] CancellationToken token = default)
        {
            await Task.Delay(Timeout.Infinite, token);
            yield break;
        }

        private async IAsyncEnumerable<int> GetItemsWithoutTokenAsync()
        {
            await foreach (int item in GetItemsAsync(CancellationToken.None))
            {
                yield return item;
            }
        }

        private async IAsyncEnumerable<int> GetItemsAsync([EnumeratorCancellation] CancellationToken token)
        {
            await Task.Yield();
            foreach (int item in GetItems())
            {
                token.ThrowIfCancellationRequested();
                yield return item;
            }
        }
    }
}
