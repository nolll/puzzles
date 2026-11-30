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
        const int radix = 10;
        var lines = input.Split(LineBreaks.Single);
        return lines.Sum(o => GetScore(o, radix));
    }

    [Puzzle("111da94b60c7a0274602f7a960d7a144")]
    public string Part2(string input)
    {
        const int radix = 11;
        var lines = input.Split(LineBreaks.Single);
        return Conversion.ToBaseX(lines.Sum(o => GetScore(o, radix)), radix);
    }

    [Puzzle("85e43232944f46f0740016263f29b32a")]
    public string Part3(string input)
    {
        const int radix = 11;
        var lines = input.Split(LineBreaks.Single);
        var sum = lines.Where(o => IsAnyValid(o, radix)).Aggregate(0L, (current, o) => current + GetSegmentCount(o));

        return Conversion.ToBaseX(sum, radix);
    }
    
    private static int GetScore(string line, int radix) => IsValid(line, radix) ? GetSegmentCount(line) : 0;
    
    private static bool IsValid(string line, int radix)
    {
        var (left, right) = line.Split(" = ");
        return GetResult(left, radix) == GetResult(right, radix);
    }
    
    private static bool IsAnyValid(string line, int radix)
    {
        if (IsValid(line, radix))
            return true;
        
        for (var i = 0; i < line.Length; i++)
        {
            var moveWithin = line.ToCharArray();
            var c = moveWithin[i];
            var moveWithinChars = Moves(moveWithin[i]);
            foreach (var moveWithinChar in moveWithinChars)
            {
                moveWithin[i] = moveWithinChar;
                var moveTest = string.Concat(moveWithin);
                if (IsValid(moveTest, radix))
                    return true;
            }
        }

        for (var i = 0; i < line.Length; i++)
        {
            for (var j = 0; j < line.Length; j++)
            {
                if (i == j)
                    continue;
                
                var removes = Removes(line[i]);
                var adds = Adds(line[j]);

                if (removes.Length == 0 || adds.Length == 0)
                    continue;
                
                foreach (var remove in removes)
                {
                    foreach (var add in adds)
                    {
                        var move = line.ToCharArray();
                        move[i] = remove;
                        move[j] = add;
                        var moveTest = string.Concat(move);
                        if (IsValid(moveTest, radix))
                            return true;
                    }
                }
            }
        }

        return false;
    }

    private static int GetSegmentCount(string line) => line.Sum(GetSegmentCount);

    private static int GetSegmentCount(char c) => c switch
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

    private static long GetResult(string calc, int radix)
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
                sum += multiplier * Conversion.FromBaseX(p, radix);
        }

        return sum;
    }

    private static char[] Moves(char c) => c switch
    {
        '0' => ['6', '9', 'A'],
        '2' or '5' => ['3'],
        '3' => ['2', '5'],
        '6' => ['0', '9', 'A'],
        '9' => ['0', '6', 'A'],
        'A' => ['0', '6', '9'],
        _ => []
    };
    
    private static char[] Removes(char c) => c switch
    {
        '6' => ['5'],
        '7' => ['1'],
        '8' => ['0', '6', '9', 'A'],
        '9' => ['3', '5'],
        '+' => ['-'],
        _ => []
    };
    
    private static char[] Adds(char c) => c switch
    {
        '0' => ['8'],
        '1' => ['7'],
        '3' => ['9'],
        '5' => ['6', '9'],
        '6' or '9' or 'A' => ['8'],
        '-' => ['+'],
        _ => []
    };
}