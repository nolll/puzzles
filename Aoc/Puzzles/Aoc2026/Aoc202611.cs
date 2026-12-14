using Pzl.Common;
using Pzl.Tools.Numbers;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

// Solved with a little help from koosman
[Name("Sprawling Warehouse")]
public class Aoc202611 : AocPuzzle
{
    [Puzzle("86b796fa57ac4e79e6edf72f942465e7")]
    public long Part1(string input)
    {
        var lines = input.Split(LineBreaks.Single);
        return Process(lines, 2026L);
    }

    [Puzzle("4b2fcc798f9c4a4206f8b71474770878")]
    public long Part2(string input)
    {
        var lines = input.Split(LineBreaks.Single);
        var functions = lines.Select(ParseFunction);
        var maxValue = long.MaxValue - Numbers.LongsFromString(input).Max(); // Prevent wraparound
        return CountNumbers([], [.. functions], -maxValue, maxValue, 2026, 0);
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

    private static long CountNumbers(
        Dictionary<(long, long, int), long> cache,
        (int multiplier, long delta, long? upperbound, long? lowerbound)[] functions,
        long start,
        long end,
        long target,
        int i)
    {
        var state = (start, end, i);
        if (cache.TryGetValue(state, out var value))
            return value;

        var count = 0L;
        if (i == functions.Length)
        {
            var (a, b) = new List<long>([start, end]).Order().ToArray();
            if (a <= target && target <= b)
                count = 1;
        }
        else
        {
            var (sign, delta, upperbound, lowerbound) = functions[i];
            var index = i + 1;

            if (upperbound is null && lowerbound is null)
                count = CountNumbers(cache, functions, start * sign + delta, end * sign + delta, target, index);
            
            (start, end) = new List<long>([start, end]).Order().ToArray();

            if (upperbound is not null)
            {
                var limit = upperbound.Value;

                if (limit <= start)
                {
                    count += CountNumbers(cache, functions, start, end, target, index);
                }
                else if (start < limit && limit <= end)
                {
                    count += CountNumbers(cache, functions, start * sign + delta, (limit - 1) * sign + delta, target, index);
                    count += CountNumbers(cache, functions, limit, end, target, index);
                }
                else if (end < limit)
                {
                    count += CountNumbers(cache, functions, start * sign + delta, end * sign + delta, target, index);
                }
            }
            else if (lowerbound is not null)
            {
                var limit = lowerbound.Value;

                if (limit < start)
                {
                    count += CountNumbers(cache, functions, start * sign + delta, end * sign + delta, target, index);
                }
                else if (start <= limit && limit < end)
                {
                    count += CountNumbers(cache, functions, start, limit, target, index);
                    count += CountNumbers(cache, functions, (limit + 1) * sign + delta, end * sign + delta, target, index);
                }
                else if (end <= limit)
                {
                    count += CountNumbers(cache, functions, start, end, target, index);
                }
            }
        }

        cache[state] = count;

        return count;
    }
    
    private static (int multiplier, long delta, long? upperbound, long? lowerbound) ParseFunction(string line)
    {
        var parts = line.Split(' ');
        var exp = parts[2] == "acc" ? 1 : -1;
        var delta = long.Parse(parts[2] == "acc" ? parts[4] : parts[2]);
            
        if (parts.Length <= 5)
            return (exp, delta, null, null);

        var limit = long.Parse(parts[8]);
        return parts[7] == "<" 
            ? (multiplier: exp, delta, upperbound: limit, null) 
            : (multiplier: exp, delta, null, lowerbound: limit);
    }
}
