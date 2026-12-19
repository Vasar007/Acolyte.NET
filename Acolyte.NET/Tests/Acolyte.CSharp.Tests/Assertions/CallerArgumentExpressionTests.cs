using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class CallerArgumentExpressionTests
{
    public CallerArgumentExpressionTests()
    {
    }

    [Fact]
    public void CallerNames_ShouldDefaultToNullInThePublicApi()
    {
        foreach (var method in typeof(ThrowsExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            var parameters = method.GetParameters();
            foreach (var parameter in parameters)
            {
                var attribute = parameter.GetCustomAttribute<CallerArgumentExpressionAttribute>();
                if (parameter.Name != "paramName" && attribute is null) continue;

                Assert.NotNull(attribute);

                Assert.Equal(parameters[0].Name, attribute.ParameterName);
                Assert.Equal("paramName", parameter.Name);
                Assert.True(parameter.HasDefaultValue);
                Assert.Null(parameter.DefaultValue);
            }
        }
    }

    [Fact]
    public void NullGuards_WithIndexedInput_ShouldReportTheFullExpression()
    {
        // Arrange.
        string?[] names = [null];
        const string expression = "names[0]";

        // Act & Assert.
        Assert.Throws<ArgumentNullException>(expression, () => names[0].ThrowIfNull());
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
    public void Guards_WithExplicitNullName_ShouldLeaveTheNameUnset()
    {
        // Arrange.
        string? name = null;

        // Act & Assert.
        Assert.Equal("user", "user".ThrowIfNull(paramName: null));
        Assert.Throws<ArgumentNullException>(null, () => name.ThrowIfNull(paramName: null));
        Assert.Throws<ArgumentException>(null, () => " ".ThrowIfNullOrWhiteSpace(paramName: null));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => 3.ThrowIfOutOfRange(0, 2, paramName: null));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => Guid.Empty.ThrowIfEmpty(paramName: null));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => ((DayOfWeek) 7).ThrowIfUndefined(paramName: null));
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
        Assert.Throws<ArgumentOutOfRangeException>(nameof(id), () => id.ThrowIfEmpty());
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
    public void ThrowIfOutOfRange_WithOmittedName_ShouldReportTheInput()
    {
        // Arrange.
        const int count = 11;
        const string key = "Z";

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(count), () => count.ThrowIfOutOfRange(0, 10));
        Assert.Throws<ArgumentOutOfRangeException>(nameof(count), () => count.ThrowIfOutOfRange(12, 20));
        Assert.Equal(count, count.ThrowIfOutOfRange(count, count));
        Assert.Throws<ArgumentOutOfRangeException>(
            nameof(key),
            () => key.ThrowIfOutOfRange("a", "z", StringComparer.Ordinal)
        );
    }

    [Fact]
    public void ThrowIfOutOfRange_WithCustomComparer_ShouldUseItsEqualityRule()
    {
        const string key = "a";

        var result = key.ThrowIfOutOfRange("A", "A", StringComparer.OrdinalIgnoreCase);

        Assert.Equal(key, result);
    }

    [Fact]
    public void ThrowIfOutOfRange_WithNullValue_ShouldReportTheInput()
    {
        // Simulate a caller without nullable analysis.
        string missing = null!;

        Assert.Throws<ArgumentNullException>(nameof(missing), () => missing.ThrowIfOutOfRange("a", "m"));
    }

    [Fact]
    public void ThrowIfOutOfRange_WithObjectAndNamedComparer_ShouldTreatBothStringsAsBounds()
    {
        object key = "a";

        var result = key.ThrowIfOutOfRange("a", "m", comparer: Comparer<object>.Default);

        Assert.Same(key, result);
    }

    [Fact]
    public void ThrowIfOutOfRange_WithStringArguments_ShouldTakeTheNameLast()
    {
        // Arrange.
        const string token = "z";
        const string label = "key";

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(label, () => token.ThrowIfOutOfRange("a", "m", label));
        Assert.Throws<ArgumentOutOfRangeException>(label, () => token.ThrowIfOutOfRange("a", "m", paramName: label));
        Assert.Throws<ArgumentOutOfRangeException>(nameof(token), () => token.ThrowIfOutOfRange("a", "m"));
    }
}
