namespace AdventOfCode2026;

public class Node(int code)
{
    public int Code { get; } = code;

    public int DepthFromTopLeft { get; set; } = -1;
    public int DepthFromTopRight { get; set; } = -1;
    public HashSet<Node> Neighbors { get; } = [];
}