using Pzl.Common;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Perilous Pier")]
public class Aoc202604 : AocPuzzle
{
    private const char Wildcard = '?';

    [Puzzle("6a44f7ded1dda1979cce75ec284beaa3")]
    public int Part1(string input) => input.Split(LineBreaks.Single).Sum(Solve);

    [Puzzle("c70b4a29aadbc422a08069efa48e1593")]
    public int Part2(string input) => Solve(input.Replace(LineBreaks.Single, ""));

    private static int Solve(string line)
    {
        var patternLength = 1;

        while (true)
        {
            if (TestPatternLength(line, patternLength))
                return patternLength;

            patternLength++;
        }
    }

    private static bool TestPatternLength(string line, int patternLength)
    {
        var pattern = Enumerable.Repeat(Wildcard, patternLength).ToArray();
        
        for (var i = 0; i < line.Length; i++)
        {
            var sc = line[i];
            var pc = pattern[i % pattern.Length];

            if (sc == pc || sc == Wildcard)
                continue;

            if (pc != Wildcard)
                return false;

            pattern[i % pattern.Length] = sc;
        }
        
        return true;
    }
}