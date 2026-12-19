using System;
using System.Collections.Generic;
using System.IO;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class CallerArgumentExpressionTests
{
    public CallerArgumentExpressionTests()
    {
    }

    [Fact]
    public void NullGuards_WithIndexedInput_ShouldReportTheFullExpression()
    {
        // Arrange.
        string?[] names = [null];
        const string expression = "names[0]";

        // Act & Assert.
        Assert.Throws<ArgumentNullException>(expression, () => names[0].ThrowIfNull());
        Assert.Throws<ArgumentNullException>(expression, () => names[0].ThrowIfNullDiscard());
        Assert.Throws<ArgumentNullException>(expression, () => names[0].ThrowIfNullValue());
    }

    [Fact]
    public void ThrowIfNull_WithExplicitName_ShouldReportThatName()
    {
        // Arrange.
        string? name = null;
        const string label = "user";

        // Act & Assert.
        Assert.Throws<ArgumentNullException>(label, () => name.ThrowIfNull(paramName: label));
    }

    [Fact]
    public void ThrowIfNull_WithExplicitNullName_ShouldRejectTheName()
    {
        // Arrange.
        const string name = "user";

        // Act & Assert.
        // Pass null to test callers without nullable analysis.
        Assert.Throws<ArgumentNullException>("paramName", () => name.ThrowIfNull(null!));
    }

    [Fact]
    public void ThrowIfNullValue_WithPureValueCheck_ShouldReportTheInput()
    {
        // Arrange.
        const int count = 1;

        // Act & Assert.
        Assert.Throws<ArgumentException>(nameof(count), () => count.ThrowIfNullValue(assertOnPureValueTypes: true));
    }

    [Fact]
    public void StringGuards_WithOmittedName_ShouldReportTheInput()
    {
        // Arrange.
        const string title = "";
        const string description = " ";

        // Act & Assert.
        Assert.Throws<ArgumentException>(nameof(title), () => title.ThrowIfNullOrEmpty());
        Assert.Throws<ArgumentException>(nameof(description), () => description.ThrowIfNullOrWhiteSpace());
    }

    [Fact]
    public void ThrowIfEmpty_WithOmittedName_ShouldReportTheGuid()
    {
        // Arrange.
        var id = Guid.Empty;

        // Act & Assert.
        Assert.Throws<ArgumentException>(nameof(id), () => id.ThrowIfEmpty());
    }

    [Fact]
    public void ThrowIfUndefined_WithOmittedName_ShouldReportTheEnum()
    {
        // Arrange.
        var day = (DayOfWeek) 7;
        var access = (FileAccess) 8;

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(day), () => day.ThrowIfUndefined());
        Assert.Throws<ArgumentOutOfRangeException>(nameof(access), () => access.ThrowIfUndefined(assertOnFlags: true));
    }

    [Fact]
    public void ThrowIfValueIsOutOfRange_WithOmittedName_ShouldReportTheInput()
    {
        // Arrange.
        const int count = 11;
        const string key = "Z";

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(count), () => count.ThrowIfValueIsOutOfRange(0, 10));
        Assert.Throws<ArgumentOutOfRangeException>(
            nameof(key),
            () => key.ThrowIfValueIsOutOfRange("a", "z", StringComparer.Ordinal)
        );
    }

    [Fact]
    public void ThrowIfValueIsOutOfRange_WithCustomComparer_ShouldUseItsEqualityRule()
    {
        const string key = "a";

        var result = key.ThrowIfValueIsOutOfRange("A", "A", StringComparer.OrdinalIgnoreCase);

        Assert.Equal(key, result);
    }

    [Fact]
    public void ThrowIfValueIsOutOfRange_WithNullValue_ShouldReportTheInput()
    {
        // Simulate a caller without nullable analysis.
        string missing = null!;

        Assert.Throws<ArgumentNullException>(nameof(missing), () => missing.ThrowIfValueIsOutOfRange("a", "m"));
    }

    [Fact]
    public void ThrowIfValueIsOutOfRange_WithObjectAndNamedComparer_ShouldTreatBothStringsAsBounds()
    {
        object key = "a";

        var result = key.ThrowIfValueIsOutOfRange("a", "m", comparer: Comparer<object>.Default);

        Assert.Same(key, result);
    }

    [Fact]
    public void ThrowIfValueIsOutOfRange_WithStringArguments_ShouldKeepTheOriginalOrder()
    {
        // Arrange.
        const string token = "z";
        const string label = "key";

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(label, () => token.ThrowIfValueIsOutOfRange(label, "a", "m"));
        Assert.Throws<ArgumentOutOfRangeException>(label, () => token.ThrowIfValueIsOutOfRange("a", "m", expression: label));
        Assert.Throws<ArgumentOutOfRangeException>(nameof(token), () => token.ThrowIfValueIsOutOfRange("a", "m"));
    }
}
