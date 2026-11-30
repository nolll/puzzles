using Pzl.Common;
using Pzl.Tools.Combinatorics;
using Pzl.Tools.Grids.Grids2d;
using Pzl.Tools.Lists;
using Pzl.Tools.Strings;

namespace Pzl.Everybody.Puzzles.Ece2026;

[Name("The Glasscraft")]
public class Ece202619 : EverybodyEventPuzzle
{
    [Puzzle("80626b8ad6b0fe308b3d7c213bb37db9")]
    public long Part1(string input)
    {
        var (input1, input2) = input.Split(LineBreaks.Double);
        var grid1 = GridBuilder.BuildCharGrid(input1);
        var grid2 = GridBuilder.BuildCharGrid(input2);
        var resultGrid = BuildResultGrid(grid1, grid2);
        return GetScore(resultGrid);
    }

    [Puzzle("09a31262691505ffc21561dbe2dea774")]
    public long Part2(string input)
    {
        var (input1, input2) = input.Split(LineBreaks.Double);
        var grid1 = GridBuilder.BuildCharGrid(input1);

        var combinations = PermutationGenerator.GetPermutations(['C', 'M', 'Y', 'K']).Select(o => o.ToArray());
        var best = 0L;

        foreach (var combination in combinations)
        {
            var alteredInput = input2;
            for (var i = 1; i <= combination.Length; i++)
            {
                alteredInput = alteredInput.Replace(i.ToString(), combination[i - 1].ToString());
            }

            var grid2 = GridBuilder.BuildCharGrid(alteredInput);
            var resultGrid = BuildResultGrid(grid1, grid2);
            var result = GetScore(resultGrid);
            if (result > best)
                best = result;
        }

        return best;
    }

    [Puzzle("de38983d7210ac0a39397fb717cb2516")]
    public long Part3(string input)
    {
        var grid = GridBuilder.BuildCharGrid(input);
        var values = grid.Values.ToList();
        long squareCount = values.Count(o => o != 'K');
        var multiplier = squareCount / 3;
        var rest = squareCount % 3;

        return rest switch
        {
            1 => multiplier * multiplier * (multiplier + 1),
            2 => multiplier * (multiplier + 1) * (multiplier + 1),
            _ => multiplier * multiplier * multiplier
        };
    }
    
    private static long GetScore(Grid<char> grid3)
    {
        var groups = grid3.Values.GroupBy(o => o).Select(o => o.Count()).OrderByDescending(o => o);
        var top3 = groups.Take(3).ToList();

        return 1L * top3[0] * top3[1] * top3[2];
    }

    private Grid<char> BuildResultGrid(Grid<char> grid1, Grid<char> grid2)
    {
        var grid3 = new Grid<char>(grid1.Width, grid2.Height);

        foreach (var coord in grid1.Coords) 
            grid3.WriteValueAt(coord, GetColor(grid1.ReadValueAt(coord), grid2.ReadValueAt(coord)));

        return grid3;
    }
    
    private static char GetColor(char a, char b)
    {
        if (a == 'K' || b == 'K')
            return 'K';
        
        if (a == b)
            return a;

        return a switch
        {
            'Y' when b == 'M' => 'R',
            'M' when b == 'Y' => 'R',
            'Y' when b == 'C' => 'G',
            'C' when b == 'Y' => 'G',
            'C' when b == 'M' => 'B',
            'M' when b == 'C' => 'B',
            _ => throw new Exception("Invalid combination")
        };
    }
}