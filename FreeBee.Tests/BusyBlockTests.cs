using FreeBee.Core.Models;

namespace FreeBee.Tests;

public class BusyBlockTests
{
    [Fact]
    public void Constructor_EndBeforeStart_Throws()
    {
        var start = new DateTimeOffset(2026, 12, 14, 14, 0, 0, TimeSpan.FromHours(-5));
        var end = start.AddHours(-1);

        Assert.Throws<ArgumentException>(() => new BusyBlock(start, end));
    }

    [Fact]
    public void Constructor_ValidTimes_CreatesBlock()
    {
        var start = new DateTimeOffset(2026, 12, 14, 14, 0, 0, TimeSpan.FromHours(-5));
        var end = start.AddHours(1);

        var block = new BusyBlock(start, end, "Class");

        Assert.Equal(start, block.Start);
        Assert.Equal(end, block.End);
        Assert.Equal("Class", block.Label);
    }
}