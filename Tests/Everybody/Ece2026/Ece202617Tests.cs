using Pzl.Everybody.Puzzles.Ece2026;

namespace Tests.Everybody.Ece2026;

public class Ece202617Tests : PuzzleTest<Ece202617>
{
    private const string Input = """
                                 ####.######
                                 #.#.##..#..
                                 ##.##.##..#
                                 #.#.###.###
                                 #.###.###.#
                                 ###.##.#.##
                                 """;

    [Fact]
    public void Part1() => Sut.Part1(Input).Should().Be(21);

    [Fact]
    public void Part2() => Sut.Part2(Input).Should().Be(94);

    [Fact]
    public void Part3() => Sut.Part3(Input).Should().Be(31);
}