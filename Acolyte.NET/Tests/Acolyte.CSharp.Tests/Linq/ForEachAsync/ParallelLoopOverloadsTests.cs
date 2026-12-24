using System;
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

    public static TheoryData<string> Overloads { get; } = new(
        new[] { typeof(EnumerableExtensions), typeof(AsyncEnumerableExtensions) }
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static))
            .Where(method => method.Name.Contains("ParallelForEach"))
            .Select(method => $"{method.DeclaringType!.FullName}|{method}")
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
    public async Task Overload_EmptySource_Completes(string overload)
    {
        var loop = new Loop(overload, failedIndex: null) { Count = 0 };

        object? result = await loop.RunAsync(CancellationToken.None);

        Assert.Empty(loop.Calls);
        Assert.True(result is null or Array { Length: 0 });
    }

    private sealed record Call(int Item, int? Index, CancellationToken? Token);

    private sealed class Loop
    {
        private readonly MethodInfo _method;
        private readonly int? _failedIndex;

        public ConcurrentQueue<Call> Calls { get; } = new();

        public int Count { get; init; } = ItemCount;

        public bool IsSafe => _method.Name.StartsWith("Safe", StringComparison.Ordinal);

        public Loop(string overload, int? failedIndex)
        {
            string[] parts = overload.Split('|');
            var method = typeof(EnumerableExtensions).Assembly.GetType(parts[0], throwOnError: true)!
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Single(candidate => candidate.ToString() == parts[1]);
            var arguments = new[] { typeof(int), typeof(string) };
            _method = method.MakeGenericMethod(arguments[..method.GetGenericArguments().Length]);
            _failedIndex = failedIndex;
        }

        public async Task<object?> RunAsync(CancellationToken token)
        {
            var parameters = _method.GetParameters();
            object source = parameters[0].ParameterType == typeof(IEnumerable<int>)
                ? Enumerable.Range(FirstItem, Count)
                : GetItemsAsync(Count);
            var task = (Task) _method.Invoke(null, [source, CreateCallback(parameters[1].ParameterType), token])!;
            await task;
            return _method.ReturnType == typeof(Task)
                ? null
                : _method.ReturnType.GetProperty(nameof(Task<int>.Result))!.GetValue(task);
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
            return item - FirstItem == _failedIndex ? throw new FormatException() : $"r{item}";
        }

        private async Task<string> VisitAsync(int item, int? index, CancellationToken? token)
        {
            await Task.Yield();
            return Visit(item, index, token);
        }

        private static async IAsyncEnumerable<int> GetItemsAsync(
            int count, [EnumeratorCancellation] CancellationToken token = default)
        {
            for (int index = 0; index < count; ++index)
            {
                await Task.Yield();
                token.ThrowIfCancellationRequested();
                yield return FirstItem + index;
            }
        }
    }
}
