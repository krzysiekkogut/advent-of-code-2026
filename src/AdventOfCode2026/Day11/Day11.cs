namespace AdventOfCode2026;

public sealed class Day11
{
    private const string DefaultInputPath = "Day11/Day11.in";

    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        var acc = 2026L;

        foreach (var line in File.ReadAllLines(inputPath))
        {
            var parts = line[6..].Split(" if ", 2);
            if (parts is [_, var condition] && !IsConditionMet(acc, condition))
            {
                continue;
            }

            acc = ApplyOperation(acc, parts[0]);
        }

        return acc;
    }

    private static bool IsConditionMet(long acc, string condition)
    {
        if (condition.Split(" > ") is [var _, var valueGreaterThan])
        {
            return acc > Convert.ToInt64(valueGreaterThan);
        }

        if (condition.Split(" < ") is [var _, var valueLessThan])
        {
            return acc < Convert.ToInt64(valueLessThan);
        }

        throw new NotSupportedException("Not supported conditional expression.");
    }

    private static long ApplyOperation(long acc, string operation)
    {
        if (operation.StartsWith("acc"))
        {
            return acc + Convert.ToInt64(operation[6..]);
        }

        return Convert.ToInt64(operation[..^6]) - acc;
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        List<(Int128 Start, Int128 End)> ranges = [(2026, 2026)];
        foreach (var line in File.ReadAllLines(inputPath).Reverse())
        {
            var parts = line[6..].Split(" if ", 2);
            var operation = parts[0];
            var isAddition = operation.StartsWith("acc", StringComparison.Ordinal);
            var operand = Convert.ToInt64(isAddition ? operation[6..] : operation[..^6]);
            var comparison = parts.Length == 2 ? parts[1][4] : ' ';
            Int128 threshold = parts.Length == 2 ? Convert.ToInt64(parts[1][6..]) : 0;

            var predecessors = new List<(Int128 Start, Int128 End)>();
            foreach (var (start, end) in ranges)
            {
                var beforeStart = isAddition ? start - operand : operand - end;
                var beforeEnd = isAddition ? end - operand : operand - start;

                // Check the condition on the values before the instruction.
                switch (comparison)
                {
                    case '<':
                        AddRange(beforeStart, Int128.Min(beforeEnd, threshold - 1));
                        AddRange(Int128.Max(start, threshold), end);
                        break;
                    case '>':
                        AddRange(Int128.Max(beforeStart, threshold + 1), beforeEnd);
                        AddRange(start, Int128.Min(end, threshold));
                        break;
                    case ' ':
                        AddRange(beforeStart, beforeEnd);
                        break;
                    default:
                        throw new NotSupportedException("Not supported conditional expression.");
                }
            }

            ranges = MergeRanges(predecessors);

            void AddRange(Int128 start, Int128 end)
            {
                if (start <= end)
                {
                    predecessors.Add((start, end));
                }
            }
        }

        Int128 count = 0;
        foreach (var (start, end) in ranges)
        {
            count += end - start + 1;
        }

        return checked((long)count);
    }

    private static List<(Int128 Start, Int128 End)> MergeRanges(List<(Int128 Start, Int128 End)> ranges)
    {
        ranges.Sort((left, right) => left.Start.CompareTo(right.Start));
        var merged = new List<(Int128 Start, Int128 End)>();
        foreach (var range in ranges)
        {
            if (merged.Count > 0 && range.Start <= merged[^1].End + 1)
            {
                var previous = merged[^1];
                merged[^1] = (previous.Start, Int128.Max(previous.End, range.End));
            }
            else
            {
                merged.Add(range);
            }
        }

        return merged;
    }
}
