using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202606Tests : PuzzleTest<Aoc202606>
{
    private const string Input = """
                                 7-8
                                 6-9,8
                                 1-4,6
                                 5-7,6,2
                                 9-2,4
                                 3-1
                                 8-3
                                 """;

    [Fact]
    public void Part1() => Sut.Part1(Input).Should().Be(6);

    [Fact]
    public void Part2() => Sut.Part2(Input, [new(11, 20), new(10, 22), new(12, 20)], 7).Should().Be("12,22");
}