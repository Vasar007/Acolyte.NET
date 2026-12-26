using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Acolyte.Collections.Concurrent;
using Acolyte.Tests.Helpers.Stubs.Expiration;
using Xunit;

namespace Acolyte.Tests.Collections.Concurrent;

public sealed class NullEntryTests
{
    private const int Key = 1;
    private const int Other = 2;
    private const string CollectionParameter = "collection";
    private const string ValueParameter = "value";
    private const string AddValueParameter = "addValue";
    private const string NewValueParameter = "newValue";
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

        Assert.Throws<ArgumentNullException>(ValueParameter, () => dictionary.TryAdd(Other, null!));

        Assert.False(dictionary.ContainsKey(Other));
        Assert.Same(valid, dictionary[Key]);
    }

    [Fact]
    public void Constructor_RejectsNullInInitialContents()
    {
        var items = new[] { KeyValuePair.Create(Key, (Entry) null!) };
        var comparer = EqualityComparer<int>.Default;

        Assert.Throws<ArgumentException>(CollectionParameter, () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, items));
        Assert.Throws<ArgumentException>(CollectionParameter, () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, items, comparer));
        Assert.Throws<ArgumentException>(CollectionParameter, () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, 1, items, comparer));
    }

    [Fact]
    public void Constructor_CopiesValidDictionaryEntries()
    {
        var clock = _fixture.Dictionary.TimeProvider;
        const string firstKey = "first";
        const string upperKey = "FIRST";
        var items = new Dictionary<string, Entry>
        {
            [firstKey] = new Entry(_fixture.Now, Key),
            ["second"] = new Entry(_fixture.Now, Other),
            ["third"] = new Entry(_fixture.Now, Key),
        };
        var comparer = StringComparer.OrdinalIgnoreCase;
        var plain = new TimeBasedConcurrentDictionary<string, Entry>(Lifetime, items) { TimeProvider = clock };
        var custom = new TimeBasedConcurrentDictionary<string, Entry>(Lifetime, items, comparer)
        {
            TimeProvider = clock
        };
        var concurrent = new TimeBasedConcurrentDictionary<string, Entry>(Lifetime, 1, items, comparer)
        {
            TimeProvider = clock
        };

        foreach (var copy in new[] { plain, custom, concurrent })
        {
            Assert.Equal(items.Count, copy.Count);
            foreach (var pair in items)
            {
                Assert.Same(pair.Value, copy[pair.Key]);
            }
        }

        Assert.False(plain.ContainsKey(upperKey));
        Assert.Same(items[firstKey], custom[upperKey]);
        Assert.Same(items[firstKey], concurrent[upperKey]);
    }

    [Fact]
    public void Constructor_RejectsNullBetweenValidDictionaryEntries()
    {
        var valid = new Entry(_fixture.Now, Key);
        var items = new Dictionary<int, Entry> { [Key] = valid, [Other] = null!, [3] = valid };
        var comparer = EqualityComparer<int>.Default;

        Assert.Throws<ArgumentException>(CollectionParameter, () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, items));
        Assert.Throws<ArgumentException>(CollectionParameter, () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, items, comparer));
        Assert.Throws<ArgumentException>(CollectionParameter, () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, 1, items, comparer));
    }

    [Fact]
    public void Constructor_ChecksTheEntryCopiedAfterAComparerCallback()
    {
        var valid = new Entry(_fixture.Now, Key);
        var items = new Dictionary<int, Entry> { [Key] = valid, [Other] = valid };
        var comparer = EqualityComparer<int>.Create(
            (left, right) => left == right,
            key =>
            {
                items[key == Key ? Other : Key] = null!;
                return key;
            }
        );

        Assert.Throws<ArgumentException>(CollectionParameter, () =>
            new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, items, comparer));
    }

    [Fact]
    public void Constructor_UsesTheTargetComparerBeforeReportingNull()
    {
        var items = new Dictionary<string, Entry>
        {
            ["key"] = null!,
            ["KEY"] = new Entry(_fixture.Now, Key),
        };

        var comparer = StringComparer.OrdinalIgnoreCase;
        var duplicate = Assert.Throws<ArgumentException>(() =>
            new ConcurrentDictionary<string, Entry>(1, items, comparer));
        var error = Assert.Throws<ArgumentException>(() =>
            new TimeBasedConcurrentDictionary<string, Entry>(Lifetime, 1, items, comparer));

        Assert.Equal(duplicate.ParamName, error.ParamName);
        Assert.Equal(duplicate.Message, error.Message);
    }

    [Fact]
    public void Constructor_EnumeratesTheSubclassOnceThroughItsInterface()
    {
        var valid = new Entry(_fixture.Now, Key);
        var items = new SingleUseDictionary(KeyValuePair.Create(Key, valid)) { [Other] = null! };

        var copy = new TimeBasedConcurrentDictionary<int, Entry>(Lifetime, items)
        {
            TimeProvider = _fixture.Dictionary.TimeProvider
        };

        Assert.Same(valid, copy[Key]);
        Assert.False(copy.ContainsKey(Other));
    }

    [Fact]
    public void InterfaceWrites_CannotInsertNull()
    {
        var dictionary = _fixture.Dictionary;
        IDictionary untyped = dictionary;
        IDictionary<int, Entry> typed = dictionary;
        ICollection<KeyValuePair<int, Entry>> pairs = dictionary;

        Assert.Throws<ArgumentNullException>(ValueParameter, () => untyped[Key] = null);
        Assert.Throws<ArgumentNullException>(ValueParameter, () => untyped.Add(Key, null));
        Assert.Throws<ArgumentNullException>(ValueParameter, () => typed[Key] = null!);
        Assert.Throws<ArgumentNullException>(ValueParameter, () => typed.Add(Key, null!));
        Assert.Throws<ArgumentException>("item", () => pairs.Add(new KeyValuePair<int, Entry>(Key, null!)));

        Assert.Empty(dictionary);
    }

    [Fact]
    public void GetOrAdd_RejectsNullFactoryResultsAndSkipsTheFactoryOnHit()
    {
        var dictionary = _fixture.Dictionary;
        Assert.Throws<ArgumentNullException>(ValueParameter, () => dictionary.GetOrAdd(Key, (Entry) null!));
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

        Assert.Throws<ArgumentNullException>(ValueParameter, () => dictionary.GetOrAdd(Key, (Entry) null!));
        Assert.Throws<ArgumentNullException>(ValueParameter, () => dictionary.TryAdd(Key, null!));
        Assert.Throws<ArgumentNullException>(AddValueParameter, () => dictionary.AddOrUpdate(Key, (Entry) null!, (_, v) => v));
        Assert.Throws<ArgumentNullException>(NewValueParameter, () => dictionary.TryUpdate(Other, null!, valid));

        Assert.Same(valid, dictionary[Key]);
    }

    [Fact]
    public void Updates_NullResult_DoesNotReplaceAnExistingEntry()
    {
        var dictionary = _fixture.Dictionary;
        var valid = new Entry(_fixture.Now, Key);
        Assert.Throws<ArgumentNullException>(AddValueParameter, () => dictionary.AddOrUpdate(Key, (Entry) null!, (_, v) => v));
        Assert.Throws<InvalidOperationException>(() => dictionary.AddOrUpdate(Key, _ => null!, (_, v) => v));
        Assert.Throws<InvalidOperationException>(() => dictionary.AddOrUpdate(Key, (_, _) => null!, (_, v, _) => v, Other));
        dictionary[Key] = valid;

        Assert.Throws<ArgumentNullException>(NewValueParameter, () => dictionary.TryUpdate(Key, null!, valid));
        Assert.Throws<InvalidOperationException>(() => dictionary.AddOrUpdate(Key, valid, (_, _) => null!));
        Assert.Throws<InvalidOperationException>(() => dictionary.AddOrUpdate(Key, (_, v) => v, (_, _, _) => null!, valid));

        Assert.Same(valid, dictionary[Key]);
    }
}
