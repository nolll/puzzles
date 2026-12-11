using Pzl.Common;
using Pzl.Tools.Graphs;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Icy Expanse")]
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
                    if (adjv == '.')
                    {
                        edges.Add(new GraphEdge(coord.Id, adj.Id));
                        edges.Add(new GraphEdge(adj.Id, coord.Id));
                    }
                }
            }

            var total = 0;
            var targetIds = targets.Select(o => o.Id).ToList();
            foreach (var start in starts)
            {
                var cost = Dijkstra.BestCost(edges, start.Id, targetIds);
                total += cost;
            }

            product *= total;
        }

        return product;
    }

    [Puzzle("")]
    public long Part2(string input)
    {
        return 0;
        var inputs = input.Split(LineBreaks.Double);
        var product = 1L;
        var count = 0;
        foreach (var s in inputs)
        {
            count++;
            var res = GetBest(s);
            product *= res;
            Console.WriteLine(count);
        }

        return product;
    }

    private long GetBest(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        var starts = grid.FindCoords('@');
        var targets = grid.FindCoords('S');
        var targetId = GetId(targets);
        grid.WriteValueAt(starts, '.');
        grid.WriteValueAt(targets, '.');

        var canMove = new HashSet<(Coord, GridDirection)>();
        foreach (var coord in grid.Coords)
        {
            foreach (var dir in GridDirection.Orthogonal)
            {
                var adj = coord.Forward(dir);
                if (grid.ReadValueAt(adj) == '.')
                    canMove.Add((coord, dir));
            }
        }

        var seen = new HashSet<string>();
        var queue = new Queue<(Coord[], int)>([([.. starts], 0)]);

        var count = 0;
        while (queue.Count > 0)
        {
            count++;
            var (robots, steps) = queue.Dequeue();
            var id = GetId(robots);
            seen.Add(id);
            foreach (var dir in GridDirection.Orthogonal)
            {
                var newRobots = robots.Select(o => o).ToArray();
                for (var i = 0; i < robots.Length; i++)
                {
                    if (canMove.Contains((robots[i], dir)))
                        newRobots[i] = robots[i].Forward(dir);
                }

                var newId = GetId(newRobots);
                if (newId != id && !seen.Contains(newId))
                {
                    var newSteps = steps + 1;
                    if (newId == targetId)
                        return newSteps;
                    queue.Enqueue(([.. newRobots], newSteps));
                }
            }
        }

        return 0;
    }

    private string GetId(IEnumerable<Coord> coords) => string.Join('|', coords.OrderBy(o => o.Y).ThenBy(o => o.X).Select(o => o.Id));
    private string GetId(IEnumerable<Robot> robots) => GetId(robots.Select(o => o.Coord));

    private class Robot(Coord coord)
    {
        public Coord Coord { get; set; } = coord;
    }
}