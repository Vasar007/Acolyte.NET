using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Acolyte.Linq;
using Xunit;

namespace Acolyte.Tests.Linq.ForEachAsync;

/// <summary>
/// The cases that need no separate run for each overload.
/// </summary>
public sealed class ParallelLoopFailureTests
{
    public ParallelLoopFailureTests()
    {
    }

    [Fact]
    public async Task ParallelForEachAsync_SourceCannotStart_FailsTheReturnedTask()
    {
        var task = new BrokenSource().ParallelForEachAsync(_ => { });
        var safeTask = new BrokenSource().SafeParallelForEachAsync(_ => { });

        await Assert.ThrowsAsync<NotSupportedException>(() => task);
        await Assert.ThrowsAsync<NotSupportedException>(() => safeTask);
    }

    [Fact]
    public async Task ParallelForEachAsync_SourceAndCallbacksFail_KeepsAllFailuresInTheTask()
    {
        static IEnumerable<string> GetItems()
        {
            yield return "1";
            yield return "2";
            throw new FormatException("source");
        }

        var task = GetItems().ParallelForEachAsync(item => throw new FormatException(item));

        await Assert.ThrowsAsync<FormatException>(() => task);

        string[] messages = task.Exception!.InnerExceptions.Select(error => error.Message).ToArray();
        Assert.Equal("source", messages[0]);
        Assert.Equal(["1", "2"], messages[1..].Order());
    }

    [Fact]
    public async Task ParallelForEachAsync_TwoCallbacksFail_KeepsBothFailuresInTheTask()
    {
        var task = new[] { 1, 2 }.ParallelForEachAsync(item => throw new FormatException(item.ToString()));

        await Assert.ThrowsAsync<FormatException>(() => task);

        Assert.Equal(["1", "2"], task.Exception!.InnerExceptions.Select(error => error.Message).Order());
    }
}
