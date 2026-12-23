namespace LeaveApp.Domain;

/// <summary>
/// Counts the leave days of a period: start and end are inclusive,
/// Saturdays, Sundays and public holidays don't count.
/// Pure function (no clock, no database) so it's easy to unit test.
/// </summary>
public static class WorkingDayCalculator
{
    public static int Count(DateOnly start, DateOnly end, IReadOnlySet<DateOnly> publicHolidays)
    {
        if (end < start)
            throw new DomainException("The end date can't be before the start date.");

        var days = 0;
        for (var day = start; day <= end; day = day.AddDays(1))
        {
            if (IsWorkingDay(day, publicHolidays))
                days++;
        }
        return days;
    }

    public static bool IsWorkingDay(DateOnly day, IReadOnlySet<DateOnly> publicHolidays) =>
        day.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)
        && !publicHolidays.Contains(day);
}
