using Pzl.Common;
using Pzl.Tools.Grids.Grids2d;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Foggy Forest")]
public class Aoc202603 : AocPuzzle
{
    [Puzzle("67899fe19414ce47fb15e3a0f6459966")]
    public int Part1(string input) => Solve(input, false);

    [Puzzle("6f62b5b7e1c3d15b9c49f61cdee9b9d0")]
    public int Part2(string input) => Solve(input, true);

    private static int Solve(string input, bool enableRotations)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        return grid.Coords.Aggregate(0, (current, coord) => CountSquares(enableRotations, coord, grid, current));
    }

    private static int CountSquares(bool enableRotations, Coord coord, Grid<char> grid, int count)
    {
        var size = 1;
            
        while (true)
        {
            var rotations = enableRotations ? size : 1;
            for (var offset = 0; offset < rotations; offset++)
            {
                var corners = GetCorners(coord, offset, size);
                if (IsOutOfRange(grid, corners))
                    return count;
                    
                if (IsSquare(grid, corners))
                    count++;
            }
                
            size++;
        }
    }

    private static Coord[] GetCorners(Coord coord, int rotationOffset, int size) =>
    [
        new(coord.X + rotationOffset, coord.Y),
        new(coord.X + size, coord.Y + rotationOffset),
        new(coord.X + size - rotationOffset, coord.Y + size),
        new(coord.X, coord.Y + size - rotationOffset)
    ];

    private static bool IsOutOfRange(Grid<char> grid, Coord[] corners) => corners.Any(grid.IsOutOfRange);
    private static bool IsSquare(Grid<char> grid, Coord[] corners) => corners.All(o => grid.ReadValueAt(o) == '#');
}