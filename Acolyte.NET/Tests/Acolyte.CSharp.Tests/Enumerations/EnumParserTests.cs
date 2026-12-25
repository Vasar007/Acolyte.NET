using System;
using Acolyte.Enumerations.Parsing;
using Xunit;

namespace Acolyte.Tests.Enumerations;

public sealed class EnumParserTests
{
    public EnumParserTests()
    {
    }

    [Theory]
    [InlineData("Second", true, true)]
    [InlineData(" 2 ", true, true)]
    [InlineData("second", false, false)]
    [InlineData("7", true, false)]
    [InlineData("", false, false)]
    [InlineData("999", false, false)]
    public void Parse_CaseSensitive_FollowsTheRules(string text, bool isParsed, bool isDefined)
    {
        Assert.Equal(isParsed, EnumParser.TryParseOrDefault(text, Small.First, out var parsed));
        Assert.Equal(isParsed ? EnumParser.Parse<Small>(text) : Small.First, parsed);
        Assert.Equal(parsed, EnumParser.ParseOrDefault(text, Small.First));
        Assert.Equal(isParsed, Record.Exception(() => EnumParser.Parse<Small>(text)) is null);

        Assert.Equal(isDefined, EnumParser.TryParseDefinedOrDefault(text, Small.First, out var defined));
        Assert.Equal(isDefined ? Small.Second : Small.First, defined);
        Assert.Equal(defined, EnumParser.ParseDefinedOrDefault(text, Small.First));
        Assert.Equal(isDefined, EnumParser.TryParseDefined(text, out Small orZero));
        Assert.Equal(isDefined ? Small.Second : default, orZero);
        Assert.Equal(isDefined, Record.Exception(() => EnumParser.ParseDefined<Small>(text)) is null);
    }

    [Fact]
    public void Parse_IgnoreCase_AcceptsEachCase()
    {
        const string text = "sEcond";

        Assert.Equal(Small.Second, EnumParser.Parse<Small>(text, ignoreCase: true));
        Assert.Equal(Small.Second, EnumParser.ParseDefined<Small>(text, ignoreCase: true));
        Assert.Equal(Small.Second, EnumParser.ParseOrDefault<Small>(text, ignoreCase: true));
        Assert.Equal(Small.Second, EnumParser.ParseDefinedOrDefault<Small>(text, ignoreCase: true));
#pragma warning disable CS0618 // The obsolete members work until version 5.0.
        Assert.Equal(Small.Second, EnumParser.ParseUnsafe(typeof(Small), text, ignoreCase: true));
        Assert.Throws<ArgumentException>(() => EnumParser.ParseUnsafe(typeof(Small), text));
#pragma warning restore CS0618
    }

    [Fact]
    public void Parse_InvalidText_ReportsTheTextAndTheType()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => EnumParser.ParseDefined<Small>("7"));

        Assert.Equal("7", exception.ActualValue);
        Assert.Contains(nameof(Small), exception.Message);
    }

    [Fact]
    public void ParseDefined_FlagNames_AcceptsACombination()
    {
        Assert.Equal(Bits.One | Bits.Four, EnumParser.ParseDefined<Bits>("One, Four"));
    }

    private enum Small : byte
    {
        First = 1,
        Second = 2
    }

    [Flags]
    private enum Bits
    {
        None = 0,
        One = 1,
        Four = 4
    }
}
