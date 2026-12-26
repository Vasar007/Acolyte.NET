using System;
using Acolyte.Common.Monads;
using Xunit;

namespace Acolyte.Tests.Common.Monads;

public sealed class MonadExtensionsTests
{
    private const string Text = "text";
    private const string NoText = "none";
    private const string Function = "func";
    private const int Fallback = 9;

    public MonadExtensionsTests()
    {
    }

    [Fact]
    public void With_Value_CallsTheFunction()
    {
        int? number = 3;

        Assert.Equal(4, Text.With(text => text.Length));
        Assert.Equal(4, Text.With(text => text.Length, Fallback));
        Assert.Equal(4, number.With(value => value + 1));
        Assert.Equal(4, number.With(value => value + 1, Fallback));
    }

    [Fact]
    public void With_Null_ReturnsTheFallback()
    {
        string? missingText = null;
        int? missingNumber = null;

        Assert.Equal(0, missingText.With(text => text.Length));
        Assert.Equal(Fallback, missingText.With(text => text.Length, Fallback));
        Assert.Equal(0, missingNumber.With(value => value + 1));
        Assert.Equal(Fallback, missingNumber.With(value => value + 1, Fallback));
    }

    [Fact]
    public void ApplyIf_Condition_SelectsTheFunctionOrTheFallback()
    {
        Assert.Equal(6, 3.ApplyIf(true, value => value * 2));
        Assert.Equal(3, 3.ApplyIf(false, value => value * 2));
        Assert.Equal(6, 3.ApplyIf(value => value == 3, value => value * 2));
        Assert.Equal(3, 3.ApplyIf(value => value != 3, value => value * 2));
        Assert.Equal("3", 3.ApplyIf(true, value => value.ToString(), NoText));
        Assert.Equal(NoText, 3.ApplyIf(false, value => value.ToString(), NoText));
        Assert.Equal("3", 3.ApplyIf(value => value == 3, value => value.ToString(), NoText));
        Assert.Equal(NoText, 3.ApplyIf(value => value != 3, value => value.ToString(), NoText));
    }

    [Fact]
    public void NullFunction_UnusedBranch_IsRejected()
    {
        // A mistake must not stay hidden until the first call that needs the function.
        string? missing = null;
        int? missingNumber = null;

        Assert.Throws<ArgumentNullException>(Function, () => missing.With((Func<string, int>) null!));
        Assert.Throws<ArgumentNullException>(Function, () => missing.With((Func<string, int>) null!, Fallback));
        Assert.Throws<ArgumentNullException>(Function, () => missingNumber.With((Func<int, int>) null!));
        Assert.Throws<ArgumentNullException>(Function, () => missingNumber.With((Func<int, int>) null!, Fallback));
        Assert.Throws<ArgumentNullException>(Function, () => 3.ApplyIf(false, (Func<int, int>) null!));
        Assert.Throws<ArgumentNullException>(Function, () => 3.ApplyIf(_ => false, (Func<int, int>) null!));
        Assert.Throws<ArgumentNullException>(Function, () => 3.ApplyIf(false, (Func<int, string>) null!, NoText));
        Assert.Throws<ArgumentNullException>(
            "condition", () => 3.ApplyIf((Func<int, bool>) null!, value => value.ToString(), NoText)
        );
    }

    [Fact]
    public void To_NullForAValueType_ReportsTheFailedCast()
    {
        var error = Assert.Throws<InvalidCastException>(() => ((object?) null).To<int>());

        Assert.Contains("Int32", error.Message);
        Assert.Null(((object?) null).To<int?>());
        Assert.Null(((object?) null).To<string>());
    }
}
