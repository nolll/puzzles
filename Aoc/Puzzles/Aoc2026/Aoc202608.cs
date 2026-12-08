using Pzl.Common;
using Pzl.Tools.Numbers;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

// Needed a little help from Jonathan Paulson again
[Name("Word Pass")]
public class Aoc202608 : AocPuzzle
{
    [Puzzle("99c633f199661304fd55a67c47ab0b40")]
    public string Part1(string input)
    {
        var (seed, start, length) = Parse(input);
        return GeneratePassword(seed, start, length);
    }

    [Puzzle("6576e9f9990a0e37513ee8945b890586")]
    public string Part2(string input)
    {
        var (seed, start, length) = Parse(input);
        return GeneratePassword(seed, start + 100_000_000_000_000, length);
    }

    private string GeneratePassword(string seed, long start, int length)
    {
        var chars = new List<char>();
        for (var i = 0; i < length; i++)
        {
            chars.Add(GetChar(seed, start + i - 1));
        }
        return string.Concat(chars);
    }

    private static char GetChar(string seed, long n)
    {
        while (true)
        {
            if (n < seed.Length)
                return seed[(int)n];

            var step = (long)Math.Floor(Math.Sqrt(n - seed.Length));
            while (!(seed.Length + (step - 1) * step / 2 <= n && n < seed.Length + step * (step + 1) / 2)) 
                step += 1;

            var i = n - seed.Length - (step - 1) * step / 2;
            n = step + step - 2 - i;
        }
    }

    private static (string, int, int) Parse(string input)
    {
        var seed = input.Split(LineBreaks.Single)[0].Split(": ")[1];
        var (start, length) = Numbers.IntsFromString(input);
        return (seed, start, length);
    }
}