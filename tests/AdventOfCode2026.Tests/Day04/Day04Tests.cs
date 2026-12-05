using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day04Tests
{
    [Theory]
    [InlineData("Day04/Day04.in", 7968)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, int expected)
    {
        var day = new Day04();

        Assert.Equal(expected, day.SolvePart1(inputPath));
    }

    [Theory]
    [InlineData("Day04/Day04.in", 1978)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, int expected)
    {
        var day = new Day04();

        Assert.Equal(expected, day.SolvePart2(inputPath));
    }
}
