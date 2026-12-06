using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day06Tests
{
    [Theory]
    [InlineData("Day06/Day06.in", 1492)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, int expected)
    {
        var day = new Day06();

        Assert.Equal(expected, day.SolvePart1(inputPath));
    }

    [Theory(Skip = "Implement Part 2 and set the expected answer.")]
    [InlineData("Day06/Day06.in", 0)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, int expected)
    {
        var day = new Day06();

        Assert.Equal(expected, day.SolvePart2(inputPath));
    }
}
