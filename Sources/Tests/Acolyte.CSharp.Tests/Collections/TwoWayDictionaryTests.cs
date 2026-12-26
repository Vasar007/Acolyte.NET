using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Collections;
using Acolyte.Collections.Concurrent;
using Acolyte.Tests.Collections.Concurrent;
using Acolyte.Tests.Helpers.Stubs.Collections;
using Xunit;

namespace Acolyte.Tests.Collections;

public sealed class TwoWayDictionaryTests
{
    private const string First = "first";
    private const string Second = "second";
    private const string Guest = "Ana";
    private const string Room = "Room";
    private const string Key = "key";
    private const string Value = "value";

    public TwoWayDictionaryTests()
    {
    }

    [Fact]
    public void Add_ValueComparerFails_KeepsNoHalfOfThePair()
    {
        // Arrange.
        var dictionary = new TwoWayDictionary<string, string>(StringComparer.Ordinal, new FailingComparer());

        // Act.
        Assert.Throws<FormatException>(() => dictionary.Add(Key, FailingComparer.BadValue));

        // Assert.
        Assert.False(dictionary.ContainsKey(Key));
        Assert.Empty(dictionary);
        dictionary.Add(Key, Value);
        Assert.Equal(Value, dictionary.GetValues()[0]);
        Assert.True(dictionary.TryGetKey(Value, out string? key));
        Assert.Equal(Key, key);
    }

    [Fact]
    public void Add_ExistingKeyOrValue_KeepsTheFirstPair()
    {
        // Arrange.
        var dictionary = new TwoWayDictionary<string, int> { { Key, 1 } };

        // Act & Assert.
        Assert.Throws<InvalidOperationException>(() => dictionary.Add(Key, 2));
        Assert.Throws<InvalidOperationException>(() => dictionary.Add("other", 1));
        Assert.Throws<ArgumentException>(() => dictionary.Add(Key, 1));
        Assert.Equal(new[] { KeyValuePair.Create(Key, 1) }, dictionary);
        Assert.False(dictionary.ContainsValue(2));
    }

    [Fact]
    public void Add_KeyAndValueOfDifferentPairs_DoesNotNameAMissingPair()
    {
        // Arrange.
        var dictionary = new TwoWayDictionary<string, int> { { First, 1 }, { Second, 2 } };

        // Act.
        var error = Assert.Throws<ArgumentException>(() => dictionary.Add(First, 2));

        // Assert.
        Assert.Equal("Both the key [first] and the item [2] have already been added.", error.Message);
        Assert.Equal(1, dictionary[First]);
        Assert.Equal(Second, dictionary[2]);
    }

    [Fact]
    public void Add_InvalidKeyAndExistingValue_NamesTheInvalidKey()
    {
        // Arrange.
        var dictionary = new TwoWayDictionary<string, int> { { First, 1 } };

        // Act & Assert.
        Assert.Throws<ArgumentNullException>("key", () => dictionary.Add(null!, 1));
        Assert.Equal(First, dictionary[1]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Add_NullValue_NamesTheValueForNewAndExistingKeys(bool isConcurrent)
    {
        // Arrange.
        var dictionary = isConcurrent
            ? new ConcurrentTwoWayDictionary<string, string>()
            : new TwoWayDictionary<string, string>();
        dictionary.Add(Key, Value);

        // Act & Assert.
        Assert.Throws<ArgumentNullException>("value", () => dictionary.Add(Key, null!));
        Assert.Throws<ArgumentNullException>("value", () => dictionary.Add("new", null!));
        Assert.Throws<ArgumentNullException>("key", () => dictionary.Add(null!, "new"));
        Assert.Equal([Key], dictionary.GetKeys());
    }

    [Fact]
    public void GetOrAdd_NullFactoryAndExistingItem_IsRejected()
    {
        var dictionary = new ConcurrentTwoWayDictionary<string, string> { { Key, Value } };

        Assert.Throws<ArgumentNullException>(
            "valueFactory", () => dictionary.GetOrAddValue(Key, null!, TwoWayDictionaryAddFlags.None)
        );
        Assert.Throws<ArgumentNullException>(
            "keyFactory", () => dictionary.GetOrAddKey(Value, null!, TwoWayDictionaryAddFlags.None)
        );
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void Remove_OtherComparerFails_KeepsTheStoredPairs(bool isConcurrent, bool byValue)
    {
        // Arrange.
        var keyComparer = new SwitchComparer();
        var valueComparer = new SwitchComparer();
        var dictionary = isConcurrent
            ? new ConcurrentTwoWayDictionary<string, string>(keyComparer, valueComparer)
            : new TwoWayDictionary<string, string>(keyComparer, valueComparer);
        dictionary.Add(First, Second);
        dictionary.Add(Key, Value);
        var failing = byValue ? keyComparer : valueComparer;
        Action remove = byValue ? () => dictionary.RemoveByValue("VALUE") : () => dictionary.RemoveByKey("KEY");

        // Act.
        failing.IsBroken = true;
        Assert.Throws<FormatException>(remove);
        failing.IsBroken = false;

        // Assert.
        Assert.Equal([First, Key], dictionary.GetKeys().Order());
        Assert.Equal([Second, Value], dictionary.GetValues().Order());
        Assert.True(dictionary.TryGetKey(Value, out string? storedKey));
        Assert.Equal(Key, storedKey);
        remove();
        Assert.Equal([First], dictionary.GetKeys());
        Assert.False(dictionary.ContainsValue(Value));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Remove_ComparerFailsAfterTheLookup_KeepsBothIndexesEqual(bool isConcurrent)
    {
        // Arrange.
        var keyComparer = new SwitchComparer();
        var valueComparer = new SwitchComparer();
        var dictionary = isConcurrent
            ? new ConcurrentTwoWayDictionary<string, string>(keyComparer, valueComparer)
            : new TwoWayDictionary<string, string>(keyComparer, valueComparer);
        dictionary.Add(Key, Value);
        valueComparer.OnHash = () => keyComparer.IsBroken = true;

        // Act.
        Record.Exception(() => dictionary.RemoveByKey(Key));

        // Assert.
        valueComparer.OnHash = null;
        keyComparer.IsBroken = false;
        Assert.Equal(dictionary.ContainsKey(Key), dictionary.ContainsValue(Value));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Remove_CompetingReplacement_WaitsForTheWholeRemoval(bool byValue)
    {
        // Arrange.
        var keyComparer = new SwitchComparer();
        var valueComparer = new SwitchComparer();
        var dictionary = new ConcurrentTwoWayDictionary<string, string>(keyComparer, valueComparer) { { Key, Value } };
        void Replace()
        {
            dictionary.Clear();
            dictionary.Add(Key, Value);
        }

        // Act.
        ConcurrentWrite.Run(
            start =>
            {
                SwitchComparer other = byValue ? keyComparer : valueComparer;
                other.OnHash = () =>
                {
                    other.OnHash = null;
                    start();
                };
                if (byValue)
                {
                    dictionary.RemoveByValue(Value);
                }
                else
                {
                    dictionary.RemoveByKey(Key);
                }
            },
            Replace
        );

        // Assert.
        Assert.True(dictionary.ContainsKey(Key));
        Assert.True(dictionary.ContainsValue(Value));
    }

    [Fact]
    public void Add_IndexRejectsTheKey_KeepsTheExceptionOfTheIndex()
    {
        // Arrange.
        var dictionary = new IndexedTwoWayDictionary(new NamedIndex(), new Dictionary<int, string>()) { { First, 1 } };

        // Act & Assert.
        var error = Assert.Throws<ArgumentException>(() => dictionary.Add(string.Empty, 1));
        Assert.StartsWith(NamedIndex.Message, error.Message);
        Assert.Equal(First, dictionary[1]);
        Assert.Single(dictionary);
    }

    [Fact]
    public void RemoveByKey_ValueChangedItsHashCode_RemovesTheKey()
    {
        // Arrange.
        var value = new MutableName { Name = Room };
        var dictionary = new TwoWayDictionary<string, MutableName> { { Guest, value } };
        value.Name = "Hall";

        // Act.
        dictionary.RemoveByKey(Guest);

        // Assert.
        Assert.False(dictionary.ContainsKey(Guest));
    }

    [Fact]
    public void RemoveByValue_KeyChangedItsHashCode_RemovesTheValue()
    {
        // Arrange.
        var key = new MutableName { Name = Guest };
        var dictionary = new TwoWayDictionary<MutableName, string> { { key, Room } };
        key.Name = "Bob";

        // Act.
        dictionary.RemoveByValue(Room);

        // Assert.
        Assert.False(dictionary.ContainsValue(Room));
    }
}
