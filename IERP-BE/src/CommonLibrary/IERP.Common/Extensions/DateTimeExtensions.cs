using System.Globalization;
using IERP.Common.Constants;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace IERP.Common.Extensions
{
    public static class DateTimeExtensions
    {
        public static DateTime FromUnixTimeStamp(this long unixTimeStamp)
        {
            DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            return origin.AddSeconds(unixTimeStamp);
        }

        public static DateTime? FromUnixTimeStamp(this long? unixTimeStamp)
        {
            return unixTimeStamp >= -6847786800 ? FromUnixTimeStamp(unixTimeStamp.Value) : (DateTime?)null;
        }

        public static long? ToSecondsTimestamp(this DateTime? date)
        {
            if (date == null)
                return null;

            return ToSecondsTimestamp((DateTime)date);
        }

        public static long? ToSecondsTimestamp(this DateTime date)
        {
            if (date.Year == 9999)
            {
                return null;
            }
            var unixTimeStamp = (date - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).TotalSeconds;
            return (long)unixTimeStamp;
        }

        public static double DateDiff(this DateTime fromDate, DateTime toDate)
        {
            TimeSpan ts = toDate - fromDate;
            return ts.TotalDays;
        }

        public static DateTime LocalToUtcTime(this DateTime date)
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(date, TimeZoneInfo.Local.Id, TimeZoneInfo.Utc.Id);
        }

        public static DateTime UtcToLocalTime(this DateTime date)
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(date, TimeZoneInfo.Utc.Id, TimeZoneInfo.Local.Id);
        }


        public static string? ToIso8601String(this DateTime? date)
        {
            if (date == null)
                return null;

            return ToIso8601String((DateTime)date);
        }

        public static string? ToIso8601String(this DateTime date)
        {
            return date.ToString(CommonConstants.DateTimeISO8601StringFormat);
        }

        public static DateTime? FromIso8601String(this string strIsoDateTime)
        {
            if (strIsoDateTime.IsNullOrWhiteSpace())
                return null;

            return DateTime.ParseExact(strIsoDateTime, CommonConstants.DateTimeISO8601StringFormat, CultureInfo.CurrentCulture, DateTimeStyles.None);
        }

        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
            return dt.AddDays(-1 * diff).Date;
        }

        public static string ToString(this DateTime? date, string format)
        {
            if (date == null)
                return string.Empty;
            return format.IsNullOrWhiteSpace() ? ((DateTime)date).ToString() : ((DateTime)date).ToString(format);
        }

        public static DateTime GetEndDateOfMonth(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, DateTime.DaysInMonth(date.Year, date.Month));
        }

        public static DateTime GetStartDateOfMonth(this DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        public static DateTime GetStartDateOfYear(this DateTime date)
        {
            return new DateTime(date.Year, 1, 1);
        }

        public static DateTime GetBeginOfUTCDate(this DateTime date, TimeZoneInfo fromTimeZoneInfo)
        {
            var timeZoneDate = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(date, TimeZoneInfo.Utc.Id, fromTimeZoneInfo.Id);
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                new DateTime(timeZoneDate.Year, timeZoneDate.Month, timeZoneDate.Day),
                fromTimeZoneInfo.Id,
                TimeZoneInfo.Utc.Id);
        }

        public static DateTime GetEndOfUTCDate(this DateTime date, TimeZoneInfo fromTimeZoneInfo)
        {
            var timeZoneDate = TimeZoneInfo.ConvertTimeBySystemTimeZoneId(date, TimeZoneInfo.Utc.Id, fromTimeZoneInfo.Id);
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(
                new DateTime(timeZoneDate.Year, timeZoneDate.Month, timeZoneDate.Day, 23, 59, 59, 997),
                fromTimeZoneInfo.Id,
                TimeZoneInfo.Utc.Id);
        }

        public static DateTime UtcToLocalTime(this DateTime date, TimeZoneInfo fromTimeZoneInfo)
        {
            return TimeZoneInfo.ConvertTimeBySystemTimeZoneId(date, TimeZoneInfo.Utc.Id, fromTimeZoneInfo.Id);
        }

        public static DateTime BeginDateOfYear(this DateTime originalDate) =>
            new DateTime(originalDate.Year, 1, 1);

        public static DateTime EndDateOfYear(this DateTime originalDate) =>
            new DateTime(originalDate.Year, 12, 31);

        public static DateTime BeginDateOfMonth(this DateTime originalDate) =>
            new DateTime(originalDate.Year, originalDate.Month, 1);

        public static DateTime EndDateOfMonth(this DateTime originalDate) =>
            new DateTime(originalDate.Year, originalDate.Month, DateTime.DaysInMonth(originalDate.Year, originalDate.Month));

        public static int WeekOfMonth(this DateTime originalDate)
        {
            originalDate = originalDate.Date;
            DateTime firstMonthDay = new DateTime(originalDate.Year, originalDate.Month, 1);
            DateTime firstMonthMonday = firstMonthDay.AddDays((DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            if (firstMonthMonday > originalDate)
            {
                firstMonthDay = firstMonthDay.AddMonths(-1);
                firstMonthMonday = firstMonthDay.AddDays((DayOfWeek.Monday + 7 - firstMonthDay.DayOfWeek) % 7);
            }
            return (originalDate - firstMonthMonday).Days / 7 + 1;
        }

        public static DateTime StartOfDay(this DateTime originalDate) => originalDate.Date;

        public static DateTime EndOfDay(this DateTime originalDate) => originalDate.Date.AddDays(1).AddTicks(-1);

        public static int WeekOfYear(this DateTime originalDate) =>
            CultureInfo.CurrentCulture.Calendar.GetWeekOfYear(originalDate, CalendarWeekRule.FirstDay, DayOfWeek.Monday);

        public static int WorkingDayOfWeek(this DateTime originalDate) => (int)(originalDate.DayOfWeek + 6) % 7 + 2;

        public static DateTime SetTime(this DateTime originalDate, int hour, int minute, int second = 0, int millisecond = 0) =>
            new(originalDate.Year, originalDate.Month, originalDate.Day, hour, minute, second, millisecond, originalDate.Kind);

        public static DateTime ToWorkingTime(this DateTime originalDate) =>
                new(originalDate.Year, originalDate.Month, originalDate.Day, originalDate.Hour, originalDate.Minute, 0, 0, originalDate.Kind);
    }
}
