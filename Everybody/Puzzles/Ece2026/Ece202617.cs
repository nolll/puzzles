using Printmaster;
using Pzl.Common;
using Pzl.Tools.Graphs;
using Pzl.Tools.Grids.Grids2d;

namespace Pzl.Everybody.Puzzles.Ece2026;

[Name("The Lavairynth")]
public class Ece202617 : EverybodyEventPuzzle
{
    [Puzzle("3edf52898ff22088fc703bc3f94c254a")]
    public int Part1(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        var edges = new List<GraphEdge>();
        foreach (var coord in grid.Coords)
        {
            if (grid.ReadValueAt(coord) == '.')
                continue;

            var adjCoords = grid.OrthogonalAdjacentCoordsTo(coord);
            foreach (var adj in adjCoords)
            {
                if (grid.ReadValueAt(adj) == '#')
                {
                    edges.Add(new GraphEdge(coord.Id, adj.Id));
                }
            }
        }

        var start = new Coord(grid.XMin, grid.YMin);
        var end = new Coord(grid.XMax, grid.YMax);
        var cost = Bfs.BestCost(edges, start.Id, end.Id);

        return cost;
    }

    [Puzzle("8587309bf93851ea1c57bfba5acb6d2b")]
    public int Part2(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        grid.TurnTo(GridDirection.Down);

        var steps = 0;

        foreach (var coord in grid.Coords)
        {
            if (grid.ReadValueAt(coord) == '.')
                continue;

            steps += 4 - grid.OrthogonalAdjacentValuesTo(coord).Count(o => o == '#');
        }

        return steps;
    }

    [Puzzle("d29aa42cda125ef62033ecda52d5d5f6")]
    public int Part3(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        var start = new Coord(grid.XMin, grid.YMin);
        var end = new Coord(grid.XMax, grid.YMax);

        var stepsRight = TraverseRight(grid, start, end);
        var stepsLeft = TraverseLeft(grid, start, end);

        return Math.Min(stepsRight, stepsLeft);
    }
    
    private static int TraverseLeft(Grid<char> grid, Coord start, Coord end) => 
        Traverse(grid, start, end, GridDirection.Right, GridDirection.Down, TurnLeft, TurnRight);

    private static int TraverseRight(Grid<char> grid, Coord start, Coord end) => 
        Traverse(grid, start, end, GridDirection.Down, GridDirection.Right, TurnRight, TurnLeft);

    private static int Traverse(Grid<char> grid,
        Coord start,
        Coord end,
        GridDirection startDir,
        GridDirection endDir,
        Action<Grid<char>> initTurn,
        Action<Grid<char>> turn)
    {
        var steps = 0;
        grid.TurnTo(startDir);
        grid.MoveTo(start);
        while (true)
        {
            if (grid.Coord == end && grid.Direction == endDir)
                break;
            
            initTurn(grid);
            for (var i = 0; i < 4; i++)
            {
                var adjCoord = grid.Coord.Forward(grid.Direction);
                var canMove = !grid.IsOutOfRange(adjCoord) && grid.ReadValueAt(adjCoord) != '.';
                if (canMove)
                {
                    grid.MoveForward();
                    break;
                }

                steps++;
                turn(grid);
            }
        }

        return steps + 1;
    }

    private static void TurnLeft(Grid<char> grid) => grid.TurnLeft();
    private static void TurnRight(Grid<char> grid) => grid.TurnRight();
}