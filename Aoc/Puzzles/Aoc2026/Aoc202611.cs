using System.Diagnostics;
using Printmaster;
using Pzl.Common;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Sprawling Warehouse")]
public class Aoc202611 : AocPuzzle
{
    [Puzzle("86b796fa57ac4e79e6edf72f942465e7")]
    public long Part1(string input)
    {
        var lines = input.Split(LineBreaks.Single);
        return Process(lines, 2026L);
    }

    private static long Process(string[] lines, long acc)
    {
        foreach (var line in lines)
        {
            var parts = line.Split(' ');

            var performOperation = true;
            if (parts.Length > 5)
            {
                var comparison = parts[7];
                var compn = long.Parse(parts[8]);
                performOperation = comparison == "<" && acc < compn || comparison == ">" && acc > compn;
            }

            if (!performOperation)
                continue;

            acc = parts[2] == "acc" 
                ? acc + long.Parse(parts[4])
                : long.Parse(parts[2]) - acc;
        }

        return acc;
    }

    [Puzzle("")]
    public int Part2(string input)
    {
        var lines = input.Split(LineBreaks.Single);
        return 0;
    }
}