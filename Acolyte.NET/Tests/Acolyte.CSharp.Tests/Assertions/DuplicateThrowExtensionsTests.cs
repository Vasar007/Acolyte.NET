using System;
using System.Collections.Generic;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class DuplicateThrowExtensionsTests
{
    public DuplicateThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfContainsDuplicates_WithDistinctItems_ShouldReturnTheInput()
    {
        // Arrange.
        int[] empty = [];
        string?[] values = ["one", null, "two"];

        // Act & Assert.
        Assert.Same(empty, empty.ThrowIfContainsDuplicates());
        Assert.Same(values, values.ThrowIfContainsDuplicates());
    }

    [Fact]
    public void ThrowIfContainsDuplicates_WithOneItem_ShouldPropagateTheComparerError()
    {
        // Arrange.
        int[] items = [1];
        var failure = new InvalidOperationException();
        var comparer = EqualityComparer<int>.Create(static (left, right) => left == right, _ => throw failure);

        // Act.
        var error = Assert.Throws<InvalidOperationException>(() => items.ThrowIfContainsDuplicates(comparer));

        // Assert.
        Assert.Same(failure, error);
    }

    [Fact]
    public void ThrowIfContainsDuplicates_AfterSetGrowth_ShouldReportTheFirstDuplicate()
    {
        // Arrange.
        string[] labels = ["one", "two", "three", "four", "five", "six", "seven", "eight", "ONE", "ten"];

        // Act.
        var error = Assert.Throws<ArgumentException>(
            nameof(labels),
            () => labels.ThrowIfContainsDuplicates(StringComparer.OrdinalIgnoreCase)
        );

        // Assert.
        Assert.Contains("index 8", error.Message);
    }

    [Fact]
    public void ThrowIfContainsDuplicates_WithUniqueItems_ShouldReadTheInputOnce()
    {
        // Arrange.
        int starts = 0;
        IEnumerable<int> ReadItems()
        {
            ++starts;
            yield return 2;
            yield return 1;
        }

        var items = ReadItems();

        // Act.
        var result = items.ThrowIfContainsDuplicates();

        // Assert.
        Assert.Same(items, result);
        Assert.Equal(1, starts);
    }

    [Fact]
    public void ThrowIfContainsDuplicates_WithRepeatedNull_ShouldReportTheInput()
    {
        // Arrange.
        string?[] items = [null, "one", null];

        // Act & Assert.
        Assert.Throws<ArgumentException>(nameof(items), () => items.ThrowIfContainsDuplicates());
        Assert.Throws<ArgumentException>(null, () => items.ThrowIfContainsDuplicates(null));
    }

    [Fact]
    public void ThrowIfContainsDuplicates_WithCustomComparer_ShouldUseItsEqualityRule()
    {
        // Arrange.
        string[] labels = ["one", "ONE"];
        const string name = "aliases";

        // Act & Assert.
        Assert.Same(labels, labels.ThrowIfContainsDuplicates());
        Assert.Same(labels, labels.ThrowIfContainsDuplicates(StringComparer.Ordinal));
        Assert.Throws<ArgumentException>(
            name,
            () => labels.ThrowIfContainsDuplicates(StringComparer.OrdinalIgnoreCase, name)
        );
    }

    [Fact]
    public void ThrowIfContainsDuplicates_WithBaseComparer_ShouldAcceptDerivedItems()
    {
        // Arrange.
        string[] labels = ["one", "one"];
        IEqualityComparer<object> comparer = EqualityComparer<object>.Default;

        // Act & Assert.
        Assert.Throws<ArgumentException>(nameof(labels), () => labels.ThrowIfContainsDuplicates(comparer));
    }

    [Fact]
    public void ThrowIfContainsDuplicates_WithDuplicate_ShouldStopAndDisposeTheIterator()
    {
        // Arrange.
        int starts = 0;
        bool disposed = false;
        IEnumerable<int> ReadItems()
        {
            ++starts;
            try
            {
                yield return 2;
                yield return 1;
                yield return 2;
                throw new InvalidOperationException("The guard read past the duplicate.");
            }
            finally
            {
                disposed = true;
            }
        }

        // Act.
        var error = Assert.Throws<ArgumentException>("ReadItems()", () => ReadItems().ThrowIfContainsDuplicates());

        // Assert.
        Assert.Equal(1, starts);
        Assert.True(disposed);
        Assert.Contains("index 2", error.Message);
    }

    [Fact]
    public void ThrowIfContainsDuplicates_WithNullInput_ShouldReportTheInvalidArgument()
    {
        // Arrange.
        IEnumerable<int>? missing = null;
        int[] items = [1];
        int[] empty = [];

        // Act & Assert.
        Assert.Throws<ArgumentNullException>(nameof(missing), () => missing.ThrowIfContainsDuplicates());
        Assert.Throws<ArgumentNullException>("data", () => missing.ThrowIfContainsDuplicates("data"));
        Assert.Throws<ArgumentNullException>("input", () => missing.ThrowIfContainsDuplicates(EqualityComparer<int>.Default, "input"));
        // Simulate a caller without nullable analysis.
        IEqualityComparer<int> comparer = null!;
        Assert.Throws<ArgumentNullException>("comparer", () => items.ThrowIfContainsDuplicates(comparer));
        Assert.Throws<ArgumentNullException>("comparer", () => empty.ThrowIfContainsDuplicates(comparer));
    }
}
