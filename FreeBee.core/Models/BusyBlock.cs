namespace FreeBee.Core.Models;

public record BusyBlock
{
    public DateTimeOffset Start { get; }
    public DateTimeOffset End { get; }
    public string? Label { get; }

    public BusyBlock(DateTimeOffset start, DateTimeOffset end, string? label = null)
    {
        if (end <= start)
        {
            throw new ArgumentException("End date/time must be after start.", nameof(end));
        }

        Start = start;
        End = end;
        Label = label;
    }
}