using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day01Tests
{
    [Theory(Skip  = "Dodaj dane przykładowe i oczekiwany wynik.")]
    [InlineData("Day01/Day01.in", 0L)]
    public void Part1_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day01();

        Assert.Equal(expected, day.SolvePart1(inputPath));
    }

    [Theory(Skip = "Dodaj dane przykładowe i oczekiwany wynik.")]
    [InlineData("Day01/Day01.in", 0L)]
    public void Part2_ReturnsExpectedAnswer(string inputPath, long expected)
    {
        var day = new Day01();

        Assert.Equal(expected, day.SolvePart2(inputPath));
    }
}
