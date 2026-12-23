namespace LeaveApp.Application.Abstractions;

/// <summary>Public holidays that don't count as leave days.</summary>
public interface IHolidayCalendar
{
    IReadOnlySet<DateOnly> Holidays { get; }
}
