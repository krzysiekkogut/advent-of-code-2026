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
            if (index == position)
            {
                distance += Pattern.Length;
            }
            else if (index > position)
            {
                distance += index - position;
            }
            else
            {
                distance += Pattern.Length - position + index;
            }

            position = index;
        }

        return distance;
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        string input = ReadInput(inputPath);
        return 0L;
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

    private static string ReadInput(string inputPath)
    {
        return File.ReadAllText(Path.GetFullPath(inputPath, AppContext.BaseDirectory));
    }
}
