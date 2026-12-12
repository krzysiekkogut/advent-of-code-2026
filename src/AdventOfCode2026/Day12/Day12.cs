using Position = (long Row, long Col);

namespace AdventOfCode2026;

public sealed class Day12
{
    private const string DefaultInputPath = "Day12/Day12.in";
    private const int PuzzleExpansions = 8;

    private static readonly (int Row, int Col)[] Directions = [(-1, 0), (1, 0), (0, -1), (0, 1)];

    public long SolvePart1(string inputPath = DefaultInputPath) =>
        FindShortestPath(inputPath, PuzzleExpansions);

    public long FindShortestPath(string inputPath, int recursiveExpansions)
    {
        var rooms = ParseRooms(File.ReadAllLines(inputPath));
        var summaries = new Dictionary<(char Id, int Depth), RoomSummary>();
        var graph = Compose(rooms['T'].Template, recursiveExpansions);
        var distances = GetDistances(graph, graph.Edges.Keys.Where(position => position.Col == 0));

        return distances
            .Where(entry => entry.Key.Col == graph.Size - 1)
            .Select(entry => entry.Value)
            .DefaultIfEmpty(-1)
            .Min();

        RoomSummary GetSummary(char id, int depth)
        {
            if (summaries.TryGetValue((id, depth), out var summary))
            {
                return summary;
            }

            var room = rooms[id];
            var roomGraph = depth == 0 ? BuildMundaneGraph(room.Layout) : Compose(room.Template, depth - 1);
            var exits = roomGraph.Edges.Keys.Where(position =>
                position.Row == 0 || position.Col == 0 ||
                position.Row == roomGraph.Size - 1 || position.Col == roomGraph.Size - 1).ToArray();

            var exitEdges = new Dictionary<Position, List<Edge>>();
            foreach (var exit in exits)
            {
                var distancesFromExit = GetDistances(roomGraph, [exit]);
                var edges = new List<Edge>();
                foreach (var destination in exits)
                {
                    if (destination != exit && distancesFromExit.TryGetValue(destination, out var distance))
                    {
                        edges.Add(new Edge(destination, distance));
                    }
                }

                // Drop dead ends. A corner can still connect across two sides.
                var last = roomGraph.Size - 1;
                var isCorner = (exit.Row == 0 || exit.Row == last) && (exit.Col == 0 || exit.Col == last);
                if (edges.Count > 0 || isCorner)
                {
                    exitEdges.Add(exit, edges);
                }
            }

            summary = new RoomSummary(roomGraph.Size, exitEdges);
            summaries.Add((id, depth), summary);
            return summary;
        }

        RoomSummary Compose(string[] template, int childDepth)
        {
            var childSize = GetSummary(template[0][0], childDepth).Size;
            var edges = new Dictionary<Position, List<Edge>>();
            for (var row = 0; row < template.Length; row++)
            {
                for (var col = 0; col < template[row].Length; col++)
                {
                    var child = GetSummary(template[row][col], childDepth);
                    var rowOffset = row * childSize;
                    var colOffset = col * childSize;
                    foreach (var (position, routes) in child.Edges)
                    {
                        edges.Add((position.Row + rowOffset, position.Col + colOffset),
                            routes.Select(route => new Edge(
                                (route.To.Row + rowOffset, route.To.Col + colOffset), route.Distance)).ToList());
                    }
                }
            }

            foreach (var (position, routes) in edges)
            {
                if (position.Col % childSize == childSize - 1)
                {
                    Connect(position, (position.Row, position.Col + 1), routes);
                }

                if (position.Row % childSize == childSize - 1)
                {
                    Connect(position, (position.Row + 1, position.Col), routes);
                }
            }

            return new RoomSummary(checked(template.Length * childSize), edges);

            void Connect(Position from, Position to, List<Edge> routes)
            {
                if (edges.TryGetValue(to, out var reverseRoutes))
                {
                    routes.Add(new Edge(to, 1));
                    reverseRoutes.Add(new Edge(from, 1));
                }
            }
        }
    }

    private static RoomSummary BuildMundaneGraph(string[] layout)
    {
        var edges = new Dictionary<Position, List<Edge>>();
        for (var row = 0; row < layout.Length; row++)
        {
            for (var col = 0; col < layout[row].Length; col++)
            {
                if (layout[row][col] != '.')
                {
                    continue;
                }

                var routes = new List<Edge>();
                foreach (var (rowOffset, colOffset) in Directions)
                {
                    var next = (Row: row + rowOffset, Col: col + colOffset);
                    if (next.Row >= 0 && next.Row < layout.Length &&
                        next.Col >= 0 && next.Col < layout[next.Row].Length &&
                        layout[next.Row][next.Col] == '.')
                    {
                        routes.Add(new Edge(next, 1));
                    }
                }

                edges.Add((row, col), routes);
            }
        }

        return new RoomSummary(layout.Length, edges);
    }

    private static Dictionary<Position, long> GetDistances(RoomSummary graph, IEnumerable<Position> starts)
    {
        var distances = new Dictionary<Position, long>();
        var pending = new PriorityQueue<Position, long>();
        foreach (var start in starts)
        {
            distances.Add(start, 0);
            pending.Enqueue(start, 0);
        }

        while (pending.TryDequeue(out var position, out var distance))
        {
            if (distance != distances[position])
            {
                continue;
            }

            foreach (var edge in graph.Edges[position])
            {
                var nextDistance = distance + edge.Distance;
                if (!distances.TryGetValue(edge.To, out var previous) || nextDistance < previous)
                {
                    distances[edge.To] = nextDistance;
                    pending.Enqueue(edge.To, nextDistance);
                }
            }
        }

        return distances;
    }

    private static Dictionary<char, Room> ParseRooms(string[] lines)
    {
        var rooms = new Dictionary<char, Room>();
        var index = 0;
        while (index < lines.Length)
        {
            if (string.IsNullOrWhiteSpace(lines[index]))
            {
                index++;
                continue;
            }

            var header = lines[index++].Trim();
            var id = header.StartsWith("Room ", StringComparison.Ordinal) ? header[6] : header.TrimEnd(':')[0];
            rooms.Add(id, new Room(ReadSquare(), ReadSquare()));
        }

        return rooms;

        string[] ReadSquare()
        {
            while (index < lines.Length && string.IsNullOrWhiteSpace(lines[index]))
            {
                index++;
            }

            var size = lines[index].Trim().Length;
            var square = new string[size];
            for (var row = 0; row < size; row++)
            {
                square[row] = lines[index++].Trim();
            }

            return square;
        }
    }

    private sealed record Room(string[] Template, string[] Layout);
    private sealed record RoomSummary(long Size, Dictionary<Position, List<Edge>> Edges);
    private readonly record struct Edge(Position To, long Distance);
}
