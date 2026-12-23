using Pzl.Common;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

// Needed a lot of help from Reddit. Basically copied the solution from tmbarker
[Name("Unfathomable Workshop")]
[NeedsRewrite]
[Comment("Could use the dijkstra util")]
public class Aoc202612 : AocPuzzle
{
    [Puzzle("2f229901baa83b49ed8db6a7c7b93e67")]
    public long Part1(string input, int depth = 9) => Schematic.Parse(input)
        .GetDistance('T', depth, from: Door.West, to: Door.East);

    private sealed class Schematic
    {
        private static readonly DoorDistances OpenCell = new(Door.All
            .SelectMany(_ => Door.All, (from, to) => (from, to))
            .ToDictionary(doors => doors, _ => 0L));

        private static readonly DoorDistances WallCell = new();

        private readonly IReadOnlyDictionary<char, Room> _rooms;
        private readonly Dictionary<(char RoomId, int Depth), DoorDistances> _cache = new();

        private Schematic(IReadOnlyDictionary<char, Room> rooms)
        {
            _rooms = rooms;
        }

        public static Schematic Parse(string input) => new(input.Split(LineBreaks.Triple).Select(Room.Parse).ToDictionary(o => o.Id));

        public long GetDistance(char roomId, int depth, Door from, Door to) => GetDoorDistances(roomId, depth)[(from, to)];

        private DoorDistances GetDoorDistances(char roomId, int depth)
        {
            if (_cache.TryGetValue((roomId, depth), out var cached))
                return cached;

            var room = _rooms[roomId];
            var distances = depth == 0
                ? MeasureDoorDistances(room.Literal, cell => cell == '.' ? OpenCell : WallCell)
                : MeasureDoorDistances(room.Recursive, cell => GetDoorDistances(cell, depth - 1));

            _cache[(roomId, depth)] = distances;
            return distances;
        }

        private static DoorDistances MeasureDoorDistances(Grid<char> grid, Func<char, DoorDistances> getCellDistances)
        {
            var cellDistances = grid.Coords.ToDictionary(
                keySelector: pos => pos,
                elementSelector: pos => getCellDistances(grid.ReadValueAt(pos)));

            var distances = new DoorDistances();
            foreach (var from in Door.All)
            {
                var start = new CellDoor(from.PositionIn(grid), from);
                var reached = GetDistancesFrom(start, cellDistances);

                foreach (var to in Door.All)
                {
                    var end = new CellDoor(to.PositionIn(grid), to);
                    if (reached.TryGetValue(end, out var distance))
                    {
                        distances[(from, to)] = distance;
                    }
                }
            }

            return distances;
        }

        private static Dictionary<CellDoor, long> GetDistancesFrom(CellDoor start, Dictionary<Coord, DoorDistances> cellDistances)
        {
            var distances = new Dictionary<CellDoor, long> { [start] = 0 };
            var heap = new PriorityQueue<CellDoor, long>(items: [(start, 0)]);

            while (heap.TryDequeue(out var current, out var distance))
            {
                if (distance > distances[current])
                    continue;

                foreach (var (next, cost) in GetNextCellDoors(current, cellDistances))
                {
                    var nextDistance = distance + cost;
                    if (!distances.TryGetValue(next, out var known) || nextDistance < known)
                    {
                        distances[next] = nextDistance;
                        heap.Enqueue(next, nextDistance);
                    }
                }
            }

            return distances;
        }

        private static IEnumerable<(CellDoor Next, long Cost)> GetNextCellDoors(CellDoor current,
            Dictionary<Coord, DoorDistances> cellDistances)
        {
            var currentCell = cellDistances[current.Cell];
            foreach (var other in Door.All)
            {
                if (other != current.Door && currentCell.TryGetValue((current.Door, other), out var cost))
                    yield return (current with { Door = other }, cost);
            }

            var neighbour = current.Cell.Add(current.Door.Direction);
            if (cellDistances.ContainsKey(neighbour))
                yield return (new CellDoor(neighbour, current.Door.Opposite()), 1);
        }
        
        private record struct CellDoor(Coord Cell, Door Door);

        private class DoorDistances : Dictionary<(Door From, Door To), long>
        {
            public DoorDistances() { }
            public DoorDistances(IDictionary<(Door From, Door To), long> values) : base(values) { }
        }
    }

    private record Room(char Id, Grid<char> Recursive, Grid<char> Literal)
    {
        public static Room Parse(string input)
        {
            var sections = input.Split(LineBreaks.Double);
            var id = sections[0].Split('"')[1][0];

            return new Room(
                Id: id,
                Recursive: GridBuilder.BuildCharGrid(sections[1]),
                Literal: GridBuilder.BuildCharGrid(sections[2]));
        }
    }

    private record Door(Coord Direction)
    {
        public static readonly Door North = new(new Coord(0, 1));
        public static readonly Door South = new(new Coord(0, -1));
        public static readonly Door West = new(new Coord(-1, 0));
        public static readonly Door East = new(new Coord(1, 0));

        public static readonly Door[] All = [North, South, West, East];

        public Door Opposite() => new(new Coord(-Direction.X, -Direction.Y));

        public Coord PositionIn(Grid<char> grid)
        {
            var mid = grid.Width / 2;
            return new Coord(mid + mid * Direction.X, mid + mid * Direction.Y);
        }
    }
}