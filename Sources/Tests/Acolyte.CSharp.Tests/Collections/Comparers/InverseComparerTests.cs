#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System.Collections.Generic;
using Acolyte.Collections.Comparers;
using Xunit;
using EnumerableExtensions = Acolyte.Linq.EnumerableExtensions;

namespace Acolyte.Tests.Collections.Comparers;

public sealed class InverseComparerTests
{
    public InverseComparerTests()
    {
    }

    [Theory]
    [InlineData(int.MinValue, int.MaxValue)]
    [InlineData(-1, 1)]
    [InlineData(0, 0)]
    [InlineData(1, -1)]
    [InlineData(int.MaxValue, -int.MaxValue)]
    public void Compare_AnyResult_ReversesTheSign(int result, int expected)
    {
        var comparer = new InverseComparer<int>(Comparer<int>.Create((_, _) => result));

        Assert.Equal(expected, comparer.Compare(1, 2));
    }

    [Fact]
    public void Max_ComparerThatReturnsTheLeastInteger_FindsTheGreatestElement()
    {
        var comparer = Comparer<int>.Create((x, y) => x < y ? int.MinValue : x > y ? 1 : 0);

        Assert.Equal(9, EnumerableExtensions.Max(new[] { 3, 9, 4 }, comparer));
    }
}
