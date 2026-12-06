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

        (int x, int y) desiredLight1 = (47, 30);
        (int x, int y) desiredLight2 = (29, 59);
        (int x, int y) desiredLight3 = (56, 35);

        foreach (var symmetry in GetSymmetries())
        {
            var light1Transformed = symmetry(GetCoordinates(graph[1]));
            var light2Transformed = symmetry(GetCoordinates(graph[2]));
            var light3Transformed = symmetry(GetCoordinates(graph[3]));

            if (light1Transformed.x - light2Transformed.x == desiredLight1.x - desiredLight2.x &&
                light1Transformed.y - light2Transformed.y == desiredLight1.y - desiredLight2.y &&
                light1Transformed.x - light3Transformed.x == desiredLight1.x - desiredLight3.x &&
                light1Transformed.y - light3Transformed.y == desiredLight1.y - desiredLight3.y)
            {
                return Translate(
                    symmetry(GetCoordinates(graph[2026])),
                    desiredLight1.x - light1Transformed.x,
                    desiredLight1.y - light1Transformed.y);
            }
        }

        throw new InvalidOperationException("Cannot calculate solution for given input file.");

        (int x, int y) GetCoordinates(Node node)
        {
            return ((node.DepthFromTopLeft + node.DepthFromTopRight - squareSize) / 2,
                    (node.DepthFromTopLeft - node.DepthFromTopRight + squareSize) / 2);
        }
    }

    private static IEnumerable<Func<(int x, int y), (int x, int y)>> GetSymmetries()
    {
        yield return static coordinates => (coordinates.x, coordinates.y); // Identity
        yield return static coordinates => (-coordinates.y, coordinates.x); // 90 deg
        yield return static coordinates => (-coordinates.x, -coordinates.y); // 180 deg
        yield return static coordinates => (coordinates.y, -coordinates.x); // 270 deg
        yield return static coordinates => (-coordinates.x, coordinates.y); // Vertical axis
        yield return static coordinates => (coordinates.x, -coordinates.y); // Horizontal axis
        yield return static coordinates => (coordinates.y, coordinates.x); // Main diagonal
        yield return static coordinates => (-coordinates.y, -coordinates.x); // Other diagonal
    }

    private static (int x, int y) Translate((int x, int y) coordinates, int xTran, int YTran)
        => (coordinates.x + xTran, coordinates.y + YTran);
}
