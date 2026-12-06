namespace AdventOfCode2026;

public class Node(int code)
{
    public int Code { get; } = code;

    public int Depth { get; set; } = -1;

    public HashSet<Node> Neighbors { get; } = [];
}