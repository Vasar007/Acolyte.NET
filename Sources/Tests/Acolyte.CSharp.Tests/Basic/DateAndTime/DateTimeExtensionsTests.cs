using System;
using System.Runtime.CompilerServices;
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

    [Fact]
    public void Rounding_RepeatedLocalHour_KeepsTheSamePassOfTheHour()
    {
        // The end of daylight saving time repeats an hour. The two highest bits mark its first pass in local time.
        const ulong firstPass = 0xC000_0000_0000_0000;
        ulong second = (ulong) Midnight.Ticks | firstPass;
        var time = Unsafe.BitCast<ulong, DateTime>(second + 1);
        var interval = TimeSpan.FromSeconds(1);

        Assert.Equal(DateTimeKind.Local, time.Kind);
        Assert.Equal(second, Unsafe.BitCast<DateTime, ulong>(time.TrimMilliseconds()));
        Assert.Equal(second, Unsafe.BitCast<DateTime, ulong>(DateTimeExtensions.GetDateTimeWithoutMilliseconds(time)));
        Assert.Equal(second, Unsafe.BitCast<DateTime, ulong>(time.RoundDown(interval)));
        Assert.Equal(second + (ulong) TimeSpan.TicksPerSecond, Unsafe.BitCast<DateTime, ulong>(time.RoundUp(interval)));
    }

    [Theory]
    [InlineData(DateTimeKind.Utc)]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Rounding_Boundary_ReturnsTheInput(DateTimeKind kind)
    {
        var time = DateTime.SpecifyKind(Midnight, kind);
        var interval = TimeSpan.FromMinutes(15);

        Assert.Equal(time, time.RoundUp(interval));
        Assert.Equal(time, time.RoundDown(interval));
        Assert.Equal(time + interval, (time + OneTick).RoundUp(interval));
        Assert.Equal(time, (time + interval - OneTick).RoundDown(interval));
        Assert.Equal(kind, (time + OneTick).RoundUp(interval).Kind);
        Assert.Equal(kind, (time + OneTick).RoundDown(interval).Kind);
        Assert.Throws<ArgumentOutOfRangeException>(() => DateTime.MaxValue.RoundUp(interval));
    }

    [Fact]
    public void Max_TwoDates_ReturnsTheLargerOneWithItsKind()
    {
        var local = DateTime.SpecifyKind(Midnight, DateTimeKind.Local);
        var later = Midnight + OneTick;

        AssertSame(later, DateTimeExtensions.Max(Midnight, later));
        AssertSame(later, DateTimeExtensions.Max(later, Midnight));
        AssertSame(local, DateTimeExtensions.Max(local, Midnight));
        AssertSame(Midnight, DateTimeExtensions.Max((DateTime?) Midnight, local)!.Value);

        static void AssertSame(DateTime expected, DateTime actual)
        {
            Assert.Equal(expected, actual);
            Assert.Equal(expected.Kind, actual.Kind);
        }
    }
}
