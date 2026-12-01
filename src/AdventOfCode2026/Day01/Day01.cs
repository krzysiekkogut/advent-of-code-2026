namespace AdventOfCode2026;

public sealed class Day01
{
    private const string DefaultInputPath = "Day01/Day01.in";

    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        string input = ReadInput(inputPath);
        return 0L;
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        string input = ReadInput(inputPath);
        return 0L;
    }

    private static string ReadInput(string inputPath)
    {
        return File.ReadAllText(Path.GetFullPath(inputPath, AppContext.BaseDirectory));
    }
}
