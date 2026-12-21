using System;
using Acolyte.Common;
using Xunit;

namespace Acolyte.Tests.Common;

public sealed class WhiteSpaceTests
{
    private const string Mixed = "\t red\r\nblue\u00a0\u2003green \n";

    [Fact]
    public void RemoveWhiteSpace_MixedSeparators_JoinsTheWords()
    {
        Assert.Equal("redbluegreen", Mixed.RemoveWhiteSpace());
    }

    [Fact]
    public void CollapseWhiteSpace_MixedSeparators_KeepsOneSpaceBetweenWords()
    {
        Assert.Equal("red blue green", Mixed.CollapseWhiteSpace());
    }

    [Fact]
    public void CollapseWhiteSpace_SingleTab_ChangesTheSeparatorWithoutChangingLength()
    {
        Assert.Equal("one two", "one\ttwo".CollapseWhiteSpace());
    }

    [Fact]
    public void OrdinarySpaces_TrimOrJoinTheWords()
    {
        const string text = " one  two ";
        Assert.Equal("one two", text.CollapseWhiteSpace());
        Assert.Equal("onetwo", text.RemoveWhiteSpace());
    }

    [Fact]
    public void LongText_PreservesThePrefixAndNormalizesTheRemainingWords()
    {
        string prefix = new('x', 1024);
        string text = prefix + " \t  one two   ";
        Assert.Equal(prefix + " one two", text.CollapseWhiteSpace());
        Assert.Equal(prefix + "onetwo", text.RemoveWhiteSpace());
    }

    [Fact]
    public void CollapseWhiteSpace_SingleSpaces_PreservesWordBoundaries()
    {
        const string text = "one two three";
        Assert.Equal(text, text.CollapseWhiteSpace());
    }

    [Fact]
    public void EmptyOrWhiteSpace_ReturnsEmptyText()
    {
        const string blank = "\u2028\t ";
        Assert.Empty(blank.RemoveWhiteSpace());
        Assert.Empty(blank.CollapseWhiteSpace());
        Assert.Empty(string.Empty.RemoveWhiteSpace());
        Assert.Empty(string.Empty.CollapseWhiteSpace());
    }

    [Fact]
    public void NonWhiteSpace_PreservesSurrogatePairsAndZeroWidthSpace()
    {
        const string text = "a\U0001F600\u200bb";
        Assert.Equal(text, text.RemoveWhiteSpace());
        Assert.Equal(text, text.CollapseWhiteSpace());
    }

    [Fact]
    public void NullText_ReportsTheParameter()
    {
        // Exercise the runtime guard for callers without nullable analysis.
        string text = null!;
        Assert.Throws<ArgumentNullException>("value", () => text.RemoveWhiteSpace());
        Assert.Throws<ArgumentNullException>("value", () => text.CollapseWhiteSpace());
    }
}
