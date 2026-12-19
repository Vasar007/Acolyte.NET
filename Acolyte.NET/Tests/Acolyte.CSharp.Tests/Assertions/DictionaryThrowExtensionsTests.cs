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
    public void DictionaryGuards_WithValidValues_ShouldReturnTheOriginalDictionary()
    {
        // Arrange.
        var names = new Dictionary<int, string> { [42] = "first" };

        // Act & Assert.
        Assert.Same(names, names.ThrowIfContainsNullValue());
        Assert.Same(names, names.ThrowIfContainsNull());
    }
}
