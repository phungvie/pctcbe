using IERP.Common.Extensions;

namespace IERP.Common.Helpers
{
    public class DateTimeHelper
    {
        public static IEnumerable<DateTime> DayOfRanges(DateTime startDate, DateTime endDate)
        {
            var calStartDate = startDate.StartOfDay();
            var calEndDate = endDate.StartOfDay();
            return Enumerable.Range(0, 1 + calEndDate.Subtract(calStartDate).Days).Select(offset => calStartDate.Date.AddDays(offset));
        }

        public static IEnumerable<(int Year, int Month, int WeekOfMonth)> WeekMonthOfRanges(DateTime startDate, DateTime endDate)
        {
            var beginOfStartDate = startDate.BeginDateOfMonth();
            var beginOfEndDate = endDate.BeginDateOfMonth();
            while (beginOfStartDate <= beginOfEndDate)
            {
                yield return (beginOfStartDate.Year, beginOfStartDate.Month, beginOfStartDate.WeekOfMonth());
                beginOfStartDate = beginOfStartDate.AddDays(7);
            }
        }

        public static IEnumerable<(int Year, int WeekOfYear)> WeekYearOfRanges(DateTime startDate, DateTime endDate)
        {
            var beginOfStartDate = startDate.BeginDateOfMonth();
            var beginOfEndDate = endDate.BeginDateOfMonth();
            while (beginOfStartDate <= beginOfEndDate)
            {
                yield return (beginOfStartDate.Year, beginOfStartDate.WeekOfYear());
                beginOfStartDate = beginOfStartDate.AddDays(7);
            }
        }

        public static IEnumerable<(int Year, int Month)> MonthOfRanges(DateTime startDate, DateTime endDate)
        {
            var beginOfStartDate = startDate.BeginDateOfMonth();
            var beginOfEndDate = endDate.BeginDateOfMonth();
            while (beginOfStartDate <= beginOfEndDate)
            {
                yield return (beginOfStartDate.Year, beginOfStartDate.Month);
                beginOfStartDate = beginOfStartDate.AddMonths(1);
            }
        }

        public static IEnumerable<int> YearOfRanges(DateTime startDate, DateTime endDate)
        {
            var beginOfStartDate = startDate.BeginDateOfMonth();
            var beginOfEndDate = endDate.BeginDateOfMonth();
            while (beginOfStartDate <= beginOfEndDate)
            {
                yield return beginOfStartDate.Year;
                beginOfStartDate = beginOfStartDate.AddYears(1);
            }
        }

        public static IEnumerable<(DateTime Date, string Acronym)> AcronymDayOfRanges(DateTime startDate, DateTime endDate)
        {
            var results = new List<(DateTime Date, string Acronym)>();
            var dataRanges = DayOfRanges(startDate, endDate);
            string acronym = string.Empty;
            dataRanges.ForEach(date =>
            {
                acronym = date.DayOfWeek.ToString().Substring(0, 3);
                if (date.DayOfWeek == DayOfWeek.Saturday)
                    acronym = date.WeekOfMonth() % 2 == 1 ? $"{acronym}Odd" : $"{acronym}Even";

                results.Add((date, acronym));
            });
            return results;
        }
    }
}
