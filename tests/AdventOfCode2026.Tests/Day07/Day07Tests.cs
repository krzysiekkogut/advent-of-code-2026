using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day07Tests
{
    [Theory]
    [InlineData("Day07/Day07.in", 11800, 11207)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, int expectedX, int expectedY)
    {
        var day1Result = new Day07().SolvePart1(inputPath);
        Assert.Equal(expectedX, day1Result.X);
        Assert.Equal(expectedY, day1Result.Y);
    }

    [Theory]
    [InlineData("Day07/Day07.in", 11310, 17924)]

    public void Part2_ReturnsExpectedAnswer(string inputPath, int expectedX, int expectedY)
    {
        var day2Result = new Day07().SolvePart2(inputPath);
        Assert.Equal(expectedX, day2Result.X);
        Assert.Equal(expectedY, day2Result.Y);
    }
}
