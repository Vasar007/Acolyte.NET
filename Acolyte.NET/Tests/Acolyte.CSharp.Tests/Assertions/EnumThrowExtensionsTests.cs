using System;
using System.IO;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class EnumThrowExtensionsTests
{
    private enum Plain : byte
    {
        First = 1,
        Second = 2,
    }

    [Flags]
    private enum Options : byte
    {
        First = 1,
        Second = 2,
    }

    [Flags]
    private enum Groups : byte
    {
        None = 0,
        FirstPair = 0b011,
        Alias = FirstPair,
        LastPair = 0b110,
        Independent = 0b1000,
    }

    [Flags]
    private enum ByteFlags : sbyte
    {
        First = 1,
        Last = sbyte.MinValue,
        All = -1,
    }

    [Flags]
    private enum ShortFlags : short
    {
        First = 1,
        Last = short.MinValue,
    }

    [Flags]
    private enum UnsignedShortFlags : ushort
    {
        First = 1,
        Last = 1 << 15,
    }

    [Flags]
    private enum UnsignedIntFlags : uint
    {
        First = 1,
        Last = 1U << 31,
    }

    [Flags]
    private enum SignedFlags : long
    {
        First = 1,
        Last = long.MinValue,
    }

    [Flags]
    private enum UnsignedFlags : ulong
    {
        First = 1,
        Last = 1UL << 63,
    }

    public EnumThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfUndefined_WithTheSameBits_ShouldUseTheEnumAttribute()
    {
        // Arrange.
        const Plain plain = Plain.First | Plain.Second;
        const Options flags = Options.First | Options.Second;

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(plain), () => plain.ThrowIfUndefined());
        Assert.Throws<ArgumentOutOfRangeException>(() => default(Plain).ThrowIfUndefined());
        Assert.Equal(flags, flags.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfUndefined_WithSingleBitsAndGroups_ShouldRequireCompleteGroups()
    {
        // Arrange.
        const Groups valid = Groups.Independent | Groups.FirstPair;
        const Groups invalid = Groups.Independent | (Groups) 1;

        // Act & Assert.
        Assert.Equal(valid, valid.ThrowIfUndefined());
        Assert.Throws<ArgumentOutOfRangeException>(nameof(invalid), () => invalid.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfUndefined_ForOverlappingGroups_ShouldAcceptTheirUnion()
    {
        const Groups both = Groups.FirstPair | Groups.LastPair;

        Assert.Equal(Groups.FirstPair, Groups.FirstPair.ThrowIfUndefined());
        Assert.Equal(Groups.FirstPair, Groups.Alias.ThrowIfUndefined());
        Assert.Equal(both, both.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfUndefined_ForUnnamedSubset_ShouldIgnoreUnrelatedFlags()
    {
        const FileShare subset = FileShare.Read | FileShare.Delete;

        Assert.Equal(subset, subset.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfUndefined_ForPartOfAGroup_ShouldReportTheInputAndValue()
    {
        const Groups partialGroup = (Groups) 1;

        var error = Assert.Throws<ArgumentOutOfRangeException>(
            nameof(partialGroup),
            () => partialGroup.ThrowIfUndefined()
        );

        Assert.Equal(partialGroup, error.ActualValue);
    }

    [Fact]
    public void ThrowIfUndefined_ForZero_ShouldRequireAName()
    {
        const FileAccess unnamed = 0;

        Assert.Equal(Groups.None, Groups.None.ThrowIfUndefined());
        Assert.Throws<ArgumentOutOfRangeException>(null, () => unnamed.ThrowIfUndefined(paramName: null));
    }

    [Fact]
    public void ThrowIfUndefined_ForUnknownBits_ShouldPreserveTheExplicitName()
    {
        const FileAccess unknown = FileAccess.Read | (FileAccess) 8;
        const string label = "permissions";

        Assert.Throws<ArgumentOutOfRangeException>(label, () => unknown.ThrowIfUndefined(label));
        Assert.Throws<ArgumentOutOfRangeException>(nameof(unknown), () => unknown.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfUndefined_WithNamedAllBits_ShouldRejectIncompleteGroups()
    {
        // Arrange.
        const ByteFlags signed = ByteFlags.First | ByteFlags.Last;
        const ByteFlags incomplete = (ByteFlags) (-2);

        // Act & Assert.
        Assert.Equal(ByteFlags.All, ByteFlags.All.ThrowIfUndefined());
        Assert.Equal(signed, signed.ThrowIfUndefined());
        Assert.Throws<ArgumentOutOfRangeException>(nameof(incomplete), () => incomplete.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfUndefined_ForDeclaredHighBits_ShouldAcceptSignedAndUnsignedCombinations()
    {
        // Arrange.
        const ShortFlags narrow = ShortFlags.First | ShortFlags.Last;
        const UnsignedShortFlags word = UnsignedShortFlags.First | UnsignedShortFlags.Last;
        const UnsignedIntFlags wide = UnsignedIntFlags.First | UnsignedIntFlags.Last;
        const SignedFlags signed = SignedFlags.First | SignedFlags.Last;
        const UnsignedFlags unsigned = UnsignedFlags.First | UnsignedFlags.Last;

        // Act & Assert.
        Assert.Equal(narrow, narrow.ThrowIfUndefined());
        Assert.Equal(word, word.ThrowIfUndefined());
        Assert.Equal(wide, wide.ThrowIfUndefined());
        Assert.Equal(signed, signed.ThrowIfUndefined());
        Assert.Equal(unsigned, unsigned.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfUndefined_ForUnknownHighBits_ShouldRejectTheCombination()
    {
        // Arrange.
        const UnsignedFlags unknown = UnsignedFlags.First | (UnsignedFlags) (1UL << 62);
        const SignedFlags all = (SignedFlags) (-1);

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(unknown), () => unknown.ThrowIfUndefined());
        Assert.Throws<ArgumentOutOfRangeException>(nameof(all), () => all.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfUndefined_WithoutFlagsAttribute_ShouldRequireANamedConstant()
    {
        const DateTimeKind combined = DateTimeKind.Utc | DateTimeKind.Local;

        Assert.Equal(DateTimeKind.Utc, DateTimeKind.Utc.ThrowIfUndefined());
        Assert.Throws<ArgumentOutOfRangeException>(nameof(combined), () => combined.ThrowIfUndefined());
    }
}
