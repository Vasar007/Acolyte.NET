using System;
using System.Collections.Concurrent;
using Acolyte.Collections.Concurrent;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent;

public sealed class ConcurrentDictionaryLookupTests
{
    private const string Key = "key";
    private const string Value = "value";
    private readonly ConcurrentDictionary<string, string?> _dictionary = new();

    public ConcurrentDictionaryLookupTests()
    {
    }

    [Fact]
    public void IsAddedNotGotten_MissingThenExistingKey_CallsTheFactoryOneTime()
    {
        int calls = 0;
        string Create(string key)
        {
            ++calls;
            return key + Value;
        }

        Assert.True(_dictionary.IsAddedNotGotten(Key, Create, out string? added));
        Assert.False(_dictionary.IsAddedNotGotten(Key, Create, out string? existing));

        Assert.Equal(Key + Value, added);
        Assert.Same(added, existing);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void IsAddedNotGotten_NullFromTheFactory_FollowsTheOption()
    {
        Assert.Throws<NotSupportedException>(
            () => _dictionary.IsAddedNotGotten(Key, _ => null, allowNullValues: false, out _)
        );
        Assert.Empty(_dictionary);

        Assert.True(_dictionary.IsAddedNotGotten(Key, _ => null, allowNullValues: true, out string? value));
        Assert.Null(value);
        Assert.True(_dictionary.ContainsKey(Key));
    }

    [Fact]
    public void IsAddedNotGotten_ExistingNullValue_IsNotAdded()
    {
        _dictionary[Key] = null;

        Assert.False(_dictionary.IsAddedNotGotten(Key, _ => Value, out string? value));
        Assert.Null(value);
    }

    [Fact]
    public void IsAddedNotGotten_AnotherWriterStoresTheSharedValue_HasOneOwner()
    {
        bool isAdded = _dictionary.IsAddedNotGotten(
            Key,
            key =>
            {
                Assert.True(_dictionary.TryAdd(key, Value));
                return Value;
            },
            out string? value
        );

        Assert.False(isAdded);
        Assert.Same(Value, value);
    }

    [Fact]
    public void GetOrAdd_NullFactoryAndExistingKey_IsRejected()
    {
        _dictionary[Key] = Value;

        Assert.Throws<ArgumentNullException>(
            "valueFactory",
            () => ConcurrentDictionaryExtensions.GetOrAdd(_dictionary, Key, 1, (Func<string, int, string?>) null!)
        );
        Assert.Throws<ArgumentNullException>(
            "valueFactory", () => _dictionary.GetOrAdd(Key, 1, 2, (Func<string, int, int, string?>) null!)
        );
    }

    [Fact]
    public void IsAddedNotGotten_AnotherWriterIsFaster_ReturnsTheStoredValue()
    {
        const string winner = "winner";

        bool isAdded = _dictionary.IsAddedNotGotten(
            Key,
            key =>
            {
                Assert.True(_dictionary.TryAdd(key, winner));
                return Value;
            },
            out string? value
        );

        Assert.False(isAdded);
        Assert.Same(winner, value);
    }

    [Fact]
    public void GetOrAdd_ExistingKey_DoesNotCallTheFactory()
    {
        _dictionary[Key] = Value;

        Assert.Equal(Value, ConcurrentDictionaryExtensions.GetOrAdd(_dictionary, Key, 1, Fail));
        Assert.Equal(Value, _dictionary.GetOrAdd(Key, 1, 2, (key, arg1, _) => Fail(key, arg1)));

        static string? Fail(string key, int arg) => throw new InvalidOperationException($"{key}{arg}");
    }

    [Fact]
    public void GetOrAdd_Arguments_ReachTheFactoryOnlyForAMissingKey()
    {
        Assert.Equal("key1", ConcurrentDictionaryExtensions.GetOrAdd(_dictionary, Key, 1, (key, arg) => $"{key}{arg}"));
        Assert.Equal("key1", ConcurrentDictionaryExtensions.GetOrAdd(_dictionary, Key, 2, (key, arg) => $"{key}{arg}"));
        Assert.Equal("new23", _dictionary.GetOrAdd("new", 2, 3, (key, arg1, arg2) => $"{key}{arg1}{arg2}"));
        Assert.Equal("new23", _dictionary.GetOrAdd("new", 4, 5, (key, arg1, arg2) => $"{key}{arg1}{arg2}"));
    }

}
