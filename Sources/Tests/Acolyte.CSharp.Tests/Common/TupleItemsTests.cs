using System;
using System.Collections.Generic;
using Acolyte.Common;
using Xunit;

namespace Acolyte.Tests.Common;

public sealed class TupleItemsTests
{
    public TupleItemsTests()
    {
    }

    [Fact]
    public void ToEnumerable_ValueTuple_ReturnsTheItemsInOrder()
    {
        Assert.Equal(new[] { 1, 2 }, (1, 2).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3 }, (1, 2, 3).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3, 4 }, (1, 2, 3, 4).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, (1, 2, 3, 4, 5).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, (1, 2, 3, 4, 5, 6).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, (1, 2, 3, 4, 5, 6, 7).ToEnumerable());
    }

    [Fact]
    public void ToEnumerable_Tuple_ReturnsTheItemsInOrder()
    {
        Assert.Equal(new[] { "1", null }, Tuple.Create<string?, string?>("1", null).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3 }, Tuple.Create(1, 2, 3).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3, 4 }, Tuple.Create(1, 2, 3, 4).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, Tuple.Create(1, 2, 3, 4, 5).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6 }, Tuple.Create(1, 2, 3, 4, 5, 6).ToEnumerable());
        Assert.Equal(new[] { 1, 2, 3, 4, 5, 6, 7 }, Tuple.Create(1, 2, 3, 4, 5, 6, 7).ToEnumerable());
    }

    [Fact]
    public void ToEnumerable_NullTuple_ThrowsWhenTheItemsAreRead()
    {
        IEnumerable<int> items = ((Tuple<int, int>) null!).ToEnumerable();

        Assert.Throws<ArgumentNullException>("tuple", () => string.Join(",", items));
    }

    [Theory]
    [InlineData(typeof(Tuple<int>), true, false)]
    [InlineData(typeof(Tuple<,,,,,,,>), true, false)]
    [InlineData(typeof((int, string)), false, true)]
    [InlineData(typeof(ValueTuple<,,,,,,,>), false, true)]
    [InlineData(typeof(Tuple), false, false)]
    [InlineData(typeof(ValueTuple), false, false)]
    [InlineData(typeof((int, int)?), false, false)]
    [InlineData(typeof(List<int>), false, false)]
    [InlineData(typeof(int), false, false)]
    public void IsTupleType_EachType_RecognizesGenericTuples(Type type, bool isTuple, bool isValueTuple)
    {
        Assert.Equal(isTuple, type.IsTupleType());
        Assert.Equal(isValueTuple, type.IsValueTupleType());
    }
}
