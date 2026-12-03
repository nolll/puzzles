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
        return grid.Coords.Sum(o => CountSquares(grid, o, enableRotations));
    }

    private static int CountSquares(Grid<char> grid, Coord coord, bool enableRotations)
    {
        var size = 1;
        var count = 0;
            
        while (!grid.IsOutOfRange(coord.Add(size, size)))
        {
            var rotations = enableRotations ? size : 1;
            for (var offset = 0; offset < rotations; offset++)
            {
                if (IsSquare(grid, GetCorners(coord, offset, size)))
                    count++;
            }
                
            size++;
        }

        return count;
    }

    private static Coord[] GetCorners(Coord coord, int rotationOffset, int size) =>
    [
        new(coord.X + rotationOffset, coord.Y),
        new(coord.X + size, coord.Y + rotationOffset),
        new(coord.X + size - rotationOffset, coord.Y + size),
        new(coord.X, coord.Y + size - rotationOffset)
    ];

    private static bool IsSquare(Grid<char> grid, Coord[] corners) => corners.All(o => grid.ReadValueAt(o) == '#');
}