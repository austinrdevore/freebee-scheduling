using FreeBee.Core.Models;

namespace FreeBee.Tests;

public class PersonTests
{
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_BlankName_Throws(string name)
    {
        var ex = Assert.Throws<ArgumentException>(() => new Person(name));
        Assert.Equal("name", ex.ParamName);
    }

    [Fact]
    public void Constructor_ValidName_StartsWithEmptyLists()
    {
        var person = new Person("Isabella");

        Assert.Empty(person.BusyBlocks);
        Assert.Empty(person.WeeklyRules);
    }

    [Fact]
    public void AddBusyBlock_ValidBlock_IsStored()
    {
        var person = new Person("Isabella");
        var start = new DateTimeOffset(2026, 9, 2, 6, 30, 0, TimeSpan.FromHours(-4));
        var block = new BusyBlock(start, start.AddHours(7), "Clinical");

        person.AddBusyBlock(block);

        Assert.Single(person.BusyBlocks);
        Assert.Contains(block, person.BusyBlocks);
    }

    [Fact]
    public void AddWeeklyRule_ValidRule_IsStored()
    {
        var person = new Person("Isabella");
        var startTime = new TimeOnly(6, 30);
        var endTime = new TimeOnly(13, 30);
        var startDate = new DateOnly(2026, 9, 2);
        var endDate = new DateOnly(2026, 12, 2);

        var rule = new WeeklyBusyRule(DayOfWeek.Wednesday, startTime, endTime, startDate, endDate, "America/New_York", "Clinical");

        person.AddWeeklyRule(rule);

        Assert.Single(person.WeeklyRules);
        Assert.Contains(rule, person.WeeklyRules);
    }

    [Fact]
    public void AddBusyBlock_Null_Throws()
    {
        var person = new Person("Isabella");

        Assert.Throws<ArgumentNullException>(() => person.AddBusyBlock(null!));
    }

    [Fact]
    public void AddWeeklyRule_Null_Throws()
    {
        var person = new Person("Isabella");

        Assert.Throws<ArgumentNullException>(() => person.AddWeeklyRule(null!));
    }

    [Fact]
    public void AddBusyBlock_TwoBlocks_BothStored()
    {
        var person = new Person("Isabella");

        var clinicalStart = new DateTimeOffset(2026, 9, 2, 6, 30, 0, TimeSpan.FromHours(-4));
        var clinical = new BusyBlock(clinicalStart, clinicalStart.AddHours(7), "Clinical");

        person.AddBusyBlock(clinical);

        var homeworkStart = new DateTimeOffset(2026, 9, 2, 16, 0, 0, TimeSpan.FromHours(-4));
        var homework = new BusyBlock(homeworkStart, homeworkStart.AddHours(1), "Homework");

        person.AddBusyBlock(homework);

        Assert.Equal(2, person.BusyBlocks.Count);
        Assert.Contains(clinical, person.BusyBlocks);
        Assert.Contains(homework, person.BusyBlocks);
    }

    [Fact]
    public void AddWeeklyRule_TwoRules_BothStored()
    {
        var person = new Person("Isabella");

        var clinicalStartTime = new TimeOnly(6, 30);
        var clinicalEndTime = new TimeOnly(13, 30);
        var clinicalStartDate = new DateOnly(2026, 9, 2);
        var clinicalEndDate = new DateOnly(2026, 12, 2);

        var clinical = new WeeklyBusyRule(DayOfWeek.Wednesday, clinicalStartTime, clinicalEndTime, clinicalStartDate, clinicalEndDate, "America/New_York", "Clinical");

        person.AddWeeklyRule(clinical);

        var labStartTime = new TimeOnly(11, 30);
        var labEndTime = new TimeOnly(13, 30);
        var labStartDate = new DateOnly(2026, 9, 3);
        var labEndDate = new DateOnly(2026, 12, 3);

        var lab = new WeeklyBusyRule(DayOfWeek.Thursday, labStartTime, labEndTime, labStartDate, labEndDate, "America/New_York", "Lab");

        person.AddWeeklyRule(lab);

        Assert.Equal(2, person.WeeklyRules.Count);
        Assert.Contains(clinical, person.WeeklyRules);
        Assert.Contains(lab, person.WeeklyRules);
    }
}