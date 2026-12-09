using System.Collections;
using Pzl.Common;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.HashSets;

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

    [Puzzle("")]
    public long Part2(string input)
    {
        return 0;
        var grid = GridBuilder.BuildCharGrid(input, '#');
        grid = FillObvious(grid);
        var p1 = grid.Print();
        var time = GetScore(grid);
        return time;
    }

    private Grid<char> FillObvious(Grid<char> grid)
    {
        var changed = true;
        var hasBroken = true;
        while (changed && hasBroken)
        {
            hasBroken = false;
            changed = false;

            foreach (var coord in grid.Coords)
            {
                var v = grid.ReadValueAt(coord);
                if (v != '.')
                    continue;

                hasBroken = true;

                var c = GetChar(grid, coord);
                if (c == '.')
                    continue;

                grid.WriteValueAt(coord, c);
                changed = true;
            }
        }

        return grid;
    }

    private long GetScore(Grid<char> grid)
    {
        var start = grid.TopLeft;
        var totalSteps = grid.Width * grid.Height - grid.Values.Count(o => o == '#');
        
        var queue = new Queue<(Coord, GridDirection, int, HashSet<Coord>, long)>();
        queue.Enqueue((start.Right(), GridDirection.Right, 1, [], CalculateTime(start, grid.ReadValueAt(start))));
        // var maxSteps = 0;
        
        while (queue.Count > 0)
        {
            var (coord, dir, steps, seen, score) = queue.Dequeue();
            
            // if(steps > maxSteps)
            // {
            //     maxSteps = steps;
            //     Console.WriteLine(maxSteps);
            // }

            if (coord == start && steps == totalSteps)
                return score;

            var v = grid.ReadValueAt(coord);
            if (v != '.')
            {
                var newdir = GetDirection(dir, v);
                var newCoord = coord.Forward(newdir);
                if (!seen.Contains(newCoord))
                {
                    var newScore = CalculateTime(coord, v);
                    queue.Enqueue((newCoord, newdir, steps + 1, [.. seen, coord], score + newScore));
                }
            }
            else
            {
                GridDirection[] directions = [dir.TurnLeft(), dir, dir.TurnRight()];
                
                foreach (var newdir in directions)
                {
                    var newCoord = coord.Forward(newdir);
                    
                    if (!seen.Contains(newCoord))
                    {
                        if (!IsBlockedMoving(newdir, grid.ReadValueAt(newCoord)))
                        {
                            var newChar = GetChar(dir, newdir);
                            var newScore = CalculateTime(coord, newChar);
                            
                            queue.Enqueue((newCoord, newdir, steps + 1, [.. seen, coord], score + newScore));
                        }
                    }
                }
            }
        }

        throw new Exception("No path found");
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

    private char GetChar(GridDirection dir, GridDirection newDir)
    {
        if (dir == GridDirection.Up && newDir == GridDirection.Left)
            return '7';
        if (dir == GridDirection.Up && newDir == GridDirection.Up)
            return '|';
        if (dir == GridDirection.Up && newDir == GridDirection.Right)
            return 'F';
        if (dir == GridDirection.Right && newDir == GridDirection.Up)
            return 'J';
        if (dir == GridDirection.Right && newDir == GridDirection.Right)
            return '-';
        if (dir == GridDirection.Right && newDir == GridDirection.Down)
            return '7';
        if (dir == GridDirection.Down && newDir == GridDirection.Right)
            return 'L';
        if (dir == GridDirection.Down && newDir == GridDirection.Down)
            return '|';
        if (dir == GridDirection.Down && newDir == GridDirection.Left)
            return 'J';
        if (dir == GridDirection.Left && newDir == GridDirection.Down)
            return 'F';
        if (dir == GridDirection.Left && newDir == GridDirection.Left)
            return '-';
        if (dir == GridDirection.Left && newDir == GridDirection.Up)
            return 'L';
        throw new Exception("unknown dir");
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

    private IEnumerable<char> GetPossibleChars(Grid<char> grid, Coord coord)
    {
        var up = grid.ReadValueAt(coord.Up());
        var right = grid.ReadValueAt(coord.Right());
        var down = grid.ReadValueAt(coord.Down());
        var left = grid.ReadValueAt(coord.Left());

        if (!IsBlockedDown(up) && !IsBlockedLeft(right))
            yield return 'L';

        if (!IsBlockedLeft(right) && !IsBlockedUp(down))
            yield return 'F';

        if (!IsBlockedUp(down) && !IsBlockedRight(left))
            yield return '7';

        if (!IsBlockedRight(left) && !IsBlockedDown(up))
            yield return 'J';

        if (!IsBlockedDown(up) && !IsBlockedUp(down))
            yield return '|';
        
        if (!IsBlockedLeft(right) && !IsBlockedRight(left))
            yield return '-';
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