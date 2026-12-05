using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day02Tests
{
    [Theory]
    [InlineData("Day02/Day02.in", 3686)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, int expected)
    {
        var day = new Day02();

        Assert.Equal(expected, day.SolvePart1(inputPath));
    }

    [Theory]
    [InlineData("Day02/Day02.in", 5995)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, int expected)
    {
        var day = new Day02();

        Assert.Equal(expected, day.SolvePart2(inputPath));
    }
}
