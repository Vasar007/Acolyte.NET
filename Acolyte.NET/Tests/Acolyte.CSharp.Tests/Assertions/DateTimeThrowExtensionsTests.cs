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

    [Fact]
    public void NullableDateGuards_ForMissingDate_ShouldStillValidateTheRequestedKind()
    {
        // Arrange.
        DateTime? timestamp = null;
        var invalidKind = (DateTimeKind) 42;

        // Act & Assert.
        Assert.Null(timestamp.ThrowIfNotKind(DateTimeKind.Unspecified));
        Assert.Null(timestamp.ThrowIfNotLocal());
        Assert.Null(timestamp.ThrowIfNotUtc());
        Assert.Throws<ArgumentOutOfRangeException>("kind", () => timestamp.ThrowIfNotKind(invalidKind));
    }

    [Fact]
    public void NullableDateGuards_ForSuppliedDates_ShouldPreserveTheValueAndReportTheInput()
    {
        // Arrange.
        DateTime? utc = DateTime.UnixEpoch;
        DateTime? local = DateTime.SpecifyKind(utc.Value, DateTimeKind.Local);

        // Act & Assert.
        Assert.Equal(utc.Value.ToBinary(), utc.ThrowIfNotKind(DateTimeKind.Utc).Value.ToBinary());
        Assert.Equal(utc.Value.ToBinary(), utc.ThrowIfNotUtc().Value.ToBinary());
        Assert.Equal(local.Value.ToBinary(), local.ThrowIfNotLocal().Value.ToBinary());
        Assert.Throws<ArgumentException>(nameof(utc), () => utc.ThrowIfNotKind(DateTimeKind.Local));
        Assert.Throws<ArgumentException>(nameof(utc), () => utc.ThrowIfNotLocal());
        Assert.Throws<ArgumentException>(nameof(local), () => local.ThrowIfNotUtc());
        Assert.Throws<ArgumentException>(null, () => local.ThrowIfNotUtc(paramName: null));
    }

    [Fact]
    public void EnsurePeriodIsValidTill_ForMatchingKinds_ShouldAllowEqualOrLaterEnd()
    {
        // Arrange.
        var start = DateTime.UnixEpoch;
        var later = start.AddTicks(1);

        // Act & Assert.
        start.EnsurePeriodIsValidTill(start);
        start.EnsurePeriodIsValidTill(later);
    }

    [Fact]
    public void EnsurePeriodIsValidTill_ForEarlierEnd_ShouldReportTheEndExpression()
    {
        // Arrange.
        var start = DateTime.UnixEpoch;
        var deadline = start.AddTicks(-1);

        // Act & Assert.
        Assert.Throws<ArgumentOutOfRangeException>(nameof(deadline), () => start.EnsurePeriodIsValidTill(deadline));
        Assert.Throws<ArgumentOutOfRangeException>(null, () => start.EnsurePeriodIsValidTill(deadline, null));
    }

    [Fact]
    public void EnsurePeriodIsValidTill_ForEarlierEndOfDifferentKind_ShouldRejectTheKindFirst()
    {
        var start = DateTime.UnixEpoch;
        var earlier = DateTime.SpecifyKind(start.AddTicks(-1), DateTimeKind.Local);

        Assert.Throws<ArgumentException>(nameof(earlier), () => start.EnsurePeriodIsValidTill(earlier));
    }

    [Fact]
    public void EnsurePeriodIsValidTill_ForDifferentKinds_ShouldRejectEvenEqualTicks()
    {
        // Arrange.
        var start = DateTime.UnixEpoch;
        var deadline = DateTime.SpecifyKind(start, DateTimeKind.Local);
        const string label = "until";

        // Act & Assert.
        Assert.Throws<ArgumentException>(nameof(deadline), () => start.EnsurePeriodIsValidTill(deadline));
        Assert.Throws<ArgumentException>(label, () => start.EnsurePeriodIsValidTill(deadline, label));
    }
}
