using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day09Tests
{
    [Theory]
    [InlineData("Day09/Day09.in", 8068587192L)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        Assert.Equal(expected, new Day09().SolvePart1(inputPath));
    }

    [Fact]
    public void Part2_ReturnsExpectedAnswer()
    {
        Assert.Equal(8723706570L, new Day09().SolvePart2());
    }
}
