using System;
using System.ComponentModel;
using System.Globalization;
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

    [Fact]
    public void GetDescription_TranslatedAttribute_FollowsTheCulture()
    {
        CultureInfo original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("de-DE");
            Assert.Equal("de-DE", Rule.Translated.GetDescription());

            CultureInfo.CurrentUICulture = new CultureInfo("fr-FR");
            Assert.Equal("fr-FR", Rule.Translated.GetDescription());
        }
        finally
        {
            CultureInfo.CurrentUICulture = original;
        }
    }

    [Fact]
    public void GetDescription_SecondCall_ReturnsTheSameText()
    {
        const Letters both = Letters.A | Letters.B;

        Assert.Equal("First letter", Letters.A.GetDescription());
        Assert.Equal("First letter", Letters.A.GetDescription());
        Assert.Equal("A, B", both.GetDescription());
        Assert.Equal("A, B", both.GetDescription());
        Assert.Equal(nameof(Letters.B), Letters.B.GetDescription());
    }

    [Fact]
    public void GetValues_NegativeValuesAndAliases_KeepsTheUnsignedOrder()
    {
        Assert.Equal(
            new[] { Levels.Zero, Levels.One, Levels.AlsoOne, Levels.Low }, EnumHelper.GetValues<Levels>()
        );
        Assert.Equal(Levels.Low, EnumHelper.GetMinValue<Levels>());
        Assert.Equal(Levels.One, EnumHelper.GetMaxValue<Levels>());
        Assert.Throws<InvalidOperationException>(() => EnumHelper.GetMaxValue<Nothing>());
        Assert.Throws<InvalidOperationException>(() => EnumHelper.GetAllFlagValues<Nothing>());
    }

    [Fact]
    public void GetAllFlagValues_OnlyACompositeFlag_NamesTheMissingSingleBits()
    {
        var error = Assert.Throws<InvalidOperationException>(() => EnumHelper.GetAllFlagValues<Composite>());

        Assert.Contains("no single-bit flags", error.Message);
    }

    [Fact]
    public void Flags_CombinationsAndUndeclaredBits_AreNotSingleFlags()
    {
        const Letters undeclared = (Letters) 64;

        Assert.True(Letters.B.HasOnlyOneFlag());
        Assert.False(Letters.None.HasOnlyOneFlag());
        Assert.False((Letters.A | Letters.B).HasOnlyOneFlag());
        Assert.False(undeclared.HasOnlyOneFlag());
        Assert.False((Letters.A | undeclared).HasOnlyOneFlag());

        Assert.Equal(new[] { Letters.A, Letters.C }, (Letters.C | Letters.A | undeclared).FlagsToCollection());
        Assert.Empty(undeclared.FlagsToCollection());
        Assert.Equal(new[] { Levels.One, Levels.AlsoOne }, Levels.One.FlagsToCollection());
    }

    [Fact]
    public void HasAnyFlag_SeveralMasks_FindsAMask()
    {
        const Letters value = Letters.A | Letters.B;

        Assert.True(value.HasAnyFlag(Letters.C, Letters.B));
        Assert.False(value.HasAnyFlag(Letters.C));
        // A mask with several bits must match completely.
        Assert.False(value.HasAnyFlag(Letters.B | Letters.C));
        Assert.False(value.HasAnyFlag());
        Assert.Throws<ArgumentNullException>(() => value.HasAnyFlag(null!));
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
}
