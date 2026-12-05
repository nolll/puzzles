using System.Collections;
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
        var instructions = input.Split(' ').Select(o => o.TrimStart('[').TrimEnd(']')).ToList();
        var sequences = CombinationGenerator.GetCombinationsFixedSize(instructions, 3).Select(o => o.ToList());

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
        var instructions = input.Split(' ').Select(o => o.TrimStart('[').TrimEnd(']')).ToList();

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

    private int Apply(int start, IEnumerable<string> sequence)
    {
        var d = start;

        foreach (var button in sequence)
        {
            if (button.Length == 1)
            {
                var num = int.Parse(button);
                d = d == 0 ? num : int.Parse($"{d}{num}");
            }
            else if (button.StartsWith('*'))
            {
                var num = int.Parse(button.TrimStart('*'));
                d *= num;
            }
            else if (button.StartsWith('/'))
            {
                var num = int.Parse(button.TrimStart('/'));
                d /= num;
            }
            else if (button.Contains("->"))
            {
                var (a, b) = button.Replace("->", "").ToCharArray();
                d = int.Parse(d.ToString().Replace(a, b));
            }
            else if (button == "oct")
            {
                d = int.Parse(Conversion.ToBaseX(d, 8));
            }
            else if (button == "bksp")
            {
                var s = d.ToString();
                if (s.Length == 1)
                    d = 0;
                else
                {
                    d = int.Parse(s[..^1]);
                }
            }
        }

        return d;
    }
}