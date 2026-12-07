using System.Globalization;

namespace AdventOfCode2026;

public sealed class Day07
{
    private const string DefaultInputPath = "Day07/Day07.in";

    public Point SolvePart1(string inputPath = DefaultInputPath) =>
        FindPoint("SHOVEL", inputPath);

    public Point FindPoint(string targetCode, string inputPath = DefaultInputPath)
    {
        var points = ParsePoints(File.ReadLines(inputPath));
        var queue = new Queue<string>();
        var dependents = new Dictionary<string, List<(string Code, Instruction Instruction)>>(StringComparer.Ordinal);

        foreach (var (code, point) in points)
        {
            foreach (var instruction in point.Instructions)
            {
                switch (instruction)
                {
                    case Direct direct:
                        Resolve(code, direct.Coordinates);
                        break;
                    case Move move:
                        AddDependent(move.ReferenceCode, code, move);
                        break;
                    case Between between:
                        AddDependent(between.FirstCode, code, between);
                        AddDependent(between.SecondCode, code, between);
                        break;
                }
            }
        }

        var target = points[targetCode];
        while (target.X is null && queue.TryDequeue(out var resolvedCode))
        {
            if (!dependents.TryGetValue(resolvedCode, out var instructions))
            {
                continue;
            }

            foreach (var (code, instruction) in instructions)
            {
                switch (instruction)
                {
                    case Move move when points[resolvedCode] is { X: int x, Y: int y }:
                        Resolve(code, (x + move.Vector.X, y + move.Vector.Y));
                        break;
                    case Between between when
                        points.TryGetValue(between.FirstCode, out var first) &&
                        first is { X: int firstX, Y: int firstY } &&
                        points.TryGetValue(between.SecondCode, out var second) &&
                        second is { X: int secondX, Y: int secondY }:
                        Resolve(code, (
                            (int)(((long)firstX + secondX) / 2),
                            (int)(((long)firstY + secondY) / 2)));
                        break;
                }
            }
        }

        return target.X.HasValue
            ? target
            : throw new InvalidOperationException($"Could not resolve {targetCode} from the location instructions.");

        void Resolve(string code, (int X, int Y) coordinates)
        {
            var point = points[code];
            if (point.X.HasValue)
            {
                return;
            }

            (point.X, point.Y) = coordinates;
            queue.Enqueue(code);
        }

        void AddDependent(string referenceCode, string code, Instruction instruction)
        {
            if (!dependents.TryGetValue(referenceCode, out var instructions))
            {
                instructions = [];
                dependents.Add(referenceCode, instructions);
            }

            instructions.Add((code, instruction));
        }
    }

    private static Dictionary<string, Point> ParsePoints(IEnumerable<string> lines)
    {
        var points = new Dictionary<string, Point>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var fields = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var (code, instruction) = fields switch
            {
                [var name, "is", "at", var coordinates] =>
                    (name, (Instruction)new Direct(ParsePair(coordinates))),
                [var name, "is", var vector, "from", var reference] =>
                    (name, new Move(reference, ParsePair(vector))),
                [var name, "is", "between", var first, "and", var second] =>
                    (name, new Between(first, second)),
                _ => throw new FormatException($"Invalid point instruction: {line}")
            };

            if (!points.TryGetValue(code, out var point))
            {
                point = new Point();
                points.Add(code, point);
            }

            point.Instructions.Add(instruction);
        }

        return points;
    }

    private static (int X, int Y) ParsePair(string text)
    {
        if (text.Split(',') is [var x, var y] &&
            int.TryParse(x, NumberStyles.Integer, CultureInfo.InvariantCulture, out int first) &&
            int.TryParse(y, NumberStyles.Integer, CultureInfo.InvariantCulture, out int second))
        {
            return (first, second);
        }

        throw new FormatException($"Invalid coordinate pair: {text}");
    }
}

public sealed class Point
{
    public List<Instruction> Instructions { get; } = [];
    public int? X { get; set; }
    public int? Y { get; set; }
}

public abstract record Instruction;

public sealed record Direct((int X, int Y) Coordinates) : Instruction;

public sealed record Move(string ReferenceCode, (int X, int Y) Vector) : Instruction;

public sealed record Between(string FirstCode, string SecondCode) : Instruction;
