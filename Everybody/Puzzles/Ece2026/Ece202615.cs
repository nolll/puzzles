using Pzl.Common;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.State;

namespace Pzl.Everybody.Puzzles.Ece2026;

// Got a little help with the details from maneatingape
[Name("The Explavigation")]
public class Ece202615 : EverybodyEventPuzzle
{
    [Puzzle("9b6e7363573119422efe76f283f5c321")]
    public int Part1(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        var start = grid.FindCoords('S').First();
        var end = grid.FindCoords('E').First();
        var sulphurCoords = grid.FindCoords('@').ToHashSet();
        grid.WriteValueAt([.. sulphurCoords, start, end], '.');
        var bitState = new CoordBitStateHandler(sulphurCoords);
        var seen = new Dictionary<(Coord Coord, GridDirection Direction, long State), int>();
        var queue = new Queue<(Coord Coord, GridDirection Direction, long State, int Cost)>([(start, GridDirection.Right, 0, 0)]);

        while (queue.Count > 0)
        {
            var (coord, direction, sulphur, cost) = queue.Dequeue();

            if (sulphurCoords.Contains(coord))
                sulphur = bitState.MarkValue(sulphur, coord);
            seen[(coord, direction, sulphur)] = cost;

            if (coord == end && sulphur == bitState.MaxValue)
                continue;

            var newCost = cost + 1;
            List<GridDirection> directions = [direction.TurnLeft(), direction, direction.TurnRight()];
            foreach (var nextDir in directions)
            {
                var next = coord.Forward(nextDir);
                var isPathLeft = grid.ReadValueAt(next) == '.';
                var seenLeft = seen.ContainsKey((next, nextDir, sulphur));
                if (isPathLeft && (!seenLeft || seen[(next, nextDir, sulphur)] > newCost))
                    queue.Enqueue((next, nextDir, sulphur, newCost));
            }
        }

        return seen.Where(o => o.Key.Item1 == end && o.Key.Item3 == bitState.MaxValue).Min(o => o.Value);
    }

    [Puzzle("063adb75d06940df49f0808807319937")]
    public long Part2(string input) => SolvePart2And3(input, 2026);

    [Puzzle("1b13c46f2bd3911dcd661086b310d78f")]
    public long Part3(string input) => SolvePart2And3(input, 202620262026);

    private long SolvePart2And3(string input, long sulphurTarget)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        var cleanGrid = grid.Clone();
        var start = cleanGrid.FindCoords('S').First();
        var end = cleanGrid.FindCoords('E').First();
        var sulphurCoords = cleanGrid.FindCoords('@').ToHashSet();
        cleanGrid.WriteValueAt([.. sulphurCoords, start, end], '.');

        var cycles = new List<(Coord coord, long time, long sulphur)>();
        foreach (var coord in cleanGrid.Coords)
        {
            if (cleanGrid.ReadValueAt(coord) != '.')
                continue;
            
            var adj = cleanGrid.OrthogonalAdjacentValuesTo(coord);
            if (adj.All(o => o == '.')) 
                cycles.AddRange(FindCycles(grid, coord));
        }

        var (cycleStart, cycleTime, cycleSulphur) = cycles.OrderByDescending(o => GetRatio(o.sulphur, o.time)).ThenBy(o => o.coord.X).First();
        var queue = new PriorityQueue<(Coord position, GridDirection direction, long time, long sulphur, bool inCycle), long>();
        queue.Enqueue((start, GridDirection.Right, 0, 0, false), 0);
        var seen = new Dictionary<(Coord position, GridDirection direction, long sulphur, bool inCycle), long>();

        while (queue.Count > 0)
        {
            var (position, direction, time, sulphur, inCycle) = queue.Dequeue();
            if (position == end && inCycle && (sulphurTarget - sulphur) % cycleSulphur == 0)
                return time + cycleTime * (sulphurTarget - sulphur) / cycleSulphur;

            List<GridDirection> directions = [direction.TurnLeft(), direction, direction.TurnRight()];
            foreach (var nextDirection in directions)
            {
                var nextPosition = position.Direction(nextDirection);
                var nextValue = grid.ReadValueAt(nextPosition);
                if (grid.IsOutOfRange(nextPosition) || nextValue == '#')
                    continue;

                var nextTime = time + 1;
                var nextSulphur = sulphur + (nextValue == '@' ? 1 : 0);
                var nextInCycle = inCycle || nextPosition == cycleStart;
                var key = (nextPosition, nextDirection, nextSulphur % cycleSulphur, nextInCycle);
                var nextCost = cycleSulphur * nextTime + cycleTime * (sulphurTarget - nextSulphur);

                if (seen.TryGetValue(key, out var value) && value <= nextCost)
                    continue;
                
                queue.Enqueue((nextPosition, nextDirection, nextTime, nextSulphur, nextInCycle), nextCost);
                seen[key] = nextCost;
            }
        }

        return 0;
    }

    private static List<(Coord coord, long time, long sulphur)> FindCycles(Grid<char> grid, Coord start)
    {
        var queue = new Queue<(Coord coord, GridDirection direction, long time, long sulphur)>([(start, GridDirection.Right, 0, 0)]);
        var seen = new HashSet<(Coord coord, GridDirection direction)>([(start, GridDirection.Left)]);
        var cycles = new List<(Coord coord, long time, long sulphur)>();

        while (queue.Count > 0)
        {
            var (position, direction, time, sulphur) = queue.Dequeue();
            List<GridDirection> directions = [direction.TurnLeft(), direction, direction.TurnRight()];
            var adj = directions.Select(o => (position.Direction(o), o));

            foreach (var (nextPosition, nextDirection) in adj)
            {
                if (grid.IsOutOfRange(nextPosition))
                    continue;
                
                var adjValue = grid.ReadValueAt(nextPosition);
                var nextTime = time + 1;
                var nextSulphur = sulphur + (adjValue == '@' ? 1 : 0);

                if (nextPosition == start)
                    cycles.Add((start, nextTime, nextSulphur));
                else if (adjValue != '#' && seen.Add((nextPosition, nextDirection)))
                    queue.Enqueue((nextPosition, nextDirection, nextTime, nextSulphur));
            }
        }

        return cycles;
    }
    
    private static decimal GetRatio(long sulphur, long steps) => (decimal)sulphur / steps;
}