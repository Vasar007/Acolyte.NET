using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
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
    public void Guards_WithExplicitNullName_ShouldLeaveTheNameUnset()
    {
        // Arrange.
        string? name = null;
        const string valid = "user";

        // Act & Assert.
        Assert.Same(valid, valid.ThrowIfNull(paramName: null));
        Assert.Throws<ArgumentNullException>(null, () => name.ThrowIfNull(paramName: null));
        Assert.Throws<ArgumentNullException>(null, () => name.ThrowIfNullDiscard(paramName: null));
        Assert.Throws<ArgumentNullException>(null, () => name.ThrowIfNullValue(null, false));
        Assert.Throws<ArgumentException>(null, () => " ".ThrowIfNullOrWhiteSpace(null));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => 3.ThrowIfValueIsOutOfRange(null, 0, 2));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => 3.ThrowIfValueIsOutOfRange(0, 2, expression: null));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => ((DayOfWeek) 7).ThrowIfUndefined(null, false));
    }

    [Fact]
    public async Task ThrowIfNullDiscard_InAsyncMethod_ShouldAllowAwaitingTheOriginalTask()
    {
        // Arrange.
        const int expected = 42;
        Task<int>? pending = Task.FromResult(expected);

        // Act.
        pending.ThrowIfNullDiscard();

        // Assert.
        Assert.Equal(expected, await pending);
    }

    [Fact]
    public void CallerExpressions_ShouldHaveANullDefault()
    {
        bool foundCallerExpression = false;
        foreach (var method in typeof(ThrowsExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static))
        {
            var parameters = method.GetParameters();
            foreach (var parameter in parameters)
            {
                var attribute = parameter.GetCustomAttribute<CallerArgumentExpressionAttribute>();
                if (attribute is null) continue;

                foundCallerExpression = true;
                var expected = method.Name == nameof(ThrowsExtensions.EnsurePeriodIsValidTill)
                    ? "end"
                    : parameters[0].Name;
                Assert.Equal(expected, attribute.ParameterName);
                Assert.True(parameter.HasDefaultValue);
                Assert.Null(parameter.DefaultValue);
            }
        }

        Assert.True(foundCallerExpression);
    }

    [Fact]
    public void ThrowIfNegative_ShouldReturnNonNegativeNumbersAndReportNegativeInputs()
    {
        // Arrange.
        const decimal amount = -1m;

        // Act & Assert.
        Assert.Equal(0, 0.ThrowIfNegative());
        Assert.Equal(1m, 1m.ThrowIfNegative());
        Assert.Throws<ArgumentOutOfRangeException>(nameof(amount), () => amount.ThrowIfNegative());
        Assert.Throws<ArgumentOutOfRangeException>(null, () => amount.ThrowIfNegative(null));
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
    public void StringGuards_WithNullInput_ShouldReportTheCallerName()
    {
        // Arrange.
        string? title = null;

        // Act & Assert.
        Assert.Throws<ArgumentNullException>(nameof(title), () => title.ThrowIfNullOrEmpty());
        Assert.Throws<ArgumentNullException>(nameof(title), () => title.ThrowIfNullOrWhiteSpace());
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
    public void ThrowIfValueIsOutOfRange_WithOmittedName_ShouldReportTheInput()
    {
        // Arrange.
        const int count = 11;
        const string key = "Z";

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(count), () => count.ThrowIfValueIsOutOfRange(0, 10));
        Assert.Throws<ArgumentOutOfRangeException>(nameof(count), () => count.ThrowIfValueIsOutOfRange(12, 20));
        Assert.Equal(count, count.ThrowIfValueIsOutOfRange(count, count));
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
