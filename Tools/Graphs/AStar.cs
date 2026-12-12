namespace Pzl.Tools.Graphs;

public static class AStar
{
    public static int BestCost<T>(
        T start,
        Func<T, IEnumerable<(T Next, int Cost)>> neighbors,
        Func<T, int> heuristic,
        Func<T, bool> isGoal,
        IEqualityComparer<T>? comparer = null) where T : notnull
    {
        var costFromStart = new Dictionary<T, int>(comparer) { [start] = 0 };
        var open = new PriorityQueue<T, int>();
        open.Enqueue(start, heuristic(start));

        while (open.TryDequeue(out var node, out _))
        {
            var costToNode = costFromStart[node];
            if (isGoal(node))
                return costToNode;

            foreach (var (next, cost) in neighbors(node))
            {
                var newCostToNext = costToNode + cost;
                if (costFromStart.TryGetValue(next, out var oldCostToNext) && newCostToNext >= oldCostToNext)
                    continue;

                costFromStart[next] = newCostToNext;
                open.Enqueue(next, newCostToNext + heuristic(next));
            }
        }

        return -1;
    }

    public static int BestCost(
        IEnumerable<GraphEdge> edges,
        string source,
        string target,
        Func<string, int>? heuristic = null)
    {
        var connections = edges
            .GroupBy(e => e.From)
            .ToDictionary(g => g.Key, g => g.Select(e => (Next: e.To, Cost: e.Cost)).ToArray());

        return BestCost(
            source,
            name => connections.GetValueOrDefault(name, Array.Empty<(string Next, int Cost)>()),
            heuristic ?? (_ => 0),
            name => name == target);
    }
}
