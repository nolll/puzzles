using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202605Tests : PuzzleTest<Aoc202605>
{
    [Fact]
    public void Part1() => Sut.Part1("[9] [*9] [/2] [1->9] [oct] [bksp]").Should().Be(4268);

    [Fact]
    public void Part2() => Sut.Part2("[9] [*9] [/2] [1->9] [oct] [bksp]").Should().Be(35332647);
}