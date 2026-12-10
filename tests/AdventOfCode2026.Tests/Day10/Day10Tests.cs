using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day10Tests
{
    [Fact]
    public void Part1_ReturnsExpectedAnswer()
    {
        Assert.Equal(43687987200L, new Day10().SolvePart1());
    }

    [Fact]
    public void Part2_ReturnsExpectedAnswer()
    {
        Assert.Equal(916164000L, new Day10().SolvePart2());
    }

}
