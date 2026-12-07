using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202607Tests : PuzzleTest<Aoc202607>
{
    [Fact]
    public void Part1()
    {
        const string input = """
                             A is at 10606,13707
                             B is +17,-161 from A
                             C is -91,+60 from D
                             E is at 10379,13888
                             G is +0,-0 from H
                             SHOVEL is between F and C
                             F is at 9960,13817
                             D is between E and B
                             """;

        Sut.Part1(input).Should().Be("10185,13797");
    }
}