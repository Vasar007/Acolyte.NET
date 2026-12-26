using System;
using System.Collections.Generic;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class DictionaryThrowExtensionsTests
{
    public DictionaryThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfContainsNullValue_ForConcreteDictionary_ShouldReportTheInput()
    {
        // Arrange.
        var names = new Dictionary<int, string?> { [42] = null };

        // Act & Assert.
        Assert.Throws<ArgumentException>(nameof(names), () => names.ThrowIfContainsNullValue());
    }

    [Fact]
    public void ThrowIfContainsNull_ForDictionaryInterface_ShouldReportTheLabelAndPosition()
    {
        // Arrange.
        IDictionary<int, string?> names = new SortedDictionary<int, string?>
        {
            [10] = "first",
            [20] = null,
        };
        const string label = "aliases";

        // Act.
        var error = Assert.Throws<ArgumentException>(label, () => names.ThrowIfContainsNull(label));

        // Assert.
        Assert.Contains($"{label}[1]", error.Message);
    }

    [Fact]
    public void ThrowIfContainsNullValue_WithNullDictionaryAndFlag_ShouldReportTheCallerOrLabel()
    {
        // Arrange.
        Dictionary<int, string?>? names = null;
        const string label = "aliases";

        // Act & Assert.
        Assert.Throws<ArgumentNullException>(nameof(names), () => names.ThrowIfContainsNullValue(true));
        Assert.Throws<ArgumentNullException>(label, () => names.ThrowIfContainsNullValue(label, false));
    }

    [Fact]
    public void ThrowIfContainsNullValue_WithFlag_ShouldUseTheDictionaryValueType()
    {
        // Arrange.
        var counts = new Dictionary<int, int> { [1] = 2 };
        IReadOnlyDictionary<int, int> view = counts;
        var nullableCounts = new Dictionary<int, int?> { [1] = 2 };

        // Act & Assert.
        Assert.Same(counts, counts.ThrowIfContainsNullValue(false));
        Assert.Same(counts, view.ThrowIfContainsNullValue(false));
        Assert.Same(nullableCounts, nullableCounts.ThrowIfContainsNullValue(true));
        Assert.Throws<ArgumentException>(nameof(counts), () => counts.ThrowIfContainsNullValue(true));
        Assert.Throws<ArgumentException>("items", () => counts.ThrowIfContainsNullValue("items", true));
        Assert.Throws<ArgumentException>(nameof(view), () => view.ThrowIfContainsNullValue(true));
    }

    [Fact]
    public void ThrowIfContainsNullValue_WithNullName_ShouldStillReportThePosition()
    {
        // Arrange.
        var names = new Dictionary<int, string?> { [42] = null };

        // Act.
        var error = Assert.Throws<ArgumentException>(() => names.ThrowIfContainsNullValue(false, expression: null));

        // Assert.
        Assert.Null(error.ParamName);
        Assert.Contains("index 0", error.Message);
    }

    [Fact]
    public void DictionaryGuards_WithValidValues_ShouldReturnTheOriginalDictionary()
    {
        // Arrange.
        var names = new Dictionary<int, string> { [42] = "first" };

        // Act & Assert.
        Assert.Same(names, names.ThrowIfContainsNullValue());
        Assert.Same(names, names.ThrowIfContainsNull());
    }
}
