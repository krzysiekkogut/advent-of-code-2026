namespace AdventOfCode2026;

public sealed class Day10
{
    private const string DefaultInputPath = "Day10/Day10.in";
    private static readonly (int Row, int Col)[] Directions = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    public long SolvePart1(string inputPath = DefaultInputPath) =>
        SolveRegions(inputPath, CountInstructions);

    public long SolvePart2(string inputPath = DefaultInputPath, CancellationToken cancellationToken = default) =>
        SolveRegions(inputPath, region => CountBroadcasts(region, cancellationToken));

    private static long SolveRegions(string inputPath, Func<IReadOnlyList<string>, long> solveRegion)
    {
        long product = 1;
        var region = new List<string>();
        foreach (var line in File.ReadLines(inputPath).Append(string.Empty))
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                region.Add(line);
            }
            else if (region.Count > 0)
            {
                product = checked(product * solveRegion(region));
                region.Clear();
            }
        }

        return product;
    }

    private static int CountBroadcasts(IReadOnlyList<string> region, CancellationToken cancellationToken)
    {
        // A state stores one tile ID per robot in scan order.
        var tileIds = new Dictionary<(int Row, int Col), char>();
        var starts = new List<char>();
        var shelters = new HashSet<char>();
        for (var row = 0; row < region.Count; row++)
        {
            for (var col = 0; col < region[row].Length; col++)
            {
                var tile = region[row][col];
                if (tile == '#')
                {
                    continue;
                }

                var id = checked((char)tileIds.Count);
                tileIds.Add((row, col), id);
                if (tile == '@')
                {
                    starts.Add(id);
                }
                else if (tile == 'S')
                {
                    shelters.Add(id);
                }
            }
        }

        // Every robot has its own area, so moves can be computed independently.
        var moves = new char[tileIds.Count, Directions.Length];
        foreach (var (position, id) in tileIds)
        {
            for (var direction = 0; direction < Directions.Length; direction++)
            {
                var (row, col) = Directions[direction];
                moves[id, direction] = tileIds.GetValueOrDefault((position.Row + row, position.Col + col), id);
            }
        }

        var distances = GetShelterDistances(moves, shelters);
        var initial = new string(starts.ToArray());
        var best = new Dictionary<string, int>(StringComparer.Ordinal) { [initial] = 0 };
        var pending = new PriorityQueue<(string Positions, int Instructions), (int Estimate, int Remaining)>();
        var initialDistance = RemainingDistance(initial);
        pending.Enqueue((initial, 0), (initialDistance, initialDistance));
        var next = new char[starts.Count];

        while (pending.TryDequeue(out var state, out var priority))
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (state.Instructions != best[state.Positions])
            {
                continue;
            }

            if (priority.Remaining == 0)
            {
                return state.Instructions;
            }

            var instructions = state.Instructions + 1;
            for (var direction = 0; direction < Directions.Length; direction++)
            {
                for (var robot = 0; robot < next.Length; robot++)
                {
                    next[robot] = moves[state.Positions[robot], direction];
                }

                var positions = new string(next);
                if (best.TryGetValue(positions, out var previous) && previous <= instructions)
                {
                    continue;
                }

                best[positions] = instructions;
                var remaining = RemainingDistance(positions);
                pending.Enqueue((positions, instructions), (instructions + remaining, remaining));
            }
        }

        throw new InvalidOperationException("No broadcast sequence reaches every shelter.");

        int RemainingDistance(string positions)
        {
            var maximum = 0;
            foreach (var tile in positions)
            {
                if (distances[tile] < 0)
                {
                    throw new InvalidOperationException("A robot cannot reach a shelter.");
                }

                maximum = Math.Max(maximum, distances[tile]);
            }

            return maximum;
        }
    }

    private static int[] GetShelterDistances(char[,] moves, HashSet<char> shelters)
    {
        // The robot areas are disjoint, so one multi-source BFS covers all of them.
        var distances = new int[moves.GetLength(0)];
        Array.Fill(distances, -1);
        var pending = new Queue<char>(shelters);
        foreach (var shelter in shelters)
        {
            distances[shelter] = 0;
        }

        while (pending.TryDequeue(out var tile))
        {
            for (var direction = 0; direction < Directions.Length; direction++)
            {
                var neighbor = moves[tile, direction];
                if (distances[neighbor] < 0)
                {
                    distances[neighbor] = distances[tile] + 1;
                    pending.Enqueue(neighbor);
                }
            }
        }

        return distances;
    }

    private static long CountInstructions(IReadOnlyList<string> region)
    {
        long total = 0;
        var visited = new HashSet<(int Row, int Col)>();
        for (var row = 0; row < region.Count; row++)
        {
            for (var col = 0; col < region[row].Length; col++)
            {
                if (region[row][col] == '@')
                {
                    total += DistanceToShelter(region, (row, col), visited);
                }
            }
        }

        return total;
    }

    private static int DistanceToShelter(
        IReadOnlyList<string> region,
        (int Row, int Col) start,
        HashSet<(int Row, int Col)> visited)
    {
        if (!visited.Add(start))
        {
            throw new InvalidOperationException("Part 1 expects robots in separate connected areas.");
        }

        var pending = new Queue<(int Row, int Col, int Distance)>();
        pending.Enqueue((start.Row, start.Col, 0));
        int? shelterDistance = null;
        while (pending.TryDequeue(out var cell))
        {
            if (region[cell.Row][cell.Col] == 'S')
            {
                if (shelterDistance.HasValue)
                {
                    throw new InvalidOperationException("Part 1 expects one shelter in each robot's area.");
                }

                shelterDistance = cell.Distance;
            }

            foreach (var (rowOffset, colOffset) in Directions)
            {
                var row = cell.Row + rowOffset;
                var col = cell.Col + colOffset;
                if (row >= 0 && row < region.Count && col >= 0 && col < region[row].Length &&
                    region[row][col] != '#' && visited.Add((row, col)))
                {
                    pending.Enqueue((row, col, cell.Distance + 1));
                }
            }
        }

        return shelterDistance ?? throw new InvalidOperationException("A robot cannot reach a shelter.");
    }
}
