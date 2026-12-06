namespace AdventOfCode2026;

public sealed class Day06
{
    private const string DefaultInputPath = "Day06/Day06.in";

    public int SolvePart1(string inputPath = DefaultInputPath)
    {
        var input = File.ReadAllLines(inputPath);
        var graph = ConstructGraph(input);
        var corners = graph.Values.Where(node => node.Neighbors.Count == 2).ToList();
        foreach (var corner in corners)
        {
            corner.Depth = 0;
        }

        var queue = new Queue<Node>(corners);
        while (queue.TryDequeue(out var currentNode))
        {
            foreach (var neighbor in currentNode.Neighbors)
            {
                if (neighbor.Depth == -1)
                {
                    neighbor.Depth = currentNode.Depth + 1;
                    queue.Enqueue(neighbor);
                }
            }
        }

        return graph.MaxBy(node => node.Value.Depth).Value.Code;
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

    public int SolvePart2(string inputPath = DefaultInputPath)
    {
        throw new NotImplementedException();
    }
}
