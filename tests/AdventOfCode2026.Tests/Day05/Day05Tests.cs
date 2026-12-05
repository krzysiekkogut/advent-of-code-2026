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

    [Theory(Skip = "Implement Part 2 and set the expected answer.")]
    [InlineData("Day05/Day05.in", 0L)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day05();

        Assert.Equal(expected, day.SolvePart2(inputPath));
    }
}
