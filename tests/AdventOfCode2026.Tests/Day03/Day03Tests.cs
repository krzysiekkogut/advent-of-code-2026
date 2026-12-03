using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day03Tests
{
    [Theory]
    [InlineData("Day03/Day03.in", 336L)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day03();

        Assert.Equal(expected, day.SolvePart1(inputPath));
    }

    [Theory(Skip = "Implement Part 2 and set the expected answer.")]
    [InlineData("Day03/Day03.in", 0L)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day03();

        Assert.Equal(expected, day.SolvePart2(inputPath));
    }
}
