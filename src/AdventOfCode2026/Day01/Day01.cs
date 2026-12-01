namespace AdventOfCode2026;

public sealed class Day01
{
    private const string DefaultInputPath = "Day01/Day01.in";

    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        var counters = new Dictionary<long, long>();

        foreach (var line in File.ReadLines(ResolveInputPath(inputPath)))
        {
            if (long.TryParse(line, out long number))
            {
                if (!counters.ContainsKey(number))
                {
                    counters[number] = 0;
                }

                counters[number]++;
            }
        }

        return counters
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1L, (acc, x) => acc * x);
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {

        var counters = new Dictionary<long, long>();

        foreach (var line in File.ReadLines(ResolveInputPath(inputPath)))
        {
            if (long.TryParse(line, out long number))
            {
                if (!counters.ContainsKey(number))
                {
                    counters[number] = 0;
                }

                counters[number]++;
            }
        }
        
         return counters
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1L, (acc, x) => acc * x);
    }

    private static string ResolveInputPath(string inputPath)
    {
        return Path.GetFullPath(inputPath, AppContext.BaseDirectory);
    }
}
