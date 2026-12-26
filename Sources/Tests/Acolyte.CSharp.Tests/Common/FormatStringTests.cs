using System;
using System.Collections.Generic;
using Acolyte.Common;
using Xunit;

namespace Acolyte.Tests.Common;

public sealed class FormatStringTests
{
    public FormatStringTests()
    {
    }

    [Fact]
    public void Value_ArrayArguments_FormatsThem()
    {
        string[] names = ["b", "a"];

        Assert.Equal("a-b", new FormatString("{1}-{0}", names).Value);
        Assert.Equal("7", new FormatString("{0}", 7).ToString());
        Assert.Equal("{}", new FormatString("{{}}").Value);
    }

    [Fact]
    public void Value_LazySequence_IsReadOnceOnTheFirstAccess()
    {
        int reads = 0;
        var text = new FormatString("{0}{1}", GetArguments());
        Assert.Equal(0, reads);

        Assert.Equal("12", text.Value);
        Assert.Equal("12", text.Value);

        Assert.Equal(1, reads);

        IEnumerable<object> GetArguments()
        {
            ++reads;
            yield return 1;
            yield return 2;
        }
    }

    [Fact]
    public void Value_MissingArgument_ThrowsOnEachAccess()
    {
        var text = new FormatString("{1}", 1);

        Assert.Throws<FormatException>(() => text.Value);
        Assert.Throws<FormatException>(() => text.Value);
    }

    [Fact]
    public void Equality_DifferentFormats_ComparesTheText()
    {
        var first = new FormatString("{0}2", 1);
        var second = new FormatString("1{0}", 2);
        var other = new FormatString("{0}", 1);

        Assert.True(first == second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.True(first != other);
        Assert.False(first.Equals((object) "12"));
        Assert.False(first == null);
    }
}
