using Pzl.Common;
using Pzl.Tools.Lists;
using Pzl.Tools.Numbers;
using Pzl.Tools.Strings;

namespace Pzl.Everybody.Puzzles.Ece2026;

[Name("The Matchmatics")]
public class Ece202620 : EverybodyEventPuzzle
{
    [Puzzle("270c0f9eddcad5b31017cd88740002a1")]
    public int Part1(string input)
    {
        var lines = input.Split(LineBreaks.Single);
        return lines.Sum(GetScoreBase10);
    }

    [Puzzle("111da94b60c7a0274602f7a960d7a144")]
    public string Part2(string input)
    {
        var lines = input.Split(LineBreaks.Single);
        return Conversion.ToBaseX(lines.Sum(GetScoreBase11), 11, "0123456789A");
    }

    [Puzzle("")]
    public int Part3(string input)
    {
        return 0;
    }
    
    private int GetScoreBase10(string input)
    {
        var (left, right) = input.Split(" = ");
        var leftNum = GetResultBase10(left);
        var rightNum = GetResultBase10(right);
        return leftNum == rightNum ? GetSegmentCount(input) : 0;
    }
    
    private int GetScoreBase11(string input)
    {
        var (left, right) = input.Split(" = ");
        var leftNum = GetResultBase11(left);
        var rightNum = GetResultBase11(right);
        return leftNum == rightNum ? GetSegmentCount(input) : 0;
    }

    private int GetSegmentCount(string line) => line.Replace(" ", "").ToCharArray().Sum(GetCharScore);

    private static int GetCharScore(char c)
    {
        return c switch
        {
            '0' => 6,
            '1' => 2,
            '2' or '3' => 5,
            '4' => 4,
            '5' => 5,
            '6' => 6,
            '7' => 3,
            '8' => 7,
            '9' => 6,
            'A' => 6,
            '-' => 1,
            '+' or '=' => 2,
            _ => 0
        };
    }

    private static int GetResultBase10(string calc)
    {
        var sum = 0;
        var isPos = true;
        var characters = calc.Replace(" ", "").ToCharArray();
        foreach (var c in characters)
        {
            var multiplier = isPos ? 1 : -1;
            if (char.IsDigit(c))
                sum += multiplier * int.Parse(c.ToString());
            else
                isPos = c == '+';
        }

        return sum;
    }
    
    private static long GetResultBase11(string calc)
    {
        var sum = 0L;
        var isPos = true;
        var parts = calc.Split(" ").ToList();
        foreach (var p in parts)
        {
            var multiplier = isPos ? 1 : -1;
            if (p is "+" or "-")
                isPos = p == "+";
            else
                sum += multiplier * Conversion.FromBaseX(p, 11);
        }

        return sum;
    }
}