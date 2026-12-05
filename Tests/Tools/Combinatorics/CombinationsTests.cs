using Pzl.Tools.Combinatorics;

namespace Tests.Tools.Combinatorics;

public class CombinationsTests
{
    [Fact]
    public void GeneratesAllUniqueCombinationsOfAnySize()
    {
        var result = Combinations.GetSubsets([1, 2, 3]).ToList();
        int[][] expected =
        [
            [1],
            [2],
            [2, 1],
            [3],
            [3, 1],
            [3, 2],
            [3, 2, 1]
        ];

        ListAssert.IsEquivalent(result, expected);
    }

    [Fact]
    public void GeneratesAllUniqueCombinationsOfSpecifiedSize()
    {
        var result = Combinations.GetSubsetsOfSize([1, 2, 3, 4, 5], 3).ToList();
        int[][] expected =
        [
            [1, 2, 3],
            [1, 2, 4],
            [1, 2, 5],
            [1, 3, 4],
            [1, 3, 5],
            [1, 4, 5],
            [2, 3, 4],
            [2, 3, 5],
            [2, 4, 5],
            [3, 4, 5]
        ];

        ListAssert.IsEquivalent(result, expected);
    }

    [Fact]
    public void GeneratesAllUniqueCombinationsOfMaxSize()
    {
        var result = Combinations.GetSubsetsUpTo([1, 2, 3], 2).ToList();
        int[][] expected =
        [
            [1],
            [2],
            [2, 1],
            [3],
            [3, 1],
            [3, 2]
        ];

        ListAssert.IsEquivalent(result, expected);
    }

    [Fact]
    public void GeneratesAllUniqueCombinationsOfMaxSizeWhenizeIsOne()
    {
        var result = Combinations.GetSubsetsUpTo([1], 2).ToList();
        int[][] expected = [[1]];

        ListAssert.IsEquivalent(result, expected);
    }

    [Fact]
    public void GeneratesAllCombinationsIncludingDuplicatesOfSpecifiedSize()
    {
        var result = Combinations.GetSequences([1, 2, 3], 2).ToList();
        int[][] expected =
        [
            [1, 1],
            [1, 2],
            [1, 3],
            [2, 1],
            [2, 2],
            [2, 3],
            [3, 1],
            [3, 2],
            [3, 3]
        ];

        ListAssert.IsEquivalent(result, expected);
    }

    [Fact]
    public void GeneratesCartesianProductOfLists()
    {
        var result = Combinations.CartesianProduct([[1, 2], [3, 4, 5], [6, 7]]).ToList();
        int[][] expected =
        [
            [1, 3, 6],
            [1, 3, 7],
            [1, 4, 6],
            [1, 4, 7],
            [1, 5, 6],
            [1, 5, 7],
            [2, 3, 6],
            [2, 3, 7],
            [2, 4, 6],
            [2, 4, 7],
            [2, 5, 6],
            [2, 5, 7]
        ];

        ListAssert.IsEquivalent(result, expected);
    }
    
    [Fact]
    public void GetGroupsOfSize()
    {
        var result = Combinations.GetPartitions([1, 2, 3, 4, 5, 6, 7, 8], 2).ToList();
        result.Count.Should().Be(105);
        result.First().Count.Should().Be(4);
        result.First().First().Count.Should().Be(2);
    }
    
    [Fact]
    public void GeneratesAllArrangements()
    {
        var result = Combinations.GetArrangements([1, 2, 3]).ToList();
        int[][] expected =
        [
            [1, 2, 3],
            [1, 3, 2],
            [2, 1, 3],
            [2, 3, 1],
            [3, 1, 2],
            [3, 2, 1]
        ];
        
        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void GeneratesArrangementsUpToMaxLength()
    {
        var result = Combinations.GetArrangementsUpTo([1, 2, 3], 2).Select(o => o.ToArray()).ToList();
        int[][] expected =
        [
            [],
            [1], [2], [3],
            [1, 2], [1, 3], [2, 1], [2, 3], [3, 1], [3, 2]
        ];

        result.Should().BeEquivalentTo(expected);
    }
}