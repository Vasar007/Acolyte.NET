using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Acolyte.Assertions;
using Acolyte.Common;
using Acolyte.Exceptions;
using Xunit;

namespace Acolyte.Tests.Common;

public sealed class SmallHelpersTests
{
    public SmallHelpersTests()
    {
    }

    [Fact]
    public void ExpendableFormatString_SeveralCalls_AddsTheArgumentsToTheInitialOnes()
    {
        var format = new ExpendableFormatString("{0}-{1}-{2}", "a");

        Assert.Equal("a-1-2", format.Format(1, 2));
        Assert.Equal("a-x-y", format.Format(new[] { "x", "y" }.AsEnumerable()));
        Assert.Throws<FormatException>(() => format.Format(1));
    }

    [Fact]
    public void HasFlag_IntegerTypes_FindsACommonBit()
    {
        Assert.True(ConvertibleExtensions.HasFlag(6, 2));
        Assert.False(ConvertibleExtensions.HasFlag(6, 1));
        Assert.True(ConvertibleExtensions.HasFlag(long.MinValue, long.MinValue));
        Assert.True(ConvertibleExtensions.HasFlag(ulong.MaxValue, 1UL << 63));
        Assert.True(ConvertibleExtensions.HasFlag((sbyte) -128, (sbyte) -1));
        Assert.Throws<NotSupportedException>(() => ConvertibleExtensions.HasFlag(1.0, 1.0));
    }

    [Fact]
    public void MakeUniqueFromHash_NegativeHash_IgnoresTheCulture()
    {
        var culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = new CultureInfo("") { NumberFormat = { NegativeSign = "~" } };
        string name = NameGenerator.MakeUniqueFromHash("p", -5);
        CultureInfo.CurrentCulture = culture;

        Assert.Equal("p-5", name);
        Assert.Equal("-5", NameGenerator.MakeUniqueFromHash(null, -5));
    }

    [Fact]
    public void MultipleArgumentException_Names_AppearInTheMessage()
    {
        var inner = new FormatException();

        Assert.Equal("Bad (Parameters: 'a', 'b')", new MultipleArgumentException("Bad", "a", "b").Message);
        var exception = new MultipleArgumentException("Bad", inner, new[] { "a" }.AsEnumerable());
        Assert.Equal("Bad (Parameters: 'a')", exception.Message);
        Assert.Same(inner, exception.InnerException);
    }

    [Fact]
    public void Rethrow_CaughtException_KeepsTheFirstStackFrame()
    {
        var original = Record.Exception(ThrowOriginal)!;

        var again = Assert.Throws<FormatException>(() => original.Rethrow());

        Assert.Same(original, again);
        Assert.Contains(nameof(ThrowOriginal), again.StackTrace);
    }

    [Fact]
    public void ThrowIfFaulted_TaskStates_AcceptsOnlyCompletedTasksWithoutAFailure()
    {
        var failure = new FormatException();

        Assert.Same(Task.CompletedTask, Task.CompletedTask.ThrowIfFaulted());
        Assert.Throws<ArgumentException>(() => Inspect(new TaskCompletionSource().Task));
        var exception = Assert.Throws<TaskFaultedException>(() => Inspect(Task.FromException(failure)));
        Assert.Same(failure, Assert.IsType<AggregateException>(exception.InnerException).InnerException);
    }

    private static void Inspect(Task task)
    {
        _ = task.ThrowIfFaulted();
    }

    private static void ThrowOriginal() => throw new FormatException();
}
