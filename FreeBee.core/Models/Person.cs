namespace FreeBee.Core.Models;

public record Person
{
    private readonly List<BusyBlock> _busyBlocks = new();
    private readonly List<WeeklyBusyRule> _weeklyRules = new();

    public string Name { get; }
    public IReadOnlyList<BusyBlock> BusyBlocks => _busyBlocks;
    public IReadOnlyList<WeeklyBusyRule> WeeklyRules => _weeklyRules;

    public Person(string name)
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException("Name must be provided", nameof(name));
        }

        Name = name;
    }

    public void AddBusyBlock(BusyBlock block)
    {
        ArgumentNullException.ThrowIfNull(block);
        _busyBlocks.Add(block);
    }

    public void AddWeeklyRule(WeeklyBusyRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        _weeklyRules.Add(rule);
    }
}