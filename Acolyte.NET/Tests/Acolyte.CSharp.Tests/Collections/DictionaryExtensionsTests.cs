using System;
using System.Collections.Generic;
using Acolyte.Collections;
using Xunit;

namespace Acolyte.Tests.Collections;

public sealed class DictionaryExtensionsTests
{
    private const string NewValue = "new";
    private const string Predicate = "predicate";

    // The default key and the default value are real entries.
    private readonly IDictionary<int, string?> _dictionary = new SortedDictionary<int, string?> { [0] = null, [1] = "b", [2] = "b" };

    public DictionaryExtensionsTests()
    {
    }

    [Fact]
    public void TryGet_MatchingDefaults_ReportsSuccess()
    {
        Assert.True(_dictionary.TryGetKey((string? value) => value is null, out int key));
        Assert.Equal(0, key);
        Assert.True(_dictionary.TryGetValue((int candidate) => candidate == 0, out string? value));
        Assert.Null(value);
    }

    [Fact]
    public void TryGet_SeveralMatches_ReturnsTheFirst()
    {
        Assert.True(_dictionary.TryGetKey((KeyValuePair<int, string?> pair) => pair.Value == "b", out int key));
        Assert.Equal(1, key);
        Assert.True(_dictionary.TryGetKey((int candidate) => candidate > 1, out key));
        Assert.Equal(2, key);
        Assert.True(_dictionary.TryGetValue((KeyValuePair<int, string?> pair) => pair.Key > 0, out string? value));
        Assert.Equal("b", value);
        Assert.True(_dictionary.TryGetValue((string? candidate) => candidate is not null, out value));
        Assert.Equal("b", value);
    }

    [Fact]
    public void TryGet_NoMatch_ReturnsFalse()
    {
        Assert.False(_dictionary.TryGetKey((int candidate) => candidate > 5, out int key));
        Assert.Equal(0, key);
        Assert.False(_dictionary.TryGetValue((string? candidate) => candidate == "x", out string? value));
        Assert.Null(value);
    }

    [Fact]
    public void GetOrCreate_ExistingNullAndMissingKey_CallsTheFactoryOnlyForTheMissingKey()
    {
        Assert.Null(_dictionary.GetOrCreate(0, () => NewValue));
        Assert.Equal(NewValue, _dictionary.GetOrCreate(5, () => NewValue));
        Assert.Equal(NewValue, _dictionary[5]);
    }

    [Fact]
    public void AddOrUpdate_ExistingAndMissingKey_StoresTheResult()
    {
        Assert.Equal("b!", _dictionary.AddOrUpdate(1, () => NewValue, old => old + "!"));
        Assert.Equal(NewValue, _dictionary.AddOrUpdate(6, () => NewValue, old => old + "!"));
        Assert.Equal("b!", _dictionary[1]);
        Assert.Equal(NewValue, _dictionary[6]);
    }

    [Fact]
    public void AddOrUpdate_FailedCallback_KeepsTheEntries()
    {
        Assert.Throws<FormatException>(() => _dictionary.AddOrUpdate(1, () => NewValue, _ => throw new FormatException()));
        Assert.Throws<FormatException>(() => _dictionary.AddOrUpdate(7, () => throw new FormatException(), old => old));

        Assert.Equal("b", _dictionary[1]);
        Assert.False(_dictionary.ContainsKey(7));
    }

    [Fact]
    public void TryGet_NullPredicateAndEmptyDictionary_IsRejected()
    {
        var empty = new Dictionary<int, string>();

        Assert.Throws<ArgumentNullException>(Predicate, () => empty.TryGetKey((Func<int, bool>) null!, out _));
        Assert.Throws<ArgumentNullException>(Predicate, () => empty.TryGetKey((Func<string, bool>) null!, out _));
        Assert.Throws<ArgumentNullException>(Predicate, () => empty.TryGetValue((Func<int, bool>) null!, out _));
        Assert.Throws<ArgumentNullException>(Predicate, () => empty.TryGetValue((Func<string, bool>) null!, out _));
    }
}
