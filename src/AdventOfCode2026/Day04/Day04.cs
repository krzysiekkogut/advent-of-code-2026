namespace AdventOfCode2026;

public sealed class Day04
{
    private const string DefaultInputPath = "Day04/Day04.in";

    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        var input = File.ReadAllLines(inputPath);
        return input.Sum(line => CalculateMinInstructionsForLine(line));
    }

    private long CalculateMinInstructionsForLine(string line)
    {
        for (int candidate = 1; candidate <= line.Length; candidate++)
        {
            if (IsValidCandidate(line, candidate))
            {
                return candidate;
            }
        }

        throw new InvalidOperationException("No valid candidate found.");
    }

    private bool IsValidCandidate(string line, int candidate)
    {
        for (int i = 0; i < candidate; i++)
        {
            char? seenChar = null;
            for (int j = i; j < line.Length; j += candidate)
            {
                if (line[j] == '?')
                {
                    continue;
                }

                if (seenChar is null)
                {
                    seenChar = line[j];
                    continue;
                }

                if (line[j] != seenChar)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        var input = string.Join("", File.ReadAllLines(inputPath));
        return CalculateMinInstructionsForLine(input);
    }
}
