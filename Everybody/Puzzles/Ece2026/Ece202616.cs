using Printmaster;
using Pzl.Common;
using Pzl.Tools.Strings;

namespace Pzl.Everybody.Puzzles.Ece2026;

[Name("The Sortcery")]
public class Ece202616 : EverybodyEventPuzzle
{
    [Puzzle("1253c1ef81aed55fcf4b53d93eaaf254")]
    public int Part1(string input)
    {
        var s = input;
        var variantCount = s.Distinct().Count();
        var groups = GetGroups(s);
        
        var flipCount = 0;
        while (groups.Count > variantCount)
        {
            var i = 0;
            while (i < groups.Count - variantCount)
            {
                var firstGroup = groups[i];
                var c = firstGroup[0];
                var lastIndex = groups.FindLastIndex(o => o.StartsWith(c));
                if (lastIndex > i)
                {
                    var itemsToFlip = lastIndex - i;
                    var beginning = groups.Take(i + 1);
                    var flipped = groups.Skip(i + 1).Take(itemsToFlip).Reversed();
                    var rest = groups.Skip(itemsToFlip + i + 1);
                    groups = [..beginning, ..flipped, ..rest];
                    break;
                }

                i++;
            }

            groups = GetGroups(string.Concat(groups));
            flipCount++;
        }
        
        return flipCount;
    }

    [Puzzle("7edd3cc49cdce2b9b4162b4441fca4c6")]
    public int Part2(string input)
    {
        var s = string.Concat(Enumerable.Repeat(input, 10));
        var variantCount = s.Distinct().Count();
        var groups = GetGroups(s);
        
        var flipCount = 0;
        while (groups.Count > variantCount)
        {
            var i = 0;
            while (true)
            {
                var firstGroup = groups[i];
                var c = firstGroup[0];
                var lastIndex = groups.FindLastIndex(o => o.StartsWith(c));
                if (lastIndex > i)
                {
                    var itemsToFlip = lastIndex - i;
                    var beginning = groups.Take(i + 1);
                    var flipped = groups.Skip(i + 1).Take(itemsToFlip).Reversed().ToList();
                    flipCount += flipped.Sum(o => o.Length);
                    var rest = groups.Skip(itemsToFlip + i + 1);
                    groups = [..beginning, ..flipped, ..rest];
                    break;
                }

                i++;
            }
            
            groups = GetGroups(string.Concat(groups));
        }
        
        return flipCount;
    }

    [Puzzle("")]
    public int Part3(string input)
    {
        return 0;
    }
    
    private List<string> GetGroups(string s)
    {
        var list = new List<string>();
        var current = s[0].ToString();
        for (var i = 1; i < s.Length; i++)
        {
            var c = s[i];
            if (c == current[0])
            {
                current += c;
            }
            else
            {
                list.Add(current);
                current = c.ToString();
            }
        }
        
        list.Add(current);

        return list;
    }
}