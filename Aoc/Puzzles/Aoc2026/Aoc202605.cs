using Pzl.Common;
using Pzl.Tools.Combinatorics;
using Pzl.Tools.Numbers;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Rhythmic Factory")]
public class Aoc202605 : AocPuzzle
{
    [Puzzle("db2cd40934e3c454847588d3de3c1c3f")]
    public int Part1(string input)
    {
        var instructions = Parse(input);
        var sequences = Combinations.GetSequences(instructions, 3).Select(o => o.ToList());

        var nums = new HashSet<int>(0);
        foreach (var sequence in sequences)
        {
            nums.Add(Apply(0, sequence.Take(1)));
            nums.Add(Apply(0, sequence.Take(2)));
            nums.Add(Apply(0, sequence));
        }

        return nums.Sum();
    }

    [Puzzle("de8a37b3fe8133cf51f57834e166e319")]
    public int Part2(string input)
    {
        var instructions = Parse(input);

        var queue = new Queue<int>([0]);
        var seen = new HashSet<int>(0);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var instruction in instructions)
            {
                var next = Apply(current, [instruction]);
                if (next < 10000 && seen.Add(next))
                    queue.Enqueue(next);
            }
        }

        return seen.Sum();
    }

    private int Apply(int start, IEnumerable<string> sequence) => sequence.Aggregate(start, (current, button) => Apply(button, current));

    private static int Apply(string button, int d)
    {
        if (button.Length == 1)
            return Add(button, d);
        if (button.StartsWith('*'))
            return Multiply(button, d);
        if (button.StartsWith('/'))
            return Divide(button, d);
        if (button.Contains("->"))
            return Swap(button, d);
        if (button == "oct")
            return Convert(d);
        return Remove(d);
    }

    private static int Add(string button, int d) => d == 0 ? int.Parse(button) : int.Parse($"{d}{button}");
    private static int Multiply(string button, int d) => d * int.Parse(button.TrimStart('*'));
    private static int Divide(string button, int d) => d / int.Parse(button.TrimStart('/'));

    private static int Swap(string button, int d)
    {
        var (a, b) = button.Replace("->", "").ToCharArray();
        return int.Parse(d.ToString().Replace(a, b));
    }

    private static int Convert(int d) => int.Parse(Conversion.ToBaseX(d, 8));

    private static int Remove(int d)
    {
        var s = d.ToString();
        return s.Length == 1 ? 0 : int.Parse(s[..^1]);
    }
    
    private static List<string> Parse(string input) => [.. input.Split(' ').Select(o => o.TrimStart('[').TrimEnd(']'))];
}