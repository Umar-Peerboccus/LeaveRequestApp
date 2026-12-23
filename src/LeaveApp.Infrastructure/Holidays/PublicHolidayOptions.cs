namespace LeaveApp.Infrastructure.Holidays;

/// <summary>Bound from the "PublicHolidays" section of appsettings.json.</summary>
public class PublicHolidayOptions
{
    public const string SectionName = "PublicHolidays";

    public List<DateOnly> Dates { get; set; } = [];
}
