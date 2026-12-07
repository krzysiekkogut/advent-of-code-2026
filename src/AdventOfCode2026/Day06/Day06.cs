namespace AdventOfCode2026;

public sealed class Day06
{
    private const string DefaultInputPath = "Day06/Day06.in";

    public static int SolvePart1(string inputPath = DefaultInputPath)
    {
        var input = File.ReadAllLines(inputPath);
        var graph = ConstructGraph(input);
        var corners = graph.Values.Where(static node => node.Neighbors.Count == 2).ToList();
        foreach (var corner in corners)
        {
            corner.DepthFromTopLeft = 0;
        }

        var queue = new Queue<Node>(corners);
        while (queue.TryDequeue(out var currentNode))
        {
            foreach (var neighbor in currentNode.Neighbors)
            {
                if (neighbor.DepthFromTopLeft == -1)
                {
                    neighbor.DepthFromTopLeft = currentNode.DepthFromTopLeft + 1;
                    queue.Enqueue(neighbor);
                }
            }
        }

        return graph.MaxBy(static node => node.Value.DepthFromTopLeft).Value.Code;
    }

    private static Dictionary<int, Node> ConstructGraph(string[] input)
    {
        var graph = new Dictionary<int, Node>();
        foreach (var line in input)
        {
            if (line.Split("-") is not [var nodeCodeStr, var nodesCodeStr])
            {
                throw new InvalidOperationException($"Invalid input line: {line}");
            }

            var nodeCode = int.Parse(nodeCodeStr);
            Node node;
            if (graph.TryGetValue(nodeCode, out var existingNode))
            {
                node = existingNode;
            }
            else
            {
                node = new Node(nodeCode);
                graph.Add(nodeCode, node);
            }

            foreach (var neighborCodeStr in nodesCodeStr.Split(","))
            {
                var neighborCode = int.Parse(neighborCodeStr);
                Node neighbor;
                if (graph.TryGetValue(neighborCode, out var existingNeighbor))
                {
                    neighbor = existingNeighbor;
                }
                else
                {
                    neighbor = new Node(neighborCode);
                    graph.Add(neighborCode, neighbor);
                }

                node.Neighbors.Add(neighbor);
                neighbor.Neighbors.Add(node);
            }
        }

        return graph;
    }

    public (int x, int y) SolvePart2(string inputPath = DefaultInputPath)
    {
        var input = File.ReadAllLines(inputPath);
        var graph = ConstructGraph(input);
        var corners = graph.Values.Where(static node => node.Neighbors.Count == 2).ToList();

        var topLeftCorner = corners.First();
        topLeftCorner.DepthFromTopLeft = 0;

        var queue = new Queue<Node>([topLeftCorner]);
        while (queue.TryDequeue(out var currentNode))
        {
            foreach (var neighbor in currentNode.Neighbors)
            {
                if (neighbor.DepthFromTopLeft == -1)
                {
                    neighbor.DepthFromTopLeft = currentNode.DepthFromTopLeft + 1;
                    queue.Enqueue(neighbor);
                }
            }
        }

        var topRightCorner = corners.OrderByDescending(static node => node.DepthFromTopLeft).Skip(1).First();

        queue = new Queue<Node>([topRightCorner]);
        topRightCorner.DepthFromTopRight = 0;
        while (queue.TryDequeue(out var currentNode))
        {
            foreach (var neighbor in currentNode.Neighbors)
            {
                if (neighbor.DepthFromTopRight == -1)
                {
                    neighbor.DepthFromTopRight = currentNode.DepthFromTopRight + 1;
                    queue.Enqueue(neighbor);
                }
            }
        }

        var squareSize = topRightCorner.DepthFromTopLeft;

        var desiredLight1 = new Coordinates(47, 30);
        var desiredLight2 = new Coordinates(29, 59);
        var desiredLight3 = new Coordinates(56, 35);

        var light1 = GetCoordinates(graph[1]);
        var light2 = GetCoordinates(graph[2]);
        var light3 = GetCoordinates(graph[3]);
        var target = GetCoordinates(graph[2026]);

        foreach (var symmetry in GetSymmetries())
        {
            var translation = desiredLight1 - symmetry(light1);
            if (MatchesOrientation(symmetry, translation))
            {
                var result = symmetry(target) + translation;
                return (result.X, result.Y);
            }
        }

        throw new InvalidOperationException("Cannot calculate solution for given input file.");

        bool MatchesOrientation(Func<Coordinates, Coordinates> symmetry, Coordinates translation)
        {
            return symmetry(light2) + translation == desiredLight2 &&
                   symmetry(light3) + translation == desiredLight3;
        }

        Coordinates GetCoordinates(Node node)
        {
            return new(
                (node.DepthFromTopLeft + node.DepthFromTopRight - squareSize) / 2,
                (node.DepthFromTopLeft - node.DepthFromTopRight + squareSize) / 2);
        }
    }

    private static IEnumerable<Func<Coordinates, Coordinates>> GetSymmetries()
    {
        yield return static point => point; // Identity
        yield return static point => new(-point.Y, point.X); // 90 deg
        yield return static point => new(-point.X, -point.Y); // 180 deg
        yield return static point => new(point.Y, -point.X); // 270 deg
        yield return static point => new(-point.X, point.Y); // Vertical axis
        yield return static point => new(point.X, -point.Y); // Horizontal axis
        yield return static point => new(point.Y, point.X); // Main diagonal
        yield return static point => new(-point.Y, -point.X); // Other diagonal
    }

    private sealed record Coordinates(int X, int Y)
    {
        public static Coordinates operator +(Coordinates left, Coordinates right)
            => new(left.X + right.X, left.Y + right.Y);

        public static Coordinates operator -(Coordinates left, Coordinates right)
            => new(left.X - right.X, left.Y - right.Y);
    }
}
