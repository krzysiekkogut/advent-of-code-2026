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

    public long SolvePart2(string inputPath = DefaultInputPath)
    {
        var grid = File.ReadAllLines(inputPath);
        var width = grid[0].Length;
        var tiles = string.Concat(grid);
        var trackCount = tiles.Count(tile => tile != '#');
        var allowed = new int[tiles.Length];
        var required = new int[tiles.Length];
        var parent = new int[tiles.Length];
        var segmentSize = new int[tiles.Length];
        var pending = new Queue<int>();

        for (var cell = 0; cell < tiles.Length; cell++)
        {
            parent[cell] = cell;
            segmentSize[cell] = 1;
            if (tiles[cell] != '#')
            {
                pending.Enqueue(cell);
            }
        }

        // Register each shared edge once, from its left or upper tile.
        for (var cell = 0; cell < tiles.Length; cell++)
        {
            foreach (var direction in Directions)
            {
                if (direction.Outgoing is not (East or South) ||
                    Neighbor(cell, direction.Row, direction.Col) is not int neighbor ||
                    !Allows(cell, direction.Outgoing) || !Allows(neighbor, direction.Incoming))
                {
                    continue;
                }

                allowed[cell] |= direction.Outgoing;
                allowed[neighbor] |= direction.Incoming;
                if (tiles[cell] != '.' || tiles[neighbor] != '.')
                {
                    Connect(cell, neighbor, direction.Outgoing, direction.Incoming);
                }
            }
        }

        while (true)
        {
            while (pending.TryDequeue(out var cell))
            {
                var possibleCount = System.Numerics.BitOperations.PopCount((uint)allowed[cell]);
                var requiredCount = System.Numerics.BitOperations.PopCount((uint)required[cell]);
                if (possibleCount < 2 || requiredCount > 2)
                {
                    throw new InvalidOperationException("A trace cannot have exactly two connections.");
                }

                foreach (var (row, col, outgoing, incoming) in Directions)
                {
                    if (((allowed[cell] & ~required[cell]) & outgoing) == 0)
                    {
                        continue;
                    }

                    var neighbor = Neighbor(cell, row, col)!.Value;
                    if (requiredCount == 2)
                    {
                        Block(cell, neighbor, outgoing, incoming);
                    }
                    else if (possibleCount == 2)
                    {
                        Connect(cell, neighbor, outgoing, incoming);
                        pending.Enqueue(neighbor);
                    }
                }
            }

            // Segment merges can change which edges close a loop anywhere on the board.
            for (var cell = 0; cell < tiles.Length; cell++)
            {
                foreach (var (row, col, outgoing, incoming) in Directions)
                {
                    if (outgoing is not (East or South) || ((allowed[cell] & ~required[cell]) & outgoing) == 0)
                    {
                        continue;
                    }

                    var neighbor = Neighbor(cell, row, col)!.Value;
                    var segment = FindSegment(cell);
                    if (segment == FindSegment(neighbor) && segmentSize[segment] < trackCount)
                    {
                        Block(cell, neighbor, outgoing, incoming);
                    }
                }
            }

            if (pending.Count == 0)
            {
                break;
            }
        }

        var costs = Tracks.Values.ToDictionary(track => track.Connections, track => track.Cost);
        long total = 0;
        for (var cell = 0; cell < tiles.Length; cell++)
        {
            if (tiles[cell] == '#')
            {
                continue;
            }

            if (segmentSize[FindSegment(cell)] != trackCount || !costs.TryGetValue(required[cell], out var cost))
            {
                throw new InvalidOperationException("The circuit could not be completed by deduction.");
            }

            total += cost * (1L + cell / width + 1000L * (cell % width));
        }

        return total;

        int? Neighbor(int cell, int rowOffset, int colOffset)
        {
            var row = cell / width + rowOffset;
            var col = cell % width + colOffset;
            return row >= 0 && row < grid.Length && col >= 0 && col < width ? row * width + col : null;
        }

        bool Allows(int cell, int direction) =>
            tiles[cell] == '.' ||
            (Tracks.TryGetValue(tiles[cell], out var track) && (track.Connections & direction) != 0);

        void Block(int cell, int neighbor, int outgoing, int incoming)
        {
            allowed[cell] &= ~outgoing;
            allowed[neighbor] &= ~incoming;
            pending.Enqueue(cell);
            pending.Enqueue(neighbor);
        }

        void Connect(int cell, int neighbor, int outgoing, int incoming)
        {
            required[cell] |= outgoing;
            required[neighbor] |= incoming;
            var first = FindSegment(cell);
            var second = FindSegment(neighbor);
            if (first == second)
            {
                if (segmentSize[first] < trackCount)
                {
                    throw new InvalidOperationException("A segment closed before reaching every trace.");
                }

                return;
            }

            if (segmentSize[first] < segmentSize[second])
            {
                (first, second) = (second, first);
            }

            parent[second] = first;
            segmentSize[first] += segmentSize[second];
        }

        int FindSegment(int cell)
        {
            while (parent[cell] != cell)
            {
                parent[cell] = parent[parent[cell]];
                cell = parent[cell];
            }

            return cell;
        }
    }
}
