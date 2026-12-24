using System;
using System.ComponentModel;
using Acolyte.Enumerations;
using Xunit;

namespace Acolyte.Tests.Enumerations;

public sealed class EnumExtensionsTests
{
    public EnumExtensionsTests()
    {
    }

    [Fact]
    public void GetDescription_NameOfAnInheritedMethod_ReadsTheConstant()
    {
        Assert.Equal("Same value", Rule.Equals.GetDescription());
        Assert.Equal("Order", Rule.CompareTo.GetDescription());
    }

    [Fact]
    public void GetDescription_OrdinaryOrUnnamedValue_UsesTheAttributeOrTheText()
    {
        const Rule unnamed = (Rule) 42;

        Assert.Equal("Any value", Rule.Any.GetDescription());
        Assert.Equal(nameof(Rule.Plain), Rule.Plain.GetDescription());
        Assert.Equal("42", unnamed.GetDescription());
    }

    [Fact]
    public void GetEnumValueAttributes_UnnamedValue_ReturnsNoAttributes()
    {
        Assert.Empty(((Rule) 42).GetEnumValueAttributes<DescriptionAttribute>());
        Assert.Empty((ConsoleModifiers.Alt | ConsoleModifiers.Shift).GetEnumValueAttributes<Attribute>());
    }

    [Fact]
    public void Flags_SignBit_IsAnOrdinaryFlag()
    {
        AssertSignFlag(SByteFlags.One, SByteFlags.Sign, SByteFlags.One | SByteFlags.Sign);
        AssertSignFlag(Int16Flags.One, Int16Flags.Sign, Int16Flags.One | Int16Flags.Sign);
        AssertSignFlag(Int32Flags.One, Int32Flags.Sign, Int32Flags.One | Int32Flags.Sign);
        AssertSignFlag(Int64Flags.One, Int64Flags.Sign, Int64Flags.One | Int64Flags.Sign);
    }

    [Fact]
    public void Flags_CompositeNegativeValue_IsNotASingleFlag()
    {
        // The bit pattern of -2 in a small signed type has several set bits.
        Assert.Equal(new[] { SmallMix.One }, EnumHelper.GetUniqueFlagValues<SmallMix>());
        Assert.False(SmallMix.Several.HasOnlyOneFlag());
    }

    private static void AssertSignFlag<TEnum>(TEnum one, TEnum sign, TEnum both)
        where TEnum : struct, Enum
    {
        Assert.Equal(new[] { one, sign }, EnumHelper.GetUniqueFlagValues<TEnum>());
        Assert.Equal(both, EnumHelper.GetAllFlagValues<TEnum>());
        Assert.Equal(new[] { one, sign }, both.FlagsToCollection());
        Assert.True(sign.HasOnlyOneFlag());
        Assert.False(both.HasOnlyOneFlag());
    }

    private enum Rule
    {
        [Description("Any value")]
        Any,

        [Description("Same value")]
        Equals,

        [Description("Order")]
        CompareTo,

        Plain,
    }

    [Flags]
    private enum SByteFlags : sbyte
    {
        One = 1,
        Sign = sbyte.MinValue,
        Both = One | Sign,
    }

    [Flags]
    private enum Int16Flags : short
    {
        One = 1,
        Sign = short.MinValue,
        Both = One | Sign,
    }

    [Flags]
    private enum Int32Flags
    {
        One = 1,
        Sign = int.MinValue,
        Both = One | Sign,
    }

    [Flags]
    private enum Int64Flags : long
    {
        One = 1,
        Sign = long.MinValue,
        Both = One | Sign,
    }

    [Flags]
    private enum SmallMix : short
    {
        One = 1,
        Several = -2,
    }
}
