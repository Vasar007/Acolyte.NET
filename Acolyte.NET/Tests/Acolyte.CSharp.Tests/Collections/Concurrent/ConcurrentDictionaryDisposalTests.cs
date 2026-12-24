using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Acolyte.Basic.Disposal;
using Acolyte.Collections.Concurrent;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent;

public sealed class ConcurrentDictionaryDisposalTests
{
    private const string Key = "key";

    public ConcurrentDictionaryDisposalTests()
    {
    }

    [Fact]
    public void DisposeAndClearSafe_StableDictionary_DisposesEveryValueOnce()
    {
        // Arrange.
        var calls = new List<int>();
        var dictionary = new ConcurrentDictionary<int, DisposableAction>();
        for (int i = 0; i < 3; ++i)
        {
            int index = i;
            dictionary[i] = new DisposableAction(() => calls.Add(index));
        }

        dictionary[3] = new DisposableAction(() => throw new FormatException());

        // Act.
        dictionary.DisposeAndClearSafe();

        // Assert.
        Assert.Empty(dictionary);
        calls.Sort();
        Assert.Equal(new[] { 0, 1, 2 }, calls);
    }

    [Fact]
    public void DisposeAndClearSafe_ValueReplacedBeforeTheRemoval_DisposesTheRemovedValue()
    {
        // Arrange.
        int firstCalls = 0;
        int secondCalls = 0;
        using var first = new DisposableAction(() => ++firstCalls);
        using var second = new DisposableAction(() => ++secondCalls);
        var comparer = new CallbackComparer();
        var dictionary = new ConcurrentDictionary<string, DisposableAction>(comparer) { [Key] = first };
        comparer.OnNextCall = () => dictionary[Key] = second;

        // Act. The removal is the first step that hashes the key.
        dictionary.DisposeAndClearSafe();

        // Assert.
        Assert.Empty(dictionary);
        Assert.Equal(0, firstCalls);
        Assert.Equal(1, secondCalls);
    }

    [Fact]
    public void DisposeAndClearSafe_ValueRemovedByAnotherOwner_LeavesItsDisposalToTheOwner()
    {
        // Arrange.
        int calls = 0;
        using var value = new DisposableAction(() => ++calls);
        var comparer = new CallbackComparer();
        var dictionary = new ConcurrentDictionary<string, DisposableAction>(comparer) { [Key] = value };
        comparer.OnNextCall = () => Assert.True(dictionary.TryRemove(Key, out _));

        // Act.
        dictionary.DisposeAndClearSafe();

        // Assert.
        Assert.Equal(0, calls);
    }

    [Fact]
    public void DisposeAndClearSafe_StructureRemovedByAnotherOwner_DisposesNoDefaultValue()
    {
        // Arrange.
        var calls = new List<int>();
        var comparer = new CallbackComparer();
        var dictionary = new ConcurrentDictionary<string, Handle>(comparer) { [Key] = new Handle(7, calls) };
        Handle.Undefined = 0;
        comparer.OnNextCall = () => Assert.True(dictionary.TryRemove(Key, out _));

        // Act.
        dictionary.DisposeAndClearSafe();

        // Assert.
        Assert.Empty(calls);
        Assert.Equal(0, Handle.Undefined);
    }

    private readonly struct Handle : IDisposable
    {
        private readonly int _id;
        private readonly List<int>? _calls;

        public static int Undefined { get; set; }

        public Handle(int id, List<int>? calls)
        {
            _id = id;
            _calls = calls;
        }

        public void Dispose()
        {
            if (_calls is null) ++Undefined;
            _calls?.Add(_id);
        }
    }

    private sealed class CallbackComparer : IEqualityComparer<string>
    {
        public Action? OnNextCall { get; set; }

        public bool Equals(string? x, string? y)
        {
            return x == y;
        }

        public int GetHashCode(string obj)
        {
            Action? callback = OnNextCall;
            OnNextCall = null;
            callback?.Invoke();
            return obj.Length;
        }
    }
}
