namespace AdventOfCode2026;

public sealed class Day03
{
    private const string DefaultInputPath = "Day03/Day03.in";

    private const char Tree = '#';
    private const char Ground = '.';

    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        char[][] map = [.. File.ReadAllLines(inputPath).Select(line => line.ToCharArray())];

        long squareCount = 0;
        for (int size = 1; size <= map.Length; size++)
        {
            squareCount += CountSquaresOfSize(map, size);
        }

        return squareCount;
    }

    private static long CountSquaresOfSize(char[][] map, int size)
    {
        long count = 0;
        for (int row = 0; row < map.Length - size; row++)
        {
            for (int col = 0; col < map[row].Length - size; col++)
            {
                if (IsSquareOfSize(map, row, col, size))
                {
                    count++;
                }
            }
        }

        return count;
    }

    private static bool IsSquareOfSize(char[][] map, int startRow, int startCol, int size)
    {
        return map[startRow][startCol] == Tree &&
                map[startRow][startCol + size] == Tree &&
                map[startRow + size ][startCol] == Tree &&
                map[startRow + size ][startCol + size ] == Tree;
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        throw new NotImplementedException();
    }
}
