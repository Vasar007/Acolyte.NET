using System;
using Acolyte.Basic.DateAndTime;
using Xunit;

namespace Acolyte.Tests.Basic.DateAndTime;

public sealed class DateTimeExtensionsTests
{
    private static readonly DateTime Midnight = new(2024, 2, 29, 0, 0, 0, DateTimeKind.Utc);
    private static readonly TimeSpan OneTick = TimeSpan.FromTicks(1);

    public DateTimeExtensionsTests()
    {
    }

    [Fact]
    public void IsTheSameDay_DayBorders_IgnoresTheTimeAndTheKind()
    {
        DateTime lastTick = Midnight.AddDays(1) - OneTick;

        Assert.True(DateTimeExtensions.IsTheSameDay(Midnight, lastTick));
        Assert.True(DateTimeExtensions.IsTheSameDay(Midnight, DateTime.SpecifyKind(lastTick, DateTimeKind.Local)));
        Assert.False(DateTimeExtensions.IsTheSameDay(Midnight, Midnight - OneTick));
        Assert.False(DateTimeExtensions.IsTheSameDay(Midnight, Midnight.AddYears(1)));
        Assert.False(DateTimeExtensions.IsTheSameDay(Midnight, Midnight.AddMonths(1)));
        // Unlike February 29, the next day exists in each year.
        Assert.False(DateTimeExtensions.IsTheSameDay(Midnight.AddDays(1), Midnight.AddDays(1).AddYears(1)));
    }

    [Fact]
    public void IsTheSameTimeExcludeMs_SecondBorders_ComparesTheCalendarSecond()
    {
        DateTime lastTick = Midnight.AddSeconds(1) - OneTick;

        Assert.True(DateTimeExtensions.IsTheSameTimeExcludeMs(Midnight, lastTick));
        // The values differ by one tick, but they belong to different seconds.
        Assert.False(DateTimeExtensions.IsTheSameTimeExcludeMs(lastTick, Midnight.AddSeconds(1)));
        Assert.False(DateTimeExtensions.IsTheSameTimeExcludeMs(Midnight, Midnight.AddMinutes(1)));
        Assert.False(DateTimeExtensions.IsTheSameTimeExcludeMs(Midnight, Midnight.AddHours(1)));
        Assert.False(DateTimeExtensions.IsTheSameTimeExcludeMs(Midnight, Midnight.AddDays(1)));
    }

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void GetDateTimeWithoutMilliseconds_FractionOfASecond_KeepsTheSecondAndTheKind(DateTimeKind kind)
    {
        var time = DateTime.SpecifyKind(Midnight.AddSeconds(59) + TimeSpan.FromTicks(9_999_999), kind);

        DateTime result = DateTimeExtensions.GetDateTimeWithoutMilliseconds(time);

        Assert.Equal(Midnight.AddSeconds(59).Ticks, result.Ticks);
        Assert.Equal(kind, result.Kind);
    }
}
