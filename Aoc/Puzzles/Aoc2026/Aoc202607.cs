using Pzl.Common;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.Numbers;
using Pzl.Tools.Strings;

namespace Pzl.Aoc.Puzzles.Aoc2026;

[Name("Lava Flows")]
public class Aoc202607 : AocPuzzle
{
    [Puzzle("eaf700b3b5eb940da7e73637b3407ade")]
    public string Part1(string input)
    {
        var lines = input.Split(LineBreaks.Single);
        var rules = new Dictionary<string, Rule>();

        foreach (var line in lines)
        {
            var parts = line.Split(' ');
            var name = parts[0];
            if (rules.ContainsKey(name))
                continue;
            
            if (line.Contains(" is at "))
            {
                var (x, y) = Numbers.IntsFromString(parts.Last());
                rules.Add(name, new ConcreteRule(new Coord(x, y)));
            }
            else if (line.Contains(" between "))
            {
                rules.Add(name, new BetweenRule(rules, parts[3], parts[5]));
            }
            else
            {
                var (x, y) = Numbers.IntsFromString(parts[2]);
                rules.Add(name, new RelativeRule(rules, parts.Last(), new Coord(x, y)));
            }
        }

        return rules["SHOVEL"].Coord.Id;
    }

    [Puzzle("")]
    public string Part2(string input)
    {
        return "";
        var lines = input.Split(LineBreaks.Single).ToHashSet();
        var dict = new Dictionary<string, Coord>();
        
        var removes = new HashSet<string>();
        foreach (var line in lines)
        {
            if (line.Contains(" is at "))
            {
                var parts = line.Split(' ');
                var name = parts[0];
            
                var (x, y) = Numbers.IntsFromString(parts.Last());
                dict.Add(name, new Coord(x, y));
                removes.Add(line);
            }
        }
        
        foreach (var line in removes)
        {
            lines.Remove(line);
        }
        
        var pass = 0;
        while (pass < 500)
        {
            removes = new HashSet<string>();
            foreach (var line in lines)
            {
                var parts = line.Split(' ');
                if (line.Contains(" between "))
                {
                    var between = parts[0];
                    var left = parts[3];
                    var right = parts[5];
                    if (dict.ContainsKey(left) && dict.ContainsKey(right))
                    {
                        var leftCoord = dict[left];
                        var rightCoord = dict[right];
                        var maxx = Math.Max(leftCoord.X, rightCoord.X);
                        var maxy = Math.Max(leftCoord.Y, rightCoord.Y);
                        var minx = Math.Min(leftCoord.X, rightCoord.X);
                        var miny = Math.Min(leftCoord.Y, rightCoord.Y);
                        var diffx = maxx - minx;
                        var diffy = maxy - miny;
                        var resx = maxx - diffx / 2;
                        var resy = maxy - diffy / 2;
                        var newCoord = new Coord(resx, resy);
                        dict.Add(between, newCoord);
                        removes.Add(line);
                    }
                    else if (dict.ContainsKey(between) && dict.ContainsKey(right))
                    {
                        var betweenCoord = dict[between];
                        var rightCoord = dict[right];
                        var maxx = Math.Max(betweenCoord.X, rightCoord.X);
                        var maxy = Math.Max(betweenCoord.Y, rightCoord.Y);
                        var minx = Math.Min(betweenCoord.X, rightCoord.X);
                        var miny = Math.Min(betweenCoord.Y, rightCoord.Y);
                        var diffx = maxx - minx;
                        var diffy = maxy - miny;
                        var resx = maxx + diffx;
                        var resy = maxy + diffy;
                        var newCoord = new Coord(resx, resy);
                        dict.Add(left, newCoord);
                        removes.Add(line);
                    }
                    else if (dict.ContainsKey(between) && dict.ContainsKey(left))
                    {
                        var betweenCoord = dict[between];
                        var leftCoord = dict[left];
                        var maxx = Math.Max(betweenCoord.X, leftCoord.X);
                        var maxy = Math.Max(betweenCoord.Y, leftCoord.Y);
                        var minx = Math.Min(betweenCoord.X, leftCoord.X);
                        var miny = Math.Min(betweenCoord.Y, leftCoord.Y);
                        var diffx = maxx - minx;
                        var diffy = maxy - miny;
                        var resx = maxx + diffx;
                        var resy = maxy + diffy;
                        var newCoord = new Coord(resx, resy);
                        dict.Add(right, newCoord);
                        removes.Add(line);
                    }
                }
                else if (line.Contains(" from "))
                {
                    var name = parts[0];
                    var other = parts[4];
                    var (dx, dy) = Numbers.IntsFromString(parts[2]);
                    if (!dict.ContainsKey(name) && dict.ContainsKey(other))
                    {
                        var otherCoord = dict[other];
                        var newCoord = new Coord(otherCoord.X + dx, otherCoord.Y + dy);
                        dict.Add(name, newCoord);
                        removes.Add(line);
                    }
                    
                    name = parts[4];
                    other = parts[0];
                    if (!dict.ContainsKey(name) && dict.ContainsKey(other))
                    {
                        var otherCoord = dict[other];
                        var newCoord = new Coord(otherCoord.X - dx, otherCoord.Y - dy);
                        dict.Add(name, newCoord);
                        removes.Add(line);
                    }
                }
            }

            foreach (var line in removes)
            {
                lines.Remove(line);
            }
            
            pass++;
        }
        
        return dict["X"].Id;
    }

    private abstract class Rule
    {
        public abstract Coord Coord { get; }
    }

    private class ConcreteRule(Coord coord) : Rule
    {
        public override Coord Coord => coord;
    }

    private class RelativeRule(Dictionary<string, Rule> rules, string other, Coord distance) : Rule
    {
        public override Coord Coord
        {
            get
            {
                if (!rules.TryGetValue(other, out var rule))
                    return new Coord();
                
                var otherCoord = rule.Coord;
                return new Coord(otherCoord.X + distance.X, otherCoord.Y + distance.Y);
            }
        }
    }
    
    private class BetweenRule(Dictionary<string, Rule> rules, string from, string to) : Rule
    {
        public override Coord Coord
        {
            get
            {
                if (!rules.TryGetValue(from, out var fromRule))
                    return new Coord();
                
                if (!rules.TryGetValue(to, out var toRule))
                    return new Coord();

                var fromCoord = fromRule.Coord;
                var toCoord = toRule.Coord;
                var maxx = Math.Max(fromCoord.X, toCoord.X);
                var maxy = Math.Max(fromCoord.Y, toCoord.Y);
                var minx = Math.Min(fromCoord.X, toCoord.X);
                var miny = Math.Min(fromCoord.Y, toCoord.Y);
                var diffx = maxx - minx;
                var diffy = maxy - miny;
                var resx = maxx - diffx / 2;
                var resy = maxy - diffy / 2;
                return new Coord(resx, resy);
            }
        }
    }
}