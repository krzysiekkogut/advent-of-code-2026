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

    [Fact]
    public void Part1_MatchesPuzzleExample()
    {
        var inputPath = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(inputPath, ["Seed: abcde", "Password start: 60", "Password length: 8"]);
            Assert.Equal("dceacbed", new Day08().SolvePart1(inputPath));
        }
        finally
        {
            File.Delete(inputPath);
        }
    }
}
