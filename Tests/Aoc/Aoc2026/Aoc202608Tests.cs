using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202608Tests : PuzzleTest<Aoc202608>
{
    private const string Input = """
                                 Seed: abcde
                                 Password start: 60
                                 Password length: 8
                                 """;

    [Fact]
    public void Part1() => Sut.Part1(Input).Should().Be("dceacbed");

    [Fact]
    public void Part2() => Sut.Part2(Input).Should().Be("edebcaac");
}