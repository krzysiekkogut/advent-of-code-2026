using System.Globalization;

namespace AdventOfCode2026;

public sealed class Day07
{
    private const string DefaultInputPath = "Day07/Day07.in";

    public Point SolvePart1(string inputPath = DefaultInputPath) =>
        FindPoint("SHOVEL", inputPath);

    public Point SolvePart2(string inputPath = DefaultInputPath) =>
        FindPoint("X", inputPath);

    public Point FindPoint(string targetCode, string inputPath = DefaultInputPath)
    {
        var clues = File.ReadLines(inputPath).Select(ParseClue).ToArray();
        var (equations, targetColumn) = BuildEquations(clues, targetCode);
        var target = new Point();
        target.Instructions.AddRange(clues
            .Where(clue => clue.Code == targetCode)
            .Select(clue => clue.Instruction));

        if (SolveEquations(equations, targetColumn) is { } coordinates)
        {
            (target.X, target.Y) = coordinates;
        }

        return target;
    }

    private static (List<double[]> Equations, int TargetColumn) BuildEquations(
        (string Code, Instruction Instruction)[] clues, string targetCode)
    {
        var columns = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var (code, instruction) in clues)
        {
            AddColumn(code);
            switch (instruction)
            {
                case Move move:
                    AddColumn(move.ReferenceCode);
                    break;
                case Between between:
                    AddColumn(between.FirstCode);
                    AddColumn(between.SecondCode);
                    break;
            }

        }

        // Put the target last so forward elimination can isolate it directly.
        var targetColumn = columns.Count;
        columns.Add(targetCode, targetColumn);
        var equations = new List<double[]>(clues.Length);
        foreach (var (code, instruction) in clues)
        {
            var row = new double[columns.Count + 2];
            switch (instruction)
            {
                case Direct direct:
                    row[columns[code]] = 1;
                    row[^2] = direct.Coordinates.X;
                    row[^1] = direct.Coordinates.Y;
                    break;
                case Move move:
                    row[columns[code]] += 1;
                    row[columns[move.ReferenceCode]] -= 1;
                    row[^2] = move.Vector.X;
                    row[^1] = move.Vector.Y;
                    break;
                case Between between:
                    row[columns[code]] += 2;
                    row[columns[between.FirstCode]] -= 1;
                    row[columns[between.SecondCode]] -= 1;
                    break;
            }

            equations.Add(row);
        }

        return (equations, targetColumn);

        void AddColumn(string code)
        {
            if (code != targetCode)
            {
                columns.TryAdd(code, columns.Count);
            }
        }
    }

    private static (int X, int Y)? SolveEquations(List<double[]> equations, int targetColumn)
    {
        // The last two columns carry the right-hand sides for X and Y.
        var xColumn = targetColumn + 1;
        var yColumn = targetColumn + 2;
        const double pivotTolerance = 1e-10;
        const double coordinateTolerance = 1e-6;
        var nextRow = 0;
        double[]? targetEquation = null;
        for (var column = 0; column <= targetColumn && nextRow < equations.Count; column++)
        {
            var pivot = nextRow;
            for (var rowIndex = nextRow + 1; rowIndex < equations.Count; rowIndex++)
            {
                if (Math.Abs(equations[rowIndex][column]) > Math.Abs(equations[pivot][column]))
                {
                    pivot = rowIndex;
                }
            }

            if (Math.Abs(equations[pivot][column]) <= pivotTolerance)
            {
                continue;
            }

            (equations[nextRow], equations[pivot]) = (equations[pivot], equations[nextRow]);
            var pivotRow = equations[nextRow++];
            for (var rowIndex = nextRow; rowIndex < equations.Count; rowIndex++)
            {
                var row = equations[rowIndex];
                var factor = row[column] / pivotRow[column];
                if (factor == 0)
                {
                    continue;
                }

                row[column] = 0;
                for (var entry = column + 1; entry <= yColumn; entry++)
                {
                    row[entry] -= factor * pivotRow[entry];
                }
            }

            if (column == targetColumn)
            {
                targetEquation = pivotRow;
            }
        }

        if (targetEquation is null)
        {
            return null;
        }

        for (var rowIndex = nextRow; rowIndex < equations.Count; rowIndex++)
        {
            var row = equations[rowIndex];
            if (Math.Abs(row[xColumn]) > coordinateTolerance || Math.Abs(row[yColumn]) > coordinateTolerance)
            {
                return null;
            }
        }

        var x = targetEquation[xColumn] / targetEquation[targetColumn];
        var y = targetEquation[yColumn] / targetEquation[targetColumn];
        var roundedX = Math.Round(x);
        var roundedY = Math.Round(y);
        if (Math.Abs(roundedX - x) > coordinateTolerance || Math.Abs(roundedY - y) > coordinateTolerance ||
            roundedX is < int.MinValue or > int.MaxValue || roundedY is < int.MinValue or > int.MaxValue)
        {
            return null;
        }

        return ((int)roundedX, (int)roundedY);
    }

    private static (string Code, Instruction Instruction) ParseClue(string line)
    {
        var fields = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return fields switch
        {
            [var name, "is", "at", var coordinates] =>
                (name, new Direct(ParsePair(coordinates))),
            [var name, "is", var vector, "from", var reference] =>
                (name, new Move(reference, ParsePair(vector))),
            [var name, "is", "between", var first, "and", var second] =>
                (name, new Between(first, second)),
            _ => throw new FormatException($"Invalid point instruction: {line}")
        };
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
