using Pzl.Common;
using Pzl.Tools.Numbers;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Lava Flows")]
public class Aoc202607 : AocPuzzle
{
    [Puzzle("eaf700b3b5eb940da7e73637b3407ade")]
    public string Part1(string input) => Solve(input, "SHOVEL");

    [Puzzle("e831b5bb0450ca9ec3d215ff9ab287d7")]
    public string Part2(string input) => Solve(input, "X");

    private string Solve(string input, string target)
    {
        var solved = Solve(Equations(ReadRules(input)));
        var result = solved[target];

        return $"{result.X},{result.Y}";
    }

    private abstract record Rule;
    private sealed record AtRule(int X, int Y) : Rule;
    private sealed record FromRule(int Dx, int Dy, string Other) : Rule;
    private sealed record BetweenRule(string First, string Second) : Rule;
    private sealed record Row(Dictionary<string, Rational> Terms, Rational X, Rational Y);

    private static Rule ParseRule(string definition)
    {
        var words = definition.Split(' ');
        if (words[0] == "at")
        {
            var (x, y) = Numbers.IntsFromString(words[1]);
            return new AtRule(x, y);
        }

        if (words[0] == "between")
            return new BetweenRule(words[1], words[3]);

        var (dx, dy) = Numbers.IntsFromString(words[0]);
        return new FromRule(dx, dy, words[2]);
    }

    private static Dictionary<string, List<Rule>> ReadRules(string input)
    {
        var rules = new Dictionary<string, List<Rule>>();
        foreach (var line in input.Split(LineBreaks.Single))
        {
            var parts = line.Split(" is ", 2);
            var name = parts[0];
            rules.TryAdd(name, []);
            rules[name].Add(ParseRule(parts[1]));
        }

        return rules;
    }

    private static void AddTerm(Dictionary<string, Rational> terms, string name, Rational amount) =>
        terms[name] = terms.TryGetValue(name, out var current) ? current + amount : amount;

    private static List<Row> Equations(Dictionary<string, List<Rule>> rules)
    {
        var rows = new List<Row>();
        foreach (var (name, nameRules) in rules)
        {
            foreach (var rule in nameRules)
            {
                var terms = new Dictionary<string, Rational>();
                AddTerm(terms, name, 1);
                var (x, y) = (0, 0);
                switch (rule)
                {
                    case AtRule at:
                        (x, y) = (at.X, at.Y);
                        break;
                    case FromRule from:
                        AddTerm(terms, from.Other, -1);
                        (x, y) = (from.Dx, from.Dy);
                        break;
                    case BetweenRule between:
                        AddTerm(terms, name, 1);
                        AddTerm(terms, between.First, -1);
                        AddTerm(terms, between.Second, -1);
                        break;
                }

                rows.Add(new Row(terms, x, y));
            }
        }

        return rows;
    }

    private static Row Subtract(Row row, Rational times, Row other)
    {
        var terms = new Dictionary<string, Rational>(row.Terms);
        foreach (var (name, amount) in other.Terms)
        {
            AddTerm(terms, name, -times * amount);
            if (terms[name].IsZero)
                terms.Remove(name);
        }

        return new Row(terms, row.X - times * other.X, row.Y - times * other.Y);
    }

    private static Dictionary<string, Row> Solve(List<Row> rows)
    {
        var solved = new Dictionary<string, Row>();
        foreach (var source in rows)
        {
            var row = source;
            foreach (var name in row.Terms.Keys.ToList())
            {
                if (solved.TryGetValue(name, out var solvedRow) && row.Terms.ContainsKey(name))
                    row = Subtract(row, row.Terms[name], solvedRow);
            }

            if (row.Terms.Count == 0)
            {
                if (!row.X.IsZero || !row.Y.IsZero)
                    throw new InvalidOperationException($"The rules contradict each other: 0 = ({row.X}, {row.Y})");
                continue;
            }

            var pivot = row.Terms.Keys.First();
            var scale = row.Terms[pivot];
            var normalized = new Row(row.Terms.ToDictionary(t => t.Key, t => t.Value / scale), row.X / scale, row.Y / scale);

            foreach (var other in solved.Keys.ToList())
            {
                var otherRow = solved[other];
                if (otherRow.Terms.TryGetValue(pivot, out var term))
                    solved[other] = Subtract(otherRow, term, normalized);
            }

            solved[pivot] = normalized;
        }

        return solved;
    }
}