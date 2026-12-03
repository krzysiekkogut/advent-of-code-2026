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

    private static long CountSquaresOfSize(char[][] map, int size, bool includeRotated = false)
    {
        long count = 0;
        for (int row = 0; row < map.Length - size; row++)
        {
            for (int col = 0; col < map[row].Length - size; col++)
            {
                for (int rotation = 0; rotation < (includeRotated ? map.Length : 1); rotation++)
                {
                    if (row + rotation + size >= map.Length || col - rotation < 0)
                    {
                        break;
                    }

                    if (IsSquareOfSize(map, row, col, size, rotation))
                    {
                        count++;
                    }
                }
            }
        }

        return count;
    }

    private static bool IsSquareOfSize(char[][] map, int startRow, int startCol, int size, int rotation)
    {
        return map[startRow][startCol] == Tree &&
                map[startRow + rotation][startCol + size] == Tree &&
                map[startRow + size][startCol - rotation] == Tree &&
                map[startRow + size + rotation][startCol + size - rotation] == Tree;
    }

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        char[][] map = [.. File.ReadAllLines(inputPath).Select(line => line.ToCharArray())];

        long squareCount = 0;
        for (int size = 1; size <= map.Length; size++)
        {
            squareCount += CountSquaresOfSize(map, size, true);
        }

        return squareCount;
    }
}
