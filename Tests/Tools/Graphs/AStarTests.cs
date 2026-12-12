using Pzl.Tools.Graphs;

namespace Tests.Tools.Graphs;

public class AStarTests
{
    [Fact]
    public void SmallestCost() => AStar.BestCost('A', Neighbors, _ => 0, n => n == 'C').Should().Be(29);

    [Fact]
    public void SmallestCostToOtherGoal() => AStar.BestCost('A', Neighbors, _ => 0, n => n == 'E').Should().Be(23);

    [Fact]
    public void Unreachable() => AStar.BestCost('X', Neighbors, _ => 0, n => n == 'C').Should().Be(-1);

    [Fact]
    public void EdgesSmallestCost()
    {
        List<GraphEdge> edges =
        [
            new("A", "B", 8),
            new("B", "A", 8),
            new("B", "C", 50),
            new("B", "D", 5),
            new("C", "B", 50),
            new("C", "E", 6),
            new("D", "B", 5),
            new("D", "E", 10),
            new("E", "C", 6)
        ];

        AStar.BestCost(edges, "A", "C").Should().Be(29);
    }

    [Fact]
    public void EdgesUnreachable() => AStar.BestCost((List<GraphEdge>)[new GraphEdge("X", "Y")], "X", "Z").Should().Be(-1);

    [Fact]
    public void StartIsGoal() => AStar.BestCost('A', Neighbors, _ => 0, n => n == 'A').Should().Be(0);
    
    private static readonly Dictionary<char, (char Next, int Cost)[]> Edges = new()
    {
        ['A'] = [('B', 8)],
        ['B'] = [('A', 8), ('C', 50), ('D', 5)],
        ['C'] = [('B', 50), ('E', 6)],
        ['D'] = [('B', 5), ('E', 10)],
        ['E'] = [('C', 6)],
        ['X'] = [('Y', 1)],
        ['Y'] = []
    };

    private static IEnumerable<(char Next, int Cost)> Neighbors(char node) => Edges[node];
}
