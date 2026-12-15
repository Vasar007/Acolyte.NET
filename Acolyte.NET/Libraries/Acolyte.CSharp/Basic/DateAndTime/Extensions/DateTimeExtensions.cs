using System;
using System.Globalization;

namespace Acolyte.Basic.DateAndTime
{
    /// <summary>
    /// Formats, rounds and compares dates and times.
    /// </summary>
    public static class DateTimeExtensions
    {
        private const double MsSqlTimeResolutionMs = 4.0;

        /// <summary>
        /// Formats the date and time with the current culture.
        /// </summary>
        /// <param name="dateTime">The date and time to format.</param>
        /// <returns>The text in the <see cref="DateTimeHelper.SimpleFormat" /> format.</returns>
        public static string ToSimpleString(this DateTime dateTime)
        {
            return dateTime.ToString(DateTimeHelper.SimpleFormat);
        }

        /// <summary>
        /// Converts the value to local time and formats it with the current culture.
        /// </summary>
        /// <param name="dateTime">The date and time to format.</param>
        /// <returns>The local date and time in the <see cref="DateTimeHelper.SimpleFormat" /> format.</returns>
        public static string ToLocalSimpleString(this DateTime dateTime)
        {
            return dateTime.ToLocalTime().ToSimpleString();
        }

        /// <summary>
        /// Drops all ticks after the last whole second.
        /// </summary>
        /// <param name="dt">The date and time to truncate.</param>
        /// <returns>The truncated value with its original kind.</returns>
        public static DateTime TrimMilliseconds(this DateTime dt)
        {
            long ticks = dt.Ticks - (dt.Ticks % TimeSpan.TicksPerSecond);
            return new DateTime(ticks, dt.Kind);
        }

        /// <summary>
        /// Converts UTC time obtained by remoting to UTC time on the local
        /// machine. It is necessary if the time was not specified
        /// <see cref="DateTimeKind.Utc" /> during the transfer.
        /// </summary>
        /// <param name="dateTime">"Local time" obtained by remoting.</param>
        /// <param name="localUtcOffset">
        /// UTC shift on the machine that gets the value by remoting.
        /// </param>
        /// <param name="remoteUtcOffset">
        /// UTC shift on the machine to which the value is transmitted by
        /// remoting.
        /// </param>
        /// <returns>Converted UTC time.</returns>
        public static DateTime TranslateRemotingFakeLocalTimeToUtc(
            this DateTime dateTime, TimeSpan localUtcOffset,
            TimeSpan remoteUtcOffset)
        {
            TimeSpan utcOffset = remoteUtcOffset - localUtcOffset;
            DateTime translatedTime = dateTime.Add(utcOffset);
            return new DateTime(translatedTime.Ticks, DateTimeKind.Utc);
        }

        /// <summary>
        /// Finds the absolute difference between two dates and times.
        /// </summary>
        /// <param name="self">The first date and time.</param>
        /// <param name="other">The second date and time.</param>
        /// <returns>The nonnegative difference between their tick counts.</returns>
        public static TimeSpan Duration(this DateTime self, DateTime other)
        {
            return (self - other).Duration();
        }

        /// <summary>
        /// Rounds a date and time up to a multiple of the interval.
        /// </summary>
        /// <param name="dt">The date and time to round.</param>
        /// <param name="d">The positive interval between boundaries, measured from the start of the calendar.</param>
        /// <returns>The next boundary, or the input if it lies on a boundary. The result retains the input kind.</returns>
        /// <exception cref="DivideByZeroException">
        /// The interval is zero.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// The next boundary exceeds the supported date range.
        /// </exception>
        public static DateTime RoundUp(this DateTime dt, TimeSpan d)
        {
            var delta = (d.Ticks - (dt.Ticks % d.Ticks)) % d.Ticks;
            return new DateTime(dt.Ticks + delta, dt.Kind);
        }

        /// <summary>
        /// Rounds a date and time down to a multiple of the interval.
        /// </summary>
        /// <param name="dt">The date and time to round.</param>
        /// <param name="d">The positive interval between boundaries, measured from the start of the calendar.</param>
        /// <returns>The previous boundary, or the input if it lies on a boundary. The result retains the input kind.</returns>
        /// <exception cref="DivideByZeroException">
        /// The interval is zero.
        /// </exception>
        public static DateTime RoundDown(this DateTime dt, TimeSpan d)
        {
            var delta = dt.Ticks % d.Ticks;
            return new DateTime(dt.Ticks - delta, dt.Kind);
        }

        /// <summary>
        /// Selects the greater tick count without a time zone conversion.
        /// </summary>
        /// <param name="dateTime1">The first date and time.</param>
        /// <param name="dateTime2">The second date and time.</param>
        /// <returns>A date and time with the greater tick count and an unspecified kind.</returns>
        public static DateTime Max(DateTime dateTime1, DateTime dateTime2)
        {
            return new DateTime(Math.Max(dateTime1.Ticks, dateTime2.Ticks));
        }

        /// <summary>
        /// Selects the later of the available dates and times.
        /// </summary>
        /// <param name="dateTime1">The first date and time.</param>
        /// <param name="dateTime2">The second date and time.</param>
        /// <returns>The only value, the later tick count with an unspecified kind, or <see langword="null" /> if both values are absent.</returns>
        public static DateTime? Max(DateTime? dateTime1, DateTime? dateTime2)
        {
            if (dateTime1 == null && dateTime2 == null)
            {
                return null;
            }

            if (dateTime1 == null)
            {
                return dateTime2;
            }

            if (dateTime2 == null)
            {
                return dateTime1;
            }

            return Max((DateTime) dateTime1, (DateTime) dateTime2);
        }

        /// <summary>
        /// Compares calendar dates without the time of day.
        /// </summary>
        /// <param name="dateTime1">The first date and time.</param>
        /// <param name="dateTime2">The second date and time.</param>
        /// <returns><see langword="true" /> if the years, months and days match.</returns>
        public static bool IsTheSameDay(DateTime dateTime1, DateTime dateTime2)
        {
            return dateTime1.Year == dateTime2.Year &&
                   dateTime1.Month == dateTime2.Month &&
                   dateTime1.Day == dateTime2.Day;
        }

        /// <summary>
        /// Compares times with a tolerance for SQL Server datetime precision.
        /// </summary>
        /// <param name="dateTime1">The first date and time.</param>
        /// <param name="dateTime2">The second date and time.</param>
        /// <returns><see langword="true" /> if the values differ by less than four milliseconds.</returns>
        public static bool IsTheSameTime(DateTime dateTime1, DateTime dateTime2)
        {
            // MSSQL DateTime has only a 3.3mS resolution.
            double msDelta = (dateTime1 - dateTime2).TotalMilliseconds;
            return Math.Abs(msDelta) < MsSqlTimeResolutionMs;
        }

        /// <summary>
        /// Compares the date and time through the seconds component.
        /// </summary>
        /// <param name="dateTime1">The first date and time.</param>
        /// <param name="dateTime2">The second date and time.</param>
        /// <returns><see langword="true" /> if both values fall in the same calendar second.</returns>
        public static bool IsTheSameTimeExcludeMs(DateTime dateTime1, DateTime dateTime2)
        {
            return dateTime1.Date == dateTime2.Date &&
                   dateTime1.Hour == dateTime2.Hour &&
                   dateTime1.Minute == dateTime2.Minute &&
                   dateTime1.Second == dateTime2.Second;
        }

        /// <summary>
        /// Compares two times with a tolerance for an earlier first value.
        /// </summary>
        /// <param name="dateTime1">The first date and time.</param>
        /// <param name="dateTime2">The second date and time.</param>
        /// <returns><see langword="true" /> if the first value is later than the second or less than four milliseconds earlier.</returns>
        public static bool IsTheSameOrGreaterTime(DateTime dateTime1, DateTime dateTime2)
        {
            if (dateTime1 > dateTime2)
            {
                return true;
            }

            return IsTheSameTime(dateTime1, dateTime2);
        }

        /// <summary>
        /// Compares the elapsed time even across a second boundary.
        /// </summary>
        /// <param name="dateTime1">The first date and time.</param>
        /// <param name="dateTime2">The second date and time.</param>
        /// <returns><see langword="true" /> if the absolute difference is less than one second.</returns>
        public static bool IsTheSameTimeExcludeMilliseconds(DateTime dateTime1, DateTime dateTime2)
        {
            double deltaSeconds = (dateTime1 - dateTime2).TotalSeconds;
            return Math.Abs(deltaSeconds) < 1.0;
        }

        /// <summary>
        /// Reconstructs a date and time to whole seconds.
        /// </summary>
        /// <param name="time">The date and time to truncate.</param>
        /// <returns>The same date, time and kind with no fractional seconds.</returns>
        public static DateTime GetDateTimeWithoutMilliseconds(DateTime time)
        {
            return new DateTime(time.Year, time.Month, time.Day, time.Hour, time.Minute, time.Second, 0, time.Kind);
        }

        /// <summary>
        /// Compares the hour and minute components only.
        /// </summary>
        /// <param name="dateTime">The date and time to examine.</param>
        /// <param name="time">The interval whose hours and minutes supply the time of day.</param>
        /// <returns><see langword="true" /> if the hour and minute components match.</returns>
        public static bool IsDayTime(DateTime dateTime, TimeSpan time)
        {
            return dateTime.Hour == time.Hours && dateTime.Minute == time.Minutes;
        }

        /// <summary>
        /// Formats the date and time with the invariant culture.
        /// </summary>
        /// <param name="value">The date and time to format.</param>
        /// <returns>The text in the general date and time format.</returns>
        public static string ToInvariantCultureString(this DateTime value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Formats the date with the invariant culture.
        /// </summary>
        /// <param name="value">The date and time to format.</param>
        /// <returns>The short date without the time of day.</returns>
        public static string ToInvariantShortDateString(this DateTime value)
        {
            return value.ToString("d", CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Subtracts the whole milliseconds within the current second.
        /// </summary>
        /// <param name="dateTime">The date and time to truncate.</param>
        /// <returns>The date and time with any fraction of a millisecond intact.</returns>
        public static DateTime GetWithoutMilliseconds(DateTime dateTime)
        {
            return dateTime.AddMilliseconds(-dateTime.Millisecond);
        }
    }
}
