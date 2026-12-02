using Pzl.Common;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Fulminating Farmland")]
public class Aoc202602 : AocPuzzle
{
    private const string Waypoints = "roygbv";

    [Puzzle("c9c172e2339ffe2979095f59e816c46e")]
    public int Part1(string input)
    {
        var indexes = new Dictionary<char, int>();
        for (var i = 0; i < Waypoints.Length; i++) 
            indexes.Add(Waypoints[i], i);
        
        var pos = 0;
        var totalDistance = 0;
        
        foreach (var c in input)
        {
            var index = indexes[c];
            var distance = GetDistance(pos, index);

            pos = index;
            totalDistance += distance;
        }
        
        return totalDistance;
    }

    [Puzzle("7d6d30c201cb4f12ce165de9aeccf88c")]
    public int Part2(string input)
    {
        var indexes = new Dictionary<char, int>();
        for (var i = 0; i < Waypoints.Length; i++) 
            indexes.Add(Waypoints[i], i);

        var pos = 0;
        var totalDistance = 0;
        
        var groups = input.GroupBy(o => o).ToDictionary(o => indexes[o.Key], o => o.Count());
        while (groups.Values.Any(o => o > 0))
        {
            var bestIndex = pos;
            while (!groups.ContainsKey(bestIndex) || groups[bestIndex] == 0) 
                bestIndex = (bestIndex - 1 + Waypoints.Length) % Waypoints.Length;

            var distance = GetDistance(pos, bestIndex);

            totalDistance += distance + (groups[bestIndex] - 1) * Waypoints.Length;
            groups[bestIndex] = 0;
            pos = bestIndex;
        }
        
        return totalDistance;
    }

    private static int GetDistance(int pos, int target)
    {
        var distance = (target - pos + Waypoints.Length) % Waypoints.Length;
        if (distance == 0)
            distance = Waypoints.Length;
        return distance;
    }
}