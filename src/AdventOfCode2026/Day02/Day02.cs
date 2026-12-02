namespace AdventOfCode2026;

public sealed class Day02
{
    private const string DefaultInputPath = "Day02/Day02.in";

    private const string Pattern = "roygbv";
    
    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        string input = ReadInput(inputPath);
        int distance = 0;
        int position = 0;

        foreach (char c in input.Trim())
        {
            var index = Pattern.IndexOf(c);
            distance += GetDistance(position, index);
            position = index;
        }

        return distance;
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        string input = ReadInput(inputPath).Trim();
        var availableInsrtuctions = input.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());
        int distance = 0;
        int position = 0;
        
        while (availableInsrtuctions.Count > 0)
        {
            var nextInstruction = GetMaxInstruction(availableInsrtuctions, position);
            var index = Pattern.IndexOf(nextInstruction);
            distance += GetDistance(position, index);

            position = index;
            availableInsrtuctions[nextInstruction]--;
            if (availableInsrtuctions[nextInstruction] == 0)
            {
                availableInsrtuctions.Remove(nextInstruction);
            }
        }

        return distance;
    }

    private static int GetDistance(int position, int index)
    {
        if (index == position)
        {
            return Pattern.Length;
        }
        
        if (index > position)
        {
            return index - position;
        }
        
        return Pattern.Length - position + index;
    }

    private static char GetMaxInstruction(Dictionary<char, int> availableInstructions, int position)
    {
        if (availableInstructions.ContainsKey(Pattern[position]))
        {
            return Pattern[position];
        }

        return availableInstructions
            .OrderByDescending(kv => GetDistance(position, Pattern.IndexOf(kv.Key)))
            .First()
            .Key;
    }

    private static string ReadInput(string inputPath)
    {
        return File.ReadAllText(Path.GetFullPath(inputPath, AppContext.BaseDirectory));
    }
}
