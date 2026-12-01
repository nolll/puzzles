using Pzl.Aoc.Puzzles.Aoc2025;
using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202601Tests : PuzzleTest<Aoc202601>
{
    private const string Input = """
                                 57
                                 57
                                 55
                                 57
                                 76
                                 78
                                 57
                                 45
                                 43
                                 78
                                 43
                                 76
                                 43
                                 78
                                 57
                                 45
                                 57
                                 76
                                 43
                                 43
                                 76
                                 """;

    [Fact]
    public void Part1() => Sut.Part1(Input).Should().Be(186276);

    [Fact]
    public void Part2() => Sut.Part2(Input).Should().Be(193050);
}