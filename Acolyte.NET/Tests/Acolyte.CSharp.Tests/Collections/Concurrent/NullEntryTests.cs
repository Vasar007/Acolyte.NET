using System;
using System.Collections;
using System.Collections.Generic;
using Acolyte.Collections.Concurrent;
using Acolyte.Tests.Helpers.Stubs.Expiration;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent;

public sealed class NullEntryTests
{
    private const int Key = 1;
    private const int Other = 2;
    private static readonly TimeSpan Lifetime = TimeSpan.FromHours(1);

    private readonly ExpirationFixture _fixture = new(Lifetime, TimeSpan.FromDays(1));

    public NullEntryTests()
    {
    }

    [Fact]
    public void TryAdd_NullValue_DoesNotBreakAnotherKey()
    {
        var dictionary = _fixture.Dictionary;
        var valid = new Entry(_fixture.Now, Key);
        dictionary[Key] = valid;

        Assert.Throws<ArgumentNullException>("value", () => dictionary.TryAdd(Other, null!));

        Assert.False(dictionary.ContainsKey(Other));
        Assert.Same(valid, dictionary[Key]);
    }

    [Fact]
    public void Constructor_RejectsNullInInitialContents()
    {
        var items = new[] { KeyValuePair.Create(Key, (Entry) null!) };
        var comparer = EqualityComparer<int>.Default;

        Assert.Throws<ArgumentException>("collection", () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, items));
        Assert.Throws<ArgumentException>("collection", () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, items, comparer));
        Assert.Throws<ArgumentException>("collection", () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, 1, items, comparer));
    }

    [Fact]
    public void InterfaceWrites_CannotInsertNull()
    {
        var dictionary = _fixture.Dictionary;
        IDictionary untyped = dictionary;
        IDictionary<int, Entry> typed = dictionary;
        ICollection<KeyValuePair<int, Entry>> pairs = dictionary;

        Assert.Throws<ArgumentNullException>("value", () => untyped[Key] = null);
        Assert.Throws<ArgumentNullException>("value", () => untyped.Add(Key, null));
        Assert.Throws<ArgumentNullException>("value", () => typed[Key] = null!);
        Assert.Throws<ArgumentNullException>("value", () => typed.Add(Key, null!));
        Assert.Throws<ArgumentException>("item", () => pairs.Add(new KeyValuePair<int, Entry>(Key, null!)));

        Assert.Empty(dictionary);
    }

    [Fact]
    public void GetOrAdd_RejectsNullFactoryResultsAndSkipsTheFactoryOnHit()
    {
        var dictionary = _fixture.Dictionary;
        Assert.Throws<ArgumentNullException>("value", () => dictionary.GetOrAdd(Key, (Entry) null!));
        Assert.Throws<InvalidOperationException>(() => dictionary.GetOrAdd(Key, _ => null!));
        Assert.Throws<InvalidOperationException>(() => dictionary.GetOrAdd(Key, (_, _) => null!, Other));

        var valid = new Entry(_fixture.Now, Key);
        Assert.Same(valid, dictionary.GetOrAdd(Key, (_, item) => item, valid));
        Assert.Same(valid, dictionary.GetOrAdd(Key, _ => null!));
        Assert.Same(valid, dictionary.GetOrAdd(Key, (_, _) => null!, Other));
    }

    [Fact]
    public void DirectValues_RejectNullEvenWhenNoWriteIsNeeded()
    {
        var dictionary = _fixture.Dictionary;
        var valid = new Entry(_fixture.Now, Key);
        dictionary[Key] = valid;

        Assert.Throws<ArgumentNullException>("value", () => dictionary.GetOrAdd(Key, (Entry) null!));
        Assert.Throws<ArgumentNullException>("value", () => dictionary.TryAdd(Key, null!));
        Assert.Throws<ArgumentNullException>("addValue", () => dictionary.AddOrUpdate(Key, (Entry) null!, (_, v) => v));
        Assert.Throws<ArgumentNullException>("newValue", () => dictionary.TryUpdate(Other, null!, valid));

        Assert.Same(valid, dictionary[Key]);
    }

    [Fact]
    public void Updates_NullResult_DoesNotReplaceAnExistingEntry()
    {
        var dictionary = _fixture.Dictionary;
        var valid = new Entry(_fixture.Now, Key);
        Assert.Throws<ArgumentNullException>("addValue", () => dictionary.AddOrUpdate(Key, (Entry) null!, (_, v) => v));
        Assert.Throws<InvalidOperationException>(() => dictionary.AddOrUpdate(Key, _ => null!, (_, v) => v));
        Assert.Throws<InvalidOperationException>(() => dictionary.AddOrUpdate(Key, (_, _) => null!, (_, v, _) => v, Other));
        dictionary[Key] = valid;

        Assert.Throws<ArgumentNullException>("newValue", () => dictionary.TryUpdate(Key, null!, valid));
        Assert.Throws<InvalidOperationException>(() => dictionary.AddOrUpdate(Key, valid, (_, _) => null!));
        Assert.Throws<InvalidOperationException>(() => dictionary.AddOrUpdate(Key, (_, v) => v, (_, _, _) => null!, valid));

        Assert.Same(valid, dictionary[Key]);
    }
}
