using Xunit;

namespace AdventOfCode2026.Tests;

public sealed class Day12Tests
{
    [Fact]
    public void Part1_ReturnsExpectedAnswer()
    {
        Assert.Equal(835352787954866L, new Day12().SolvePart1());
    }

    [Theory]
    [InlineData(0, 40L)]
    [InlineData(1, 222L)]
    [InlineData(8, 19472200L)]
    public void FindsShortestPathThroughSample(int expansions, long expected)
    {
        const string input = """
            2:
            92299
            222t2
            222t2
            9t222
            29229

            ##.##
            #..##
            ..#..
            ##..#
            ##.##

            9:
            92229
            ttt9t
            t2ttt
            t9t29
            9tt9t

            ##.##
            ###.#
            ..#..
            #.###
            ##.##

            T:
            92tt9
            2929t
            TTt2T
            ttt29
            99t9t

            ##.##
            ##..#
            ..#..
            #...#
            ##.##

            t:
            t9tt9
            9t2tt
            t9t9t
            tt22t
            9tt29

            ##.##
            ##..#
            ..#..
            #..##
            ##.##
            """;
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, input);
            Assert.Equal(expected, new Day12().FindShortestPath(path, expansions));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
