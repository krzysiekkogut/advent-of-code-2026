namespace AdventOfCode2026;

public sealed class Day05
{
    private const string DefaultInputPath = "Day05/Day05.in";

    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        var operations = File.ReadAllText(inputPath).Trim()
            .Split(" ")
            .Select(instruction => instruction[1..^1])
            .Select(instruction =>
            {
                if (instruction == "oct")
                {
                    return new Octal() as IOperation;
                }

                if (instruction == "bksp")
                {
                    return new Backspace() as IOperation;
                }

                if (instruction.Contains("->"))
                {
                    var parts = instruction.Split("->");
                    return new Replace(int.Parse(parts[0]), int.Parse(parts[1])) as IOperation;
                }

                if (instruction.StartsWith("*"))
                {
                    return new Multiplication(int.Parse(instruction[1..])) as IOperation;
                }

                if (instruction.StartsWith("/"))
                {
                    return new Division(int.Parse(instruction[1..])) as IOperation;
                }

                return new Append(int.Parse(instruction)) as IOperation;
            })
            .ToList();


        var possibleResults = new HashSet<string> { "0" };
        
        foreach (var opSet in GenerateOperationsCombinationsUpToLength(operations, 3))
        {
            string state = "0";
            foreach (var op in opSet)
            {
                state = op.Execute(state);
            }
            possibleResults.Add(state);
        }

        return possibleResults.Sum(s => long.Parse(s));
    }

    private IEnumerable<IEnumerable<IOperation>> GenerateOperationsCombinationsUpToLength(List<IOperation> operations, int maxLength)
    {
        for (int length = 1; length <= maxLength; length++)
        {
            foreach (var combination in GetCombinations(operations, length))
            {
                yield return combination;
            }
        }
    }

    private List<List<IOperation>> GetCombinations(List<IOperation> operations, int length)
    {
        return [.. GetCombinationsRecursive(operations, length, [])];
    }

    private IEnumerable<List<IOperation>> GetCombinationsRecursive(
        List<IOperation> operations,
        int length,
        // int index,
        List<IOperation> currentCombination)
    {
        if (currentCombination.Count == length)
        {
            yield return new List<IOperation>(currentCombination);
            yield break;
        }

        for (int i = 0; i < operations.Count; i++)
        {
            currentCombination.Add(operations[i]);
         
            foreach (var combination in GetCombinationsRecursive(operations, length, currentCombination))
            {
                yield return combination;
            }
         
            currentCombination.RemoveAt(currentCombination.Count - 1);
        }
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        throw new NotImplementedException();
    }
}
