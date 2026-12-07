using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day07Tests
{
    [Theory]
    [InlineData("Day07/Day07.in", 11800, 11207)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, int expectedX, int expectedY)
    {
        var day = new Day07();

        var day1Result = day.SolvePart1(inputPath);
        Assert.Equal(expectedX, day1Result.X);
        Assert.Equal(expectedY, day1Result.Y);
    }
}
