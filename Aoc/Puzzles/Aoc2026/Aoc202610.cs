using Pzl.Common;
using Pzl.Tools.Graphs;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Icy Expanse")]
[NeedsRewrite]
[Comment("Part 2 268s")]
public class Aoc202610 : AocPuzzle
{
    [Puzzle("b70097ff23ee20232225522905c13926")]
    public long Part1(string input)
    {
        var inputs = input.Split(LineBreaks.Double);
        var product = 1L;
        foreach (var s in inputs)
        {
            var grid = GridBuilder.BuildCharGrid(s);
            var starts = grid.FindCoords('@');
            var targets = grid.FindCoords('S');
            grid.WriteValueAt(starts, '.');
            grid.WriteValueAt(targets, '.');

            var edges = new List<GraphEdge>();
            foreach (var coord in grid.Coords)
            {
                var v = grid.ReadValueAt(coord);
                if (v == '#')
                    continue;

                var adjcoords = grid.OrthogonalAdjacentCoordsTo(coord);
                foreach (var adj in adjcoords)
                {
                    var adjv = grid.ReadValueAt(adj);
                    if (adjv != '.')
                        continue;
                    
                    edges.Add(new GraphEdge(coord.Id, adj.Id));
                    edges.Add(new GraphEdge(adj.Id, coord.Id));
                }
            }

            var targetIds = targets.Select(o => o.Id).ToList();
            product *= starts.Sum(start => Dijkstra.BestCost(edges, start.Id, targetIds));
        }

        return product;
    }

    [Puzzle("e6f90f298a5c7a3ede6db505d3d9fe97")]
    public long Part2(string input) => 
        input.Split(LineBreaks.Double).Aggregate(1L, (current, s) => current * GetBest(s));

    private long GetBest(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        var starts = grid.FindCoords('@');
        var targets = grid.FindCoords('S');
        grid.WriteValueAt(starts, '.');
        grid.WriteValueAt(targets, '.');

        var cells = grid.Coords.Where(o => grid.ReadValueAt(o) == '.').ToList();
        var indices = new Dictionary<Coord, int>(cells.Count);
        for (var i = 0; i < cells.Count; i++)
            indices[cells[i]] = i;

        var dirs = GridDirection.Orthogonal;
        var moves = new int[cells.Count, dirs.Count];
        for (var i = 0; i < cells.Count; i++)
        {
            for (var d = 0; d < dirs.Count; d++)
                moves[i, d] = indices.GetValueOrDefault(cells[i].Forward(dirs[d]), -1);
        }

        var startState = starts.Select(o => indices[o]).Order().ToArray();
        var targetState = targets.Select(o => indices[o]).Order().ToArray();
        var seen = new HashSet<int[]>(new StateComparer()) { startState };
        var queue = new Queue<(int[] Robots, int Steps)>();
        queue.Enqueue((startState, 0));

        while (queue.Count > 0)
        {
            var (robots, steps) = queue.Dequeue();
            for (var d = 0; d < dirs.Count; d++)
            {
                var newState = new int[robots.Length];
                for (var i = 0; i < robots.Length; i++)
                {
                    var to = moves[robots[i], d];
                    newState[i] = to >= 0 ? to : robots[i];
                }

                Array.Sort(newState);
                if (seen.Contains(newState))
                    continue;

                var newSteps = steps + 1;
                if (newState.SequenceEqual(targetState))
                    return newSteps;
                seen.Add(newState);
                queue.Enqueue((newState, newSteps));
            }
        }

        return 0;
    }

    private sealed class StateComparer : IEqualityComparer<int[]>
    {
        public bool Equals(int[]? x, int[]? y) => x != null && y != null && x.AsSpan().SequenceEqual(y);

        public int GetHashCode(int[] obj)
        {
            var hash = new HashCode();
            foreach (var v in obj)
                hash.Add(v);
            return hash.ToHashCode();
        }
    }
}