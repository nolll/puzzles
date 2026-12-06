using Pzl.Common;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.HashSets;
using Pzl.Tools.Numbers;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Obscured Airfield")]
public class Aoc202606 : AocPuzzle
{
    [Puzzle("db3773cdd4aa7c677d0d7b5276a6f31c")]
    public int Part1(string input)
    {
        var nodes = GetNodes(input);
        var path = GetDiagonalPath(nodes);
        return path.Skip(path.Count / 2).First();
    }
    
    [Puzzle("15d6777dd8bc657241e314c788daeaf7")]
    public string Part2(string input, Coord[]? orientationCoords = null, int? searchFor = null)
    {
        orientationCoords ??= [new(47, 30), new(29, 59), new(56, 35)];
        
        var nodes = GetNodes(input);
        var path = GetDiagonalPath(nodes);
        var grid = new Grid<int>(path.Count, path.Count);
        
        var distance = 0;
        
        foreach (var id in path)
        {
            var coord = new Coord(distance, distance);
            grid.WriteValueAt(coord, id);
            distance++;
        }
        
        var seen = new HashSet<int>(path);

        for (var x = 1; x < grid.Width; x += 2)
        {
            var coord = new Coord(x, 0);
            var dir = GridDirection.Right;
            
            while (!grid.IsOutOfRange(coord))
            {
                var candidates = new List<int>();
                var requiredNeighbors = grid.OrthogonalAdjacentValuesTo(coord).Where(o => o != 0).ToList();
                foreach (var node in nodes)
                {
                    if (seen.Contains(node.Key))
                        continue;
                    
                    if (requiredNeighbors.All(o => node.Value.Contains(o)))
                        candidates.Add(node.Key);
                }
                
                var v = candidates.First();
                seen.Add(v);
                grid.WriteValueAt(coord, v);
                coord = coord.Forward(dir);
                dir = dir == GridDirection.Right ? GridDirection.Down : GridDirection.Right;
            }
        }

        for (var y = 1; y < grid.Height; y += 2)
        {
            var coord = new Coord(0, y);
            var dir = GridDirection.Down;
            
            while (!grid.IsOutOfRange(coord))
            {
                var candidates = new List<int>();
                var requiredNeighbors = grid.OrthogonalAdjacentValuesTo(coord).Where(o => o != 0).ToList();
                foreach (var node in nodes)
                {
                    if (seen.Contains(node.Key))
                        continue;

                    if (requiredNeighbors.All(o => node.Value.Contains(o)))
                        candidates.Add(node.Key);
                }
                var v = candidates.First();
                seen.Add(v);
                grid.WriteValueAt(coord, v);
                coord = coord.Forward(dir);
                dir = dir == GridDirection.Right ? GridDirection.Down : GridDirection.Right;
            }
        }
        
        grid = RotateGrid(orientationCoords, grid);
        var targetIdPos = TransposeTarget(searchFor ?? 2026, grid, orientationCoords[0]);
        return targetIdPos.Id;
    }

    private Grid<int> RotateGrid(Coord[] orientationCoords, Grid<int> grid)
    {
        var rotated = grid.Clone();
        var id1Pos = orientationCoords[0];
        var id2Pos = orientationCoords[1];
        var id3Pos = orientationCoords[2];
        
        var id2Dist = new Coord(id1Pos.X - id2Pos.X, id1Pos.Y - id2Pos.Y);
        var id3Dist = new Coord(id1Pos.X - id3Pos.X, id1Pos.Y - id3Pos.Y);

        for (var i = 0; i < 4; i++)
        {
            if (CheckRotation(rotated, id2Dist, id3Dist))
                break;

            rotated = rotated.FlipHorizontal();
            if (CheckRotation(rotated, id2Dist, id3Dist))
                break;

            rotated = rotated.FlipHorizontal();
            
            rotated = rotated.FlipVertical();
            if (CheckRotation(rotated, id2Dist, id3Dist))
                break;
            
            rotated = rotated.FlipVertical();

            rotated = rotated.RotateRight();
        }

        return rotated;
    }

    private static Coord TransposeTarget(int searchFor, Grid<int> grid, Coord requiredId1Pos)
    {
        var targetIdPos = grid.FindCoords(searchFor).First();
        var id1ActualPos = grid.FindCoords(1).First();
        var diff = new Coord(id1ActualPos.X - requiredId1Pos.X, id1ActualPos.Y - requiredId1Pos.Y);

        return new Coord(targetIdPos.X - diff.X, targetIdPos.Y - diff.Y);
    }

    private bool CheckRotation(Grid<int> grid, Coord id2Dist, Coord id3Dist)
    {
        var id1Pos = grid.FindCoords(1).First();
        var id2Pos = grid.FindCoords(2).First();
        var id3Pos = grid.FindCoords(3).First();

        var newId2Dist = new Coord(id1Pos.X - id2Pos.X, id1Pos.Y - id2Pos.Y);
        var newId3Dist = new Coord(id1Pos.X - id3Pos.X, id1Pos.Y - id3Pos.Y);

        return newId2Dist == id2Dist && newId3Dist == id3Dist;
    }

    private static Dictionary<int, HashSet<int>> GetNodes(string input)
    {
        var lines = input.Split(LineBreaks.Single);
        var nodes = new Dictionary<int, HashSet<int>>();

        foreach (var line in lines)
        {
            var nums = Numbers.IntsFromString(line.Replace('-', ','));
            var source = nums[0];
            var targets = nums.Skip(1).ToArray();
            if (!nodes.ContainsKey(source))
                nodes.Add(source, []);

            foreach (var target in targets)
            {
                nodes[source].Add(target);
                if (!nodes.ContainsKey(target))
                    nodes.Add(target, []);
                nodes[target].Add(source);
            }
        }

        return nodes;
    }
    
    private static List<int> GetDiagonalPath(Dictionary<int, HashSet<int>> nodes)
    {
        var corners = nodes.Where(o => o.Value.Count == 2).Select(o => o.Key);
        var current = corners.First();

        var seen = new HashSet<int>();
        var path = new List<int> { current };
        seen.Add(current);

        while (true)
        {
            var adj = nodes[current].Where(o => !seen.Contains(o)).ToArray();
            current = nodes.First(o => !seen.Contains(o.Key) && o.Value.Contains(adj[0]) && o.Value.Contains(adj[1])).Key;
            path.Add(current);
            seen.AddRange(adj);
            seen.Add(current);
            if (nodes[current].Count == 2)
                break;
        }

        return path;
    }
}