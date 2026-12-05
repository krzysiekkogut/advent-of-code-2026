namespace AdventOfCode2026;

public sealed class Day05
{
    private const string DefaultInputPath = "Day05/Day05.in";
    private List<IOperation> _operations;

    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        _operations = ReadOperationsFromFile(inputPath);

        var possibleResults = new HashSet<string> { "0" };

        var queue = new Queue<(string Value, int Steps)>();
        queue.Enqueue(("0", 0));
        while (queue.TryDequeue(out var current))
        {
            if (current.Steps >= 3)
            {
                continue;
            }

            foreach (var operation in _operations)
            {
                var result = operation.Execute(current.Value);
                if (possibleResults.Add(result))
                {
                    queue.Enqueue((result, current.Steps + 1));
                }
            }
        }

        return possibleResults.Sum(s => long.Parse(s));
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        _operations = ReadOperationsFromFile(inputPath);

        var possibleResults = new HashSet<string> { "0" };

        var queue = new Queue<string>();
        queue.Enqueue("0");
        while (queue.TryDequeue(out var current))
        {
            foreach (var operation in _operations)
            {
                var result = operation.Execute(current);
                if (result.Length <= 4 && possibleResults.Add(result))
                {
                    queue.Enqueue(result);
                }
            }
        }

        return possibleResults.Sum(s => long.Parse(s));
    }


    private List<IOperation> ReadOperationsFromFile(string inputPath)
    {
        return [.. File.ReadAllText(inputPath).Trim()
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
            })];
    }
}
