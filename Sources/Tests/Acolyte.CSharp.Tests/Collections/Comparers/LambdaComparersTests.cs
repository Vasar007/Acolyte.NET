using System;
using System.Collections.Generic;
using System.Linq;
using Acolyte.Collections.Comparers;
using Xunit;

namespace Acolyte.Tests.Collections.Comparers;

public sealed class LambdaComparersTests
{
    public LambdaComparersTests()
    {
    }

    [Fact]
    public void LambdaComparer_ReverseOrder_SortsWithTheFunction()
    {
        var comparer = new LambdaComparer<int>((x, y) => y.CompareTo(x));

        Assert.Equal([3, 2, 1], new[] { 2, 1, 3 }.Order(comparer));
    }

    [Fact]
    public void LambdaEqualityComparer_NoHashFunction_FindsEqualKeys()
    {
        // One hash for all keys is slow, but it never hides an equal key.
        var comparer = new LambdaEqualityComparer<string>((x, y) => x?.Length == y?.Length);
        var set = new HashSet<string>(comparer) { "one", "four" };

        Assert.False(set.Add("two"));
        Assert.True(set.Add("five5"));
    }

    [Fact]
    public void LambdaEqualityComparer_HashFunction_UsesIt()
    {
        var comparer = new LambdaEqualityComparer<string>((_, _) => true, text => text.Length);

        Assert.Equal(3, comparer.GetHashCode("one"));
        Assert.Equal(2, new HashSet<string>(comparer) { "one", "two", "four" }.Count);
        Assert.Throws<ArgumentNullException>("lambdaHash", () => new LambdaEqualityComparer<string>((_, _) => true, null!));
    }
}
