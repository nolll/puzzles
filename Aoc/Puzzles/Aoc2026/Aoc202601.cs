using Pzl.Common;
using Pzl.Tools.Numbers;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Dusty Shed")]
public class Aoc202601 : AocPuzzle
{
    [Puzzle("973933f946046f6b6148eb7cb656f4d3")]
    public int Part1(string input) => GetSortedIds(input).TakeLast(3).Aggregate(1, (current, number) => current * number);

    [Puzzle("dba5524f741402e9a31a27cfa410f94a")]
    public int Part2(string input) => GetSortedIds(input).Take(3).Aggregate(1, (current, number) => current * number);

    private static IEnumerable<int> GetSortedIds(string input) => 
        Numbers.IntsFromString(input).GroupBy(o => o).OrderBy(o => o.Count()).Select(o => o.Key);
}