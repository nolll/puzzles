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

    [Puzzle("")]
    public int Part3(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        grid.TurnTo(GridDirection.Down);
        var start = new Coord(grid.XMin, grid.YMin);
        var end = new Coord(grid.XMax, grid.YMax);
        var visitedEnd = false;
        
        var steps = 0;
        //var coords = new HashSet<Coord>();
        
        while (grid.Coord != start || !visitedEnd)
        {
            //coords.Add(grid.Coord);
            //Printr.Print(grid.Coord.Id, steps);
            if (grid.Coord == end)
                break;
            
            grid.TurnRight();
            if (grid.TryMoveForward())
            {
                if (grid.ReadValue() == '.')
                {
                    grid.MoveBackward();
                }
                else
                {
                    continue;
                }
            }
            
            grid.TurnLeft();
            if (grid.TryMoveForward())
            {
                if (grid.ReadValue() == '.')
                {
                    grid.MoveBackward();
                }
                else
                {
                    steps += 1;
                    continue;
                }
            }
            
            grid.TurnLeft();
            if (grid.TryMoveForward())
            {
                if (grid.ReadValue() == '.')
                {
                    grid.MoveBackward();
                }
                else
                {
                    steps += 2;
                    continue;
                }
            }
            
            grid.TurnLeft();
            if (grid.TryMoveForward())
            {
                if (grid.ReadValue() == '.')
                {
                    grid.MoveBackward();
                }
                else
                {
                    steps += 3;
                }
            }

            steps += 1;
        }
        
        // grid.WriteValueAt(coords, 'O');
        // Console.WriteLine();
        // Console.WriteLine(grid.Print());
        
        return steps;

    }
}