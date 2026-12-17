namespace FreeBee.Core.Models;

public record WeeklyBusyRule
{
    public DayOfWeek DayOfWeek { get; }
    public TimeOnly StartTime { get; }
    public TimeOnly EndTime { get; }
    public DateOnly StartDate { get; }
    public DateOnly EndDate { get; }
    public string TimeZoneId { get; }

    public WeeklyBusyRule(DayOfWeek dayofWeek, TimeOnly startTime, TimeOnly endTime, DateOnly startDate, DateOnly endDate, string timeZoneId)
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

        DayOfWeek = dayofWeek;
        StartTime = startTime;
        EndTime = endTime;
        StartDate = startDate;
        EndDate = endDate;
        TimeZoneId = timeZoneId;
    }
}