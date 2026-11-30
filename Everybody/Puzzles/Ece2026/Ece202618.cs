using Pzl.Common;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.Numbers;
using Pzl.Tools.Strings;

namespace Pzl.Everybody.Puzzles.Ece2026;

[Name("The Keyometry")]
public class Ece202618 : EverybodyEventPuzzle
{
    [Puzzle("bd76de7e1c47f73e3192b8872a37e4fe")]
    public long Part1(string input) => Solve(input);

    [Puzzle("96c434c58abba1f555b1c6711330b75a")]
    public long Part2(string input) => Solve(input);

    [Puzzle("d2f350de83cbc5a30e40166deb5d6e3f")]
    public long Part3(string input) => Solve(input);

    private static long Solve(string input)
    {
        var stacks = CleanStacks(Parse(input));
        var mould = 0L;
        var height = 0L;
        var lastx = 0L;
        var lastw = 1L;

        foreach (var stack in stacks)
        {
            var fillHeight = Math.Min(height, stack.Y);
            var fillLength = Math.Max(0, stack.X - lastx - 1 - (lastw - 1));
            mould += fillLength * fillHeight + stack.Y * stack.W;
            lastx = stack.X;
            lastw = stack.W;
            height = stack.Y;
        }

        return mould;
    }

    private static IEnumerable<(long X, long Y, long W)> CleanStacks(List<(long X, long Y, long W)> stacks)
    {
        for (var i = 0; i < stacks.Count; i++)
        {
            var stack = stacks[i];
            var before = stacks.Take(i).Any(o => o.Y > stack.Y);
            var after = stacks.Skip(i + 1).Any(o => o.Y > stack.Y);
            if (!(before && after))
                yield return stack;
        }
    }

    private static List<(long X, long Y, long W)> Parse(string input) => [.. input.Split(LineBreaks.Single).Select(ParseStack)];

    private static (long X, long Y, long W) ParseStack(string line)
    {
        var nums = Numbers.LongsFromString(line);
        var w = nums.Length == 3 ? nums[2] : 1;
        return (nums[0], nums[1], w);
    }
}