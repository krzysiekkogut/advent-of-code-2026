using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day08Tests
{
    [Theory]
    [InlineData("Day08/Day08.in", "qrchgnvjnqjhgnqr")]
    public void Part1_ReturnsExpectedAnswer(string inputPath, string expected)
    {
        Assert.Equal(expected, new Day08().SolvePart1(inputPath));
    }

    [Theory]
    [InlineData("Day08/Day08.in", "hgqnvjrchhjqrchg")]
    public void Part2_ReturnsExpectedAnswer(string inputPath, string expected)
    {
        Assert.Equal(expected, new Day08().SolvePart2(inputPath));
    }
}
