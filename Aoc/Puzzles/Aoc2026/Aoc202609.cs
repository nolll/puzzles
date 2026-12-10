using Pzl.Common;
using Pzl.Tools.Grids.Grids2d;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Peaceful Parlor")]
public class Aoc202609 : AocPuzzle
{
    [Puzzle("8d41e9b66cb5c6e595c53fdd1bc69070")]
    public long Part1(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input, '#');
        grid = FillObvious(grid);
        return CalculateTime(grid);
    }

    [Puzzle("b250a5d8d01e69f2e717987a7fcbfaf7")]
    public long Part2(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input, '#');
        grid = FillAll(grid);
        return CalculateTime(grid);
    }

    private Grid<char> FillObvious(Grid<char> grid)
    {
        var changed = true;
        while (changed)
        {
            changed = false;

            foreach (var coord in grid.Coords)
            {
                var v = grid.ReadValueAt(coord);
                if (v != '.')
                    continue;

                var c = GetChar(grid, coord);
                if (c == '.')
                    continue;

                grid.WriteValueAt(coord, c);
                changed = true;
            }
        }

        return grid;
    }
    
    private Grid<char> FillAll(Grid<char> grid)
    {
        while (grid.Values.Any(o => o == '.'))
        {
            grid = FillObvious(grid);

            foreach (var coord in grid.Coords)
            {
                var v = grid.ReadValueAt(coord);
                if (v != '.')
                    continue;

                var directionCoords = GridDirection.Orthogonal
                    .Select(o => (Direction: o, Coord: coord.Forward(o), Value: grid.ReadValueAt(coord.Forward(o)))).ToList();
                
                var connections = directionCoords
                    .Where(o => o.Value != '.' && !IsBlockedMoving(o.Direction, o.Value))
                    .ToHashSet();
                
                var possibleTargets = directionCoords.Where(o => o.Value == '.').ToList();

                if (connections.Count != 1 || possibleTargets.Count > 2)
                    continue;

                var connection = connections.First();
                var endedAt = FollowPath(grid, connection.Coord, connection.Direction);
                if (possibleTargets.Select(o => o.Coord).ToHashSet().Contains(endedAt))
                    possibleTargets = possibleTargets.Where(o => o.Coord != endedAt).ToList();

                if (possibleTargets.Count != 1)
                    continue;
                
                var c = GetCharForConnections(connection.Direction, possibleTargets.First().Direction);
                grid.WriteValueAt(coord, c);
                break;
            }
        }

        return grid;
    }

    private Coord FollowPath(Grid<char> grid, Coord current, GridDirection dir)
    {
        while (grid.ReadValueAt(current) != '.')
        {
            dir = GetDirection(dir, grid.ReadValueAt(current));
            current = current.Forward(dir);
        }

        return current;
    }

    private GridDirection GetDirection(GridDirection dir, char c)
    {
        if (dir == GridDirection.Up)
        {
            if (c == '7')
                return GridDirection.Left;
            if (c == '|')
                return GridDirection.Up;
            if (c == 'F')
                return GridDirection.Right;
        }

        if (dir == GridDirection.Right)
        {
            if (c == 'J')
                return GridDirection.Up;
            if (c == '-')
                return GridDirection.Right;
            if (c == '7')
                return GridDirection.Down;
        }

        if (dir == GridDirection.Down)
        {
            if (c == 'L')
                return GridDirection.Right;
            if (c == '|')
                return GridDirection.Down;
            if (c == 'J')
                return GridDirection.Left;
        }

        if (c == 'F')
            return GridDirection.Down;
        if (c == '-')
            return GridDirection.Left;
        return GridDirection.Up;
    }

    private bool IsBlockedMoving(GridDirection dir, char c)
    {
        if (dir == GridDirection.Up)
            return c is '#' or '-' or 'L' or 'J';
        if (dir == GridDirection.Right)
            return c is '#' or '|' or 'L' or 'F';
        if (dir == GridDirection.Down)
            return c is '#' or '-' or '7' or 'F';
        return c is '#' or '|' or 'J' or '7';
    }

    private char GetCharForConnections(GridDirection a, GridDirection b)
    {
        if(a == b)
            throw new Exception("Directions can't be equal");

        if (a == GridDirection.Up)
        {
            if (b == GridDirection.Right)
                return 'L';
            
            if (b == GridDirection.Down)
                return '|';
            
            if (b == GridDirection.Left)
                return 'J';
        }
        
        if (a == GridDirection.Right)
        {
            if (b == GridDirection.Up)
                return 'L';
            
            if (b == GridDirection.Down)
                return 'F';
            
            if (b == GridDirection.Left)
                return '-';
        }
        
        if (a == GridDirection.Down)
        {
            if (b == GridDirection.Left)
                return '7';
            
            if (b == GridDirection.Up)
                return '|';
            
            if (b == GridDirection.Right)
                return 'F';
        }
        
        if (a == GridDirection.Left)
        {
            if (b == GridDirection.Up)
                return 'J';
            
            if (b == GridDirection.Right)
                return '-';
            
            if (b == GridDirection.Down)
                return '7';
        }

        throw new Exception("Unknown combination");
    }
    
    private char GetChar(Grid<char> grid, Coord coord)
    {
        var up = grid.ReadValueAt(coord.Up());
        var right = grid.ReadValueAt(coord.Right());
        var down = grid.ReadValueAt(coord.Down());
        var left = grid.ReadValueAt(coord.Left());

        if (IsBlockedDown(up) && IsBlockedLeft(right))
            return '7';

        if (IsBlockedLeft(right) && IsBlockedUp(down))
            return 'J';

        if (IsBlockedUp(down) && IsBlockedRight(left))
            return 'L';

        if (IsBlockedRight(left) && IsBlockedDown(up))
            return 'F';

        if (CanConnectDown(up) && CanConnectLeft(right))
            return 'L';

        if (CanConnectLeft(right) && CanConnectUp(down))
            return 'F';

        if (CanConnectUp(down) && CanConnectRight(left))
            return '7';

        if (CanConnectRight(left) && CanConnectDown(up))
            return 'J';

        if (CanConnectDown(up) && CanConnectUp(down))
            return '|';

        if (IsBlockedLeft(right) && IsBlockedRight(left))
            return '|';

        if (CanConnectLeft(right) && CanConnectRight(left))
            return '-';

        if (IsBlockedDown(up) && IsBlockedUp(down))
            return '-';

        return '.';
    }

    private bool CanConnectDown(char v) => v is 'F' or '7' or '|';
    private bool CanConnectLeft(char v) => v is 'J' or '7' or '-';
    private bool CanConnectUp(char v) => v is 'J' or 'L' or '|';
    private bool CanConnectRight(char v) => v is 'L' or 'F' or '-';

    private bool IsBlockedDown(char v) => v is 'J' or 'L' or '-' or '#';
    private bool IsBlockedLeft(char v) => v is 'F' or 'L' or '|' or '#';
    private bool IsBlockedUp(char v) => v is 'F' or '7' or '-' or '#';
    private bool IsBlockedRight(char v) => v is 'J' or '7' or '|' or '#';

    private long CalculateTime(Grid<char> grid) => grid.Coords.Sum(o => CalculateTime(o, grid.ReadValueAt(o)));
    private long CalculateTime(Coord coord, char c) => GetCharTime(c) * (1L + coord.Y + coord.X * 1000L);

    private static long GetCharTime(char c) => c switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0
    };
}