using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day05Tests
{
    [Theory]
    [InlineData("Day05/Day05.in", 24948L)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day05();

        Assert.Equal(expected, day.SolvePart1(inputPath));
    }

    [Theory]
    [InlineData("Day05/Day05.in", 37933554L)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day05();

        Assert.Equal(expected, day.SolvePart2(inputPath));
    }
}
