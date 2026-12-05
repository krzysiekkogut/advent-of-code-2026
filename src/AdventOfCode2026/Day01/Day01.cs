namespace AdventOfCode2026;

public sealed class Day01
{
    private const string DefaultInputPath = "Day01/Day01.in";

    public int SolvePart1(string inputPath = DefaultInputPath)
    {
        var counters = new Dictionary<int, int>();

        foreach (var line in File.ReadLines(ResolveInputPath(inputPath)))
        {
            if (int.TryParse(line, out int number))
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
            .Aggregate(1, (acc, x) => acc * x);
    }

    public int SolvePart2(string inputPath = DefaultInputPath)
    {

        var counters = new Dictionary<int, int>();

        foreach (var line in File.ReadLines(ResolveInputPath(inputPath)))
        {
            if (int.TryParse(line, out int number))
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
            .Aggregate(1, (acc, x) => acc * x);
    }

    private static string ResolveInputPath(string inputPath)
    {
        return Path.GetFullPath(inputPath, AppContext.BaseDirectory);
    }
}
