using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day01Tests
{
    [Theory(Skip  = "Dodaj dane przykładowe i oczekiwany wynik.")]
    [InlineData("", 0L)]
    public void Part1_ReturnsExpectedAnswer(string input, long expected)
    {
        var day = new Day01();

        Assert.Equal(expected, day.SolvePart1(input));
    }

    [Theory(Skip = "Dodaj dane przykładowe i oczekiwany wynik.")]
    [InlineData("", 0L)]
    public void Part2_ReturnsExpectedAnswer(string input, long expected)
    {
        var day = new Day01();

        Assert.Equal(expected, day.SolvePart2(input));
    }
}
