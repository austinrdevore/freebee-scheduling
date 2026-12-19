using FreeBee.Core.Models;

namespace FreeBee.Tests;

public class WeeklyBusyRuleTests
{
    [Fact]
    public void Constructor_EndTimeBeforeStartTime_Throws()
    {
        var startTime = new TimeOnly(14, 0);
        var endTime = new TimeOnly(13, 0);
        var startDate = new DateOnly(2026, 9, 4);
        var endDate = new DateOnly(2026, 12, 27);

        var ex = Assert.Throws<ArgumentException>(() => new WeeklyBusyRule(DayOfWeek.Monday, startTime, endTime, startDate, endDate, "America/New_York"));
        
        Assert.Equal("endTime", ex.ParamName);
    }

    [Fact]
    public void Constructor_SingleDayRule_IsValid()
    {
        var date = new DateOnly(2026, 9, 4);

        var rule = new WeeklyBusyRule(DayOfWeek.Friday, new TimeOnly(13, 30), new TimeOnly(14, 50), date, date, "America/New_York");

        Assert.Equal(date, rule.StartDate);
        Assert.Equal(date, rule.EndDate);
    }

    [Fact]
    public void Constructor_EndDateBeforeStartDate_Throws()
    {
        var startTime = new TimeOnly(12, 0);
        var endTime = new TimeOnly(13, 0);
        var startDate = new DateOnly(2026, 9, 4);
        var endDate = new DateOnly(2026, 1, 5);

        var ex = Assert.Throws<ArgumentException>(() => new WeeklyBusyRule(DayOfWeek.Monday, startTime, endTime, startDate, endDate, "America/New_York"));

        Assert.Equal("endDate", ex.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankTimeZone_Throws(string timeZoneId)
    {
        var ex = Assert.Throws<ArgumentException>(() => new WeeklyBusyRule(DayOfWeek.Monday, new TimeOnly(12, 0), new TimeOnly(13, 0), new DateOnly(2026, 1, 5), new DateOnly(2026, 9, 4), timeZoneId));

        Assert.Equal("timeZoneId", ex.ParamName);
    }

    [Fact]
    public void Constructor_WeeklyRule_IsValid()
    {
        var startTime = new TimeOnly(13, 30);
        var endTime = new TimeOnly(14, 20);
        var startDate = new DateOnly(2026, 8, 24);
        var endDate = new DateOnly(2026, 12, 11);

        var rule = new WeeklyBusyRule(DayOfWeek.Monday, startTime, endTime, startDate, endDate, "America/New_York");

        Assert.Equal(DayOfWeek.Monday, rule.DayOfWeek); 
        Assert.Equal(startTime, rule.StartTime);
        Assert.Equal(endTime, rule.EndTime);
        Assert.Equal(startDate, rule.StartDate);
        Assert.Equal(endDate, rule.EndDate);
        Assert.Equal("America/New_York", rule.TimeZoneId);
    }

    [Fact]
    public void Constructor_DateRangeSpansNewYear_IsValid()
    {
        var startDate = new DateOnly(2026, 9, 4);
        var endDate = new DateOnly(2027, 1, 5);

        var rule = new WeeklyBusyRule(DayOfWeek.Monday, new TimeOnly(17, 0), new TimeOnly(20, 0), startDate, endDate, "America/New_York");

        Assert.Equal(startDate, rule.StartDate);
        Assert.Equal(endDate, rule.EndDate);
    }

    [Fact]
    public void Constructor_EndTimeEqualsStartTime_Throws()
    {
        var startTime = new TimeOnly(12, 0);
        var endTime = new TimeOnly(12, 0);
        var startDate = new DateOnly(2026, 1, 5);
        var endDate = new DateOnly(2026, 9, 4);

        var ex = Assert.Throws<ArgumentException>(() => new WeeklyBusyRule(DayOfWeek.Monday, startTime, endTime, startDate, endDate, "America/New_York"));

        Assert.Equal("endTime", ex.ParamName);
    }

    [Fact]
    public void Constructor_WithLabel_StoresLabel()
    {
        var startTime = new TimeOnly(13, 30);
        var endTime = new TimeOnly(14, 20);
        var startDate = new DateOnly(2026, 8, 24);
        var endDate = new DateOnly(2026, 12, 11);

        var rule = new WeeklyBusyRule(DayOfWeek.Monday, startTime, endTime, startDate, endDate, "America/New_York", "Class");

        Assert.Equal("Class", rule.Label);
    }
}