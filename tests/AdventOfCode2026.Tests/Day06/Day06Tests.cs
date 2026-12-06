using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day06Tests
{
    [Theory]
    [InlineData("Day06/Day06.in", 1492)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, int expected)
    {
        var day = new Day06();

        Assert.Equal(expected, Day06.SolvePart1(inputPath));
    }

    [Theory]
    [InlineData("Day06/Day06.in", 46, 48)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, int expectedX, int expectedY)
    {
        var day = new Day06();

        Assert.Equal((expectedX, expectedY), day.SolvePart2(inputPath));
    }
}
