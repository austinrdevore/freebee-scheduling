namespace FreeBee.Core.Models;

public record WeeklyBusyRule
{
    public DayOfWeek DayOfWeek { get; }
    public TimeOnly StartTime { get; }
    public TimeOnly EndTime { get; }
    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }
    public string TimeZoneId { get; }
    public string? Label { get; }

    public WeeklyBusyRule(DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, DateOnly startDate, DateOnly endDate, string timeZoneId, string? label = null)
    {
        if (endTime <= startTime)
        {
            throw new ArgumentException("Start time must be before end", nameof(endTime));
        }
        else if (endDate < startDate)
        {
            throw new ArgumentException("Start date must be before end.", nameof(endDate));
        }
        else if (string.IsNullOrWhiteSpace(timeZoneId))
        {
            throw new ArgumentException("Timezone must be provided", nameof(timeZoneId));
        }

        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        StartDate = startDate;
        EndDate = endDate;
        TimeZoneId = timeZoneId;
        Label = label;
    }
}