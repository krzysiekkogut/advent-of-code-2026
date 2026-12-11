using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day11Tests
{
    [Fact]
    public void Part1_ReturnsExpectedAnswer()
    {
        Assert.Equal(6410713L, new Day11().SolvePart1());
    }

    [Fact]
    public void Part2_ReturnsExpectedAnswer()
    {
        Assert.Equal(135989496682838L, new Day11().SolvePart2());
    }
}
