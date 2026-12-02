using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day02Tests
{
    [Theory]
    [InlineData("Day02/Day02.in", 3686L)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day02();

        Assert.Equal(expected, day.SolvePart1(inputPath));
    }

    [Theory(Skip = "Dodaj dane wejściowe i oczekiwany wynik.")]
    [InlineData("Day02/Day02.in", 0L)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day02();

        Assert.Equal(expected, day.SolvePart2(inputPath));
    }
}
