using System;
using System.Collections.Generic;
using Acolyte.Collections;
using Xunit;

namespace Acolyte.Tests.Collections;

public sealed class TypedEnumDictionaryTests
{
    public TypedEnumDictionaryTests()
    {
    }

    [Fact]
    public void Get_StoredTypes_ReturnsTheValueOfEachType()
    {
        var dictionary = new TypedEnumDictionary { DayOfWeek.Friday, ConsoleColor.Red };

        Assert.Equal(DayOfWeek.Friday, dictionary.Get<DayOfWeek>());
        Assert.Equal(ConsoleColor.Red, dictionary.GetOrDefault<ConsoleColor>());
        Assert.True(dictionary.TryGetValue(out ConsoleColor color));
        Assert.Equal(ConsoleColor.Red, color);
        Assert.Throws<ArgumentException>(() => dictionary.Add(DayOfWeek.Monday));
    }

    [Fact]
    public void Get_MissingType_FailsOrReturnsTheDefault()
    {
        var dictionary = new TypedEnumDictionary();

        Assert.Throws<KeyNotFoundException>(() => dictionary.Get<DayOfWeek>());
        Assert.Equal(default, dictionary.GetOrDefault<DayOfWeek>());
        Assert.False(dictionary.TryGetValue(out DayOfWeek day));
        Assert.Equal(default, day);
    }

    [Fact]
    public void Constructor_ExistingEntries_CopiesThem()
    {
        var source = new Dictionary<Type, Enum> { [typeof(DayOfWeek)] = DayOfWeek.Friday };

        var copies = new[]
        {
            new TypedEnumDictionary(source),
            new TypedEnumDictionary((IEnumerable<KeyValuePair<Type, Enum>>) source),
            new TypedEnumDictionary(source, EqualityComparer<Type>.Default),
        };
        source.Clear();

        Assert.All(copies, copy => Assert.Equal(DayOfWeek.Friday, copy.Get<DayOfWeek>()));
    }
}
