using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Acolyte.Collections.Concurrent;
using Acolyte.Common;
using Acolyte.Linq;
using Acolyte.Tests.Helpers.Stubs.Expiration;
using Xunit;

namespace Acolyte.Tests.Assertions;

/// <summary>
/// Each call has several null arguments. The exception must name the first one.
/// </summary>
public sealed class ArgumentOrderTests
{
    private const string Key = "key";
    private const string Source = "source";

    public ArgumentOrderTests()
    {
    }

    [Fact]
    public void Sequence_NullSourceAndFunction_NamesTheSource()
    {
        IEnumerable<int> source = null!;

        Assert.Throws<ArgumentNullException>(Source, () => source.IndexOf((Func<int, bool>) null!));
#pragma warning disable CS0618 // The obsolete members work until version 5.0.
        Assert.Throws<ArgumentNullException>(Source, () => EnumerableExtensions.DistinctBy(source, (Func<int, int>) null!));
#pragma warning restore CS0618
    }

    [Fact]
    public void FormatString_NullFormatAndArguments_NamesTheFormat()
    {
        const string parameter = "format";
        object[] arguments = null!;

        Assert.Throws<ArgumentNullException>(parameter, () => new FormatString(null!, arguments));
        Assert.Throws<ArgumentNullException>(parameter, () => new ExpendableFormatString(null!, arguments));
    }

    [Fact]
    public void TimeBasedDictionary_NullKeyAndNextArgument_NamesTheKey()
    {
        var dictionary = new TimeBasedConcurrentDictionary<string, Entry>(TimeSpan.FromHours(1));
        Func<string, Entry> add = null!;
        Func<string, Entry, Entry> update = null!;

        Assert.Throws<ArgumentNullException>(Key, () => dictionary.AddOrUpdate(null!, (Entry) null!, update));
        Assert.Throws<ArgumentNullException>(Key, () => dictionary.AddOrUpdate(null!, add, update));
        Assert.Throws<ArgumentNullException>(
            Key, () => dictionary.AddOrUpdate(null!, (Func<string, int, Entry>) null!, (Func<string, Entry, int, Entry>) null!, 0)
        );
        Assert.Throws<ArgumentNullException>(Key, () => dictionary.GetOrAdd(null!, (Entry) null!));
        Assert.Throws<ArgumentNullException>(Key, () => dictionary.GetOrAdd(null!, add));
        Assert.Throws<ArgumentNullException>(Key, () => dictionary.GetOrAdd(null!, (Func<string, int, Entry>) null!, 0));
        Assert.Throws<ArgumentNullException>(Key, () => dictionary.TryAdd(null!, null!));
        Assert.Throws<ArgumentNullException>(Key, () => dictionary.TryUpdate(null!, null!, null!));
        Assert.Throws<ArgumentNullException>(Key, () => dictionary[null!] = null!);
        Assert.Throws<ArgumentNullException>(Key, () => ((IDictionary<string, Entry>) dictionary).Add(null!, null!));
        Assert.Throws<ArgumentNullException>(Key, () => ((IDictionary) dictionary).Add(null!, null));
        Assert.Throws<ArgumentNullException>(Key, () => ((IDictionary) dictionary)[null!] = null);
    }

    [Fact]
    public void TwoWayDictionary_NullItemAndFactory_NamesTheItem()
    {
        var dictionary = new ConcurrentTwoWayDictionary<string, string>();
        Func<string, string> factory = null!;

        Assert.Throws<ArgumentNullException>(Key, () => dictionary.GetOrAddValue(null!, factory, TwoWayDictionaryAddFlags.None));
        Assert.Throws<ArgumentNullException>("value", () => dictionary.GetOrAddKey(null!, factory, TwoWayDictionaryAddFlags.None));
    }

    [Fact]
    public void ConcurrentDictionary_NullKeyAndFactory_NamesTheKey()
    {
        var dictionary = new ConcurrentDictionary<string, string>();

        Assert.Throws<ArgumentNullException>(Key, () => dictionary.IsAddedNotGotten(null!, null!, out _));
        Assert.Throws<ArgumentNullException>(
            Key, () => ConcurrentDictionaryExtensions.GetOrAdd(dictionary, null!, 0, (Func<string, int, string>) null!)
        );
        Assert.Throws<ArgumentNullException>(Key, () => dictionary.GetOrAdd(null!, 0, 0, (Func<string, int, int, string>) null!));
    }
}
