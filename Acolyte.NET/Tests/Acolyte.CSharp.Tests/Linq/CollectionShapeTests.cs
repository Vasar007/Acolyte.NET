#pragma warning disable CS0618 // The obsolete members work until version 5.0.

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Acolyte.Common;
using Acolyte.Linq;
using Xunit;

namespace Acolyte.Tests.Linq;

/// <summary>
/// Arrays and lists have shorter paths, so each result must match the result of an ordinary sequence.
/// </summary>
public sealed class CollectionShapeTests
{
    public CollectionShapeTests()
    {
    }

    [Fact]
    public void IndexOf_CustomComparer_AppliesToEachCollection()
    {
        string[] items = { "b", "A", "a" };

        Assert.All(GetShapes(items), source =>
        {
            Assert.Equal(1, EnumerableExtensions.IndexOf(source, "a", StringComparer.OrdinalIgnoreCase));
            Assert.Equal(2, EnumerableExtensions.IndexOf(source, "a"));
            Assert.Equal(2, EnumerableExtensions.IndexOf(source, "a", comparer: null));
            Assert.Equal(Constants.NotFoundIndex, EnumerableExtensions.IndexOf(source, (string) null!));
        });
    }

    [Fact]
    public void IndexOf_ListWithItsOwnOrder_FollowsTheEnumerator()
    {
        var source = new ReversedList { 1, 2, 3 };
        var longSource = new ReversedList(Enumerable.Range(1, 20));

        Assert.Equal(0, EnumerableExtensions.IndexOf(source, 3));
        Assert.Equal((1, 20), MinMaxOf(longSource));
        Assert.Equal(1, longSource.Enumerations);
    }

    [Fact]
    public void MinMax_ListWithItsOwnOrder_SelectsNumbersInTheOrderOfTheEnumerator()
    {
        var source = new ReversedList { 1, 2, 3 };
        var numbers = new List<int>();
        var texts = new List<int>();

        source.MinMax(item => { numbers.Add(item); return item; });
        source.MinMax(item => { texts.Add(item); return item.ToString(); });

        // Only the numeric selectors follow the enumerator.
        Assert.Equal([3, 2, 1], numbers);
        Assert.Equal([1, 2, 3], texts);
    }

    [Fact]
    public async Task ListWithItsOwnOrder_LoopsAndText_FollowTheEnumerator()
    {
        var source = new ReversedList { 1, 2, 3 };
        IEnumerable<int> items = source;

        int[] results = await items.ParallelForEachAwaitAsync(item => Task.FromResult(item));
        var outcomes = await items.SafeParallelForEachAwaitAsync(item => Task.FromResult(item));

        Assert.Equal([3, 2, 1], results);
        Assert.Equal([3, 2, 1], outcomes.Select(outcome => outcome.Ok));
        Assert.Equal("'3', '2', '1'", items.ToSingleString());
    }

    [Fact]
    public void MinMax_EachLengthAndPosition_FindsBothLimits()
    {
        for (int length = 2; length <= 40; ++length)
        {
            for (int position = 0; position < length; ++position)
            {
                int[] items = new int[length];
                items[position] = int.MinValue;
                items[(position + 1) % length] = int.MaxValue;

                Assert.All(GetShapes(items), source => Assert.Equal((int.MinValue, int.MaxValue), source.MinMax()));
                Assert.All(
                    GetShapes(Array.ConvertAll(items, item => (long) item << 32)),
                    source => Assert.Equal((long.MinValue, (long) int.MaxValue << 32), source.MinMax())
                );
            }
        }
    }

    [Fact]
    public void MinMax_EqualLimits_KeepsTheFirstForm()
    {
        // Equal decimal values can differ in the number of digits after the point.
        decimal[] items = { 1.0m, 1.00m, 1.000m };

        (decimal minValue, decimal maxValue) = items.MinMax();
        (decimal minValue, decimal maxValue) projected = items.MinMax(item => item);

        Assert.All(
            new[] { minValue, maxValue, projected.minValue, projected.maxValue },
            value => Assert.Equal(1, value.Scale)
        );
    }

    [Fact]
    public void MinMax_Selector_RunsOncePerItem()
    {
        int[] items = Enumerable.Range(1, 20).ToArray();
        int calls = 0;

        Assert.Equal((-20, -1), items.MinMax(item => { ++calls; return -item; }));
        Assert.Equal((-20, -1), items.MinMax(item => { ++calls; return (int?) -item; }));
        Assert.Equal(2 * items.Length, calls);
    }

    [Fact]
    public void MinMax_NaNAtAnyPosition_GivesNaN()
    {
        for (int position = 0; position < 3; ++position)
        {
            double[] items = { 1, 2, 3 };
            items[position] = double.NaN;
            float[] singles = Array.ConvertAll(items, item => (float) item);

            Assert.Equal((double.NaN, double.NaN), items.MinMax());
            Assert.Equal((double.NaN, double.NaN), items.MinMax(item => item));
            Assert.Equal((double.NaN, double.NaN), items.Select(item => (double?) item).MinMax());
            Assert.Equal((double.NaN, double.NaN), items.MinMax(item => (double?) item));
            Assert.Equal((float.NaN, float.NaN), singles.MinMax());
            Assert.Equal((float.NaN, float.NaN), singles.MinMax(item => (float?) item));
        }
    }

    [Fact]
    public void MinMax_OnlyNullItems_GivesNoLimits()
    {
        Assert.Equal((null, null), new int?[] { null, null }.MinMax());
        Assert.Equal((null, null), new[] { 1, 2 }.MinMax(_ => (int?) null));
        Assert.Equal((2, 3), new int?[] { null, 3, null, 2 }.MinMax());
    }

    [Fact]
    public void MaxBy_EqualKeys_ReturnsTheFirstItem()
    {
        (int Key, string Name)[] items = { (1, "a"), (2, "b"), (2, "c"), (1, "d") };

        Assert.Equal("b", EnumerableExtensions.MaxBy(items, item => item.Key).Name);
        Assert.Equal("a", EnumerableExtensions.MinBy(items, item => item.Key).Name);
    }

    [Fact]
    public void ToSingleString_LongText_KeepsEachItem()
    {
        // The text is longer than the first buffer.
        string[] items = Enumerable.Range(0, 300).Select(number => $"item {number}").ToArray();

        Assert.Equal(string.Join("--", items), items.ToSingleString("none", "--", item => item));
        Assert.Equal(string.Join(", ", items.Select(item => $"'{item}'")), items.ToSingleString());
    }

    [Fact]
    public void ToSingleString_NullPartsOfTheText_AreEmpty()
    {
        string?[] items = { null, "a", null };

        Assert.Equal(", 'a', ", items.ToSingleString());
        Assert.Equal("'a'", items.ToSingleString("none", "'", item => item!));
        Assert.Equal("a", items.ToSingleString("none", separator: null, item => item!));
        Assert.Equal(string.Empty, new[] { 1 }.ToSingleString("none", ", ", _ => null!));
    }

    private static (int, int) MinMaxOf(IEnumerable<int> source) => source.MinMax();

    private static IEnumerable<IEnumerable<T>> GetShapes<T>(T[] items)
    {
        yield return items;
        yield return items.ToList();
        yield return new Collection<T>(items);
        yield return new Queue<T>(items);
        yield return items.Where(_ => true);
    }

    private sealed class ReversedList : List<int>, IEnumerable<int>
    {
        public int Enumerations { get; private set; }

        public ReversedList()
        {
        }

        public ReversedList(IEnumerable<int> items)
            : base(items)
        {
        }

        IEnumerator<int> IEnumerable<int>.GetEnumerator()
        {
            ++Enumerations;
            for (int i = Count - 1; i >= 0; --i) yield return this[i];
        }
    }
}
