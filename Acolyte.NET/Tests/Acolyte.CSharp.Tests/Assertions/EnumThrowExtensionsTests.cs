using System;
using System.IO;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class EnumThrowExtensionsTests
{
    [Flags]
    private enum Groups : byte
    {
        None = 0,
        FirstPair = 0b011,
        LastPair = 0b110,
    }

    [Flags]
    private enum ShortFlags : short
    {
        First = 1,
        Last = short.MinValue,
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
    public void ThrowIfInvalidFlags_ForOverlappingGroups_ShouldAcceptTheirUnion()
    {
        const Groups both = Groups.FirstPair | Groups.LastPair;

        Assert.Equal(Groups.FirstPair, Groups.FirstPair.ThrowIfInvalidFlags());
        Assert.Equal(both, both.ThrowIfInvalidFlags());
    }

    [Fact]
    public void ThrowIfInvalidFlags_ForUnnamedSubset_ShouldIgnoreUnrelatedFlags()
    {
        const FileShare subset = FileShare.Read | FileShare.Delete;

        Assert.Equal(subset, subset.ThrowIfInvalidFlags());
    }

    [Fact]
    public void ThrowIfInvalidFlags_ForPartOfAGroup_ShouldReportTheInputAndValue()
    {
        const Groups partialGroup = (Groups) 1;

        var error = Assert.Throws<ArgumentOutOfRangeException>(
            nameof(partialGroup),
            () => partialGroup.ThrowIfInvalidFlags()
        );

        Assert.Equal(partialGroup, error.ActualValue);
    }

    [Fact]
    public void ThrowIfInvalidFlags_ForZero_ShouldRequireAName()
    {
        const FileAccess unnamed = 0;

        Assert.Equal(Groups.None, Groups.None.ThrowIfInvalidFlags());
        Assert.Throws<ArgumentOutOfRangeException>(null, () => unnamed.ThrowIfInvalidFlags(paramName: null));
    }

    [Fact]
    public void ThrowIfInvalidFlags_ForUnknownBits_ShouldPreserveTheExplicitName()
    {
        const FileAccess unknown = FileAccess.Read | (FileAccess) 8;
        const string label = "permissions";

        Assert.Throws<ArgumentOutOfRangeException>(label, () => unknown.ThrowIfInvalidFlags(label));
        Assert.Equal(unknown, unknown.ThrowIfUndefined());
    }

    [Fact]
    public void ThrowIfInvalidFlags_ForDeclaredHighBits_ShouldAcceptSignedAndUnsignedCombinations()
    {
        const ShortFlags narrow = ShortFlags.First | ShortFlags.Last;
        const SignedFlags signed = SignedFlags.First | SignedFlags.Last;
        const UnsignedFlags unsigned = UnsignedFlags.First | UnsignedFlags.Last;

        Assert.Equal(narrow, narrow.ThrowIfInvalidFlags());
        Assert.Equal(signed, signed.ThrowIfInvalidFlags());
        Assert.Equal(unsigned, unsigned.ThrowIfInvalidFlags());
        Assert.Throws<ArgumentOutOfRangeException>(() => signed.ThrowIfUndefined(assertOnFlags: true));
    }

    [Fact]
    public void ThrowIfInvalidFlags_ForUnknownHighBits_ShouldRejectTheCombination()
    {
        const UnsignedFlags unknown = UnsignedFlags.First | (UnsignedFlags) (1UL << 62);

        Assert.Throws<ArgumentOutOfRangeException>(nameof(unknown), () => unknown.ThrowIfInvalidFlags());
    }

    [Fact]
    public void ThrowIfInvalidFlags_WithoutFlagsAttribute_ShouldRequireANamedConstant()
    {
        const DateTimeKind combined = DateTimeKind.Utc | DateTimeKind.Local;

        Assert.Equal(DateTimeKind.Utc, DateTimeKind.Utc.ThrowIfInvalidFlags());
        Assert.Throws<ArgumentOutOfRangeException>(nameof(combined), () => combined.ThrowIfInvalidFlags());
    }
}
