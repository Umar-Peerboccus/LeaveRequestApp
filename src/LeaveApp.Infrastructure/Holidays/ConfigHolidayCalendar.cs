using LeaveApp.Application.Abstractions;
using Microsoft.Extensions.Options;

namespace LeaveApp.Infrastructure.Holidays;

/// <summary>Holiday calendar read once from configuration (singleton: same for every user).</summary>
public class ConfigHolidayCalendar(IOptions<PublicHolidayOptions> options) : IHolidayCalendar
{
    // HashSet: fast lookups, and duplicates in the config are ignored
    public IReadOnlySet<DateOnly> Holidays { get; } = options.Value.Dates.ToHashSet();
}
