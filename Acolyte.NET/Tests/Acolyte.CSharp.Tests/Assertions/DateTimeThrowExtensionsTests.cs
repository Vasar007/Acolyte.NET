using System;
using Acolyte.Assertions;
using Xunit;

namespace Acolyte.Tests.Assertions;

public sealed class DateTimeThrowExtensionsTests
{
    public DateTimeThrowExtensionsTests()
    {
    }

    [Fact]
    public void ThrowIfNotKind_ForMatchingKinds_ShouldPreserveTheValueAndKind()
    {
        // Arrange.
        var utc = DateTime.UnixEpoch;
        var local = DateTime.SpecifyKind(utc, DateTimeKind.Local);
        var unspecified = DateTime.SpecifyKind(utc, DateTimeKind.Unspecified);

        // Act & Assert.
        Assert.Equal(utc.ToBinary(), utc.ThrowIfNotUtc().ToBinary());
        Assert.Equal(local.ToBinary(), local.ThrowIfNotLocal().ToBinary());
        Assert.Equal(unspecified.ToBinary(), unspecified.ThrowIfNotKind(DateTimeKind.Unspecified).ToBinary());
    }

    [Fact]
    public void ThrowIfNotKind_ForUndefinedKind_ShouldReportTheKind()
    {
        // Arrange.
        var kind = (DateTimeKind) 42;

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>("kind", () => DateTime.UnixEpoch.ThrowIfNotKind(kind));
    }

    [Fact]
    public void DateGuards_ForMismatchedKinds_ShouldReportTheCallerExpressionOrExplicitName()
    {
        // Arrange.
        var date = DateTime.SpecifyKind(DateTime.UnixEpoch, DateTimeKind.Unspecified);
        const string label = "start";

        // Act & Assert.
        Assert.Throws<ArgumentException>(nameof(date), () => date.ThrowIfNotKind(DateTimeKind.Local));
        Assert.Throws<ArgumentException>(nameof(date), () => date.ThrowIfNotLocal());
        Assert.Throws<ArgumentException>(nameof(date), () => date.ThrowIfNotUtc());
        Assert.Throws<ArgumentException>(label, () => date.ThrowIfNotUtc(label));
        Assert.Throws<ArgumentException>(null, () => date.ThrowIfNotLocal(paramName: null));
    }
}
