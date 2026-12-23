using LeaveApp.Domain;

namespace LeaveApp.Tests.Domain;

/// <summary>
/// Requirement 2: start and end date count, weekends and public holidays don't,
/// and the end date can't be before the start date.
/// Reference week used below (2026): Mon 5 Jan … Sun 11 Jan.
/// </summary>
public class WorkingDayCalculatorTests
{
    private static readonly IReadOnlySet<DateOnly> NoHolidays = new HashSet<DateOnly>();

    // [InlineData] only accepts constants, so dates are passed as ISO strings.
    [Theory]
    [InlineData("2026-01-05", "2026-01-05", 1)]  // single weekday: start = end counts as 1
    [InlineData("2026-01-05", "2026-01-09", 5)]  // Monday → Friday
    [InlineData("2026-01-05", "2026-01-12", 6)]  // Monday → next Monday: the weekend is skipped
    [InlineData("2026-01-10", "2026-01-11", 0)]  // Saturday → Sunday only
    [InlineData("2026-01-09", "2026-01-12", 2)]  // Friday → Monday over a weekend
    [InlineData("2026-01-05", "2026-01-30", 20)] // four full working weeks
    public void Count_ExcludesWeekends(string start, string end, int expected)
    {
        // Arrange
        var startDate = DateOnly.Parse(start);
        var endDate = DateOnly.Parse(end);

        // Act
        var days = WorkingDayCalculator.Count(startDate, endDate, NoHolidays);

        // Assert
        Assert.Equal(expected, days);
    }

    [Fact]
    public void Count_ExcludesPublicHolidayOnAWeekday()
    {
        // Arrange: Wednesday 7 Jan is a public holiday
        var holidays = new HashSet<DateOnly> { new(2026, 1, 7) };

        // Act
        var days = WorkingDayCalculator.Count(new DateOnly(2026, 1, 5), new DateOnly(2026, 1, 9), holidays);

        // Assert: Mon–Fri = 5, minus the holiday = 4
        Assert.Equal(4, days);
    }

    [Fact]
    public void Count_HolidayOnAWeekend_IsNotSubtractedTwice()
    {
        // Arrange: Saturday 10 Jan is a holiday, but it's already a weekend day
        var holidays = new HashSet<DateOnly> { new(2026, 1, 10) };

        // Act
        var days = WorkingDayCalculator.Count(new DateOnly(2026, 1, 5), new DateOnly(2026, 1, 11), holidays);

        // Assert: still the 5 weekdays
        Assert.Equal(5, days);
    }

    [Fact]
    public void Count_OnlyAPublicHoliday_ReturnsZero()
    {
        // Arrange
        var holiday = new DateOnly(2026, 10, 25);
        var holidays = new HashSet<DateOnly> { holiday };

        // Act
        var days = WorkingDayCalculator.Count(holiday, holiday, holidays);

        // Assert
        Assert.Equal(0, days);
    }

    [Fact]
    public void Count_EndBeforeStart_ThrowsDomainException()
    {
        // Arrange
        var start = new DateOnly(2026, 1, 9);
        var end = new DateOnly(2026, 1, 5);

        // Act
        var exception = Assert.Throws<DomainException>(() => WorkingDayCalculator.Count(start, end, NoHolidays));

        // Assert
        Assert.Equal("The end date can't be before the start date.", exception.Message);
    }

    [Theory]
    [InlineData("2026-01-05", true)]   // Monday
    [InlineData("2026-01-10", false)]  // Saturday
    [InlineData("2026-01-11", false)]  // Sunday
    [InlineData("2026-12-25", false)]  // public holiday (Friday)
    public void IsWorkingDay_ReturnsExpected(string date, bool expected)
    {
        var holidays = new HashSet<DateOnly> { new(2026, 12, 25) };

        var result = WorkingDayCalculator.IsWorkingDay(DateOnly.Parse(date), holidays);

        Assert.Equal(expected, result);
    }
}
