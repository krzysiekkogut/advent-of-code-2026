namespace AdventOfCode2026;

public sealed class Day09
{
    private const string DefaultInputPath = "Day09/Day09.in";
    private const int North = 1 << 0;
    private const int East = 1 << 1;
    private const int South = 1 << 2;
    private const int West = 1 << 3;

    private static readonly (int Row, int Col, int Outgoing, int Incoming)[] Directions =
    [
        (-1, 0, North, South),
        (0, 1, East, West),
        (1, 0, South, North),
        (0, -1, West, East)
    ];

    private static readonly Dictionary<char, (int Connections, int Cost)> Tracks = new()
    {
        ['|'] = (North | South, 2),
        ['-'] = (East | West, 3),
        ['F'] = (South | East, 5),
        ['7'] = (South | West, 7),
        ['L'] = (North | East, 11),
        ['J'] = (North | West, 13)
    };

    public long SolvePart1(string inputPath = DefaultInputPath)
    {
        var grid = File.ReadLines(inputPath).Select(line => line.ToCharArray()).ToArray();
        var pending = new Queue<(int Row, int Col)>();
        for (var row = 0; row < grid.Length; row++)
        {
            for (var col = 0; col < grid[row].Length; col++)
            {
                if (grid[row][col] == '.')
                {
                    pending.Enqueue((row, col));
                }
            }
        }

        while (pending.TryDequeue(out var cell))
        {
            if (grid[cell.Row][cell.Col] != '.' || DeduceTrack(cell.Row, cell.Col) is not char track)
            {
                continue;
            }

            grid[cell.Row][cell.Col] = track;
            foreach (var direction in Directions)
            {
                var row = cell.Row + direction.Row;
                var col = cell.Col + direction.Col;
                if (IsInBounds(row, col) && grid[row][col] == '.')
                {
                    pending.Enqueue((row, col));
                }
            }
        }

        long total = 0;
        for (var row = 0; row < grid.Length; row++)
        {
            for (var col = 0; col < grid[row].Length; col++)
            {
                if (Tracks.TryGetValue(grid[row][col], out var track))
                {
                    total += track.Cost * (1L + row + 1000L * col);
                }
            }
        }

        return total;

        char? DeduceTrack(int row, int col)
        {
            var required = 0;
            var blocked = 0;
            foreach (var (rowOffset, colOffset, outgoing, incoming) in Directions)
            {
                var neighborRow = row + rowOffset;
                var neighborCol = col + colOffset;
                var neighbor = IsInBounds(neighborRow, neighborCol) ? grid[neighborRow][neighborCol] : '#';
                if (neighbor == '.')
                {
                    continue;
                }

                if (Tracks.TryGetValue(neighbor, out var track) && (track.Connections & incoming) != 0)
                {
                    required |= outgoing;
                }
                else
                {
                    blocked |= outgoing;
                }
            }

            char? candidate = null;
            foreach (var (symbol, track) in Tracks)
            {
                if ((track.Connections & required) != required || (track.Connections & blocked) != 0)
                {
                    continue;
                }

                if (candidate.HasValue)
                {
                    return null;
                }

                candidate = symbol;
            }

            return candidate;
        }

        bool IsInBounds(int row, int col) =>
            row >= 0 && row < grid.Length && col >= 0 && col < grid[row].Length;
    }
}
