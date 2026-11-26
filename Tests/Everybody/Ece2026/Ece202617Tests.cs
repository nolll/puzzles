using Pzl.Everybody.Puzzles.Ece2026;

namespace Tests.Everybody.Ece2026;

public class Ece202617Tests : PuzzleTest<Ece202617>
{
    [Fact]
    public void Part1()
    {
        const string input = """
                             ####.######
                             #.#.##..#..
                             ##.##.##..#
                             #.#.###.###
                             #.###.###.#
                             ###.##.#.##
                             """;

        Sut.Part1(input).Should().Be(21);
    }

    [Fact]
    public void Part2()
    {
        const string input = """
                             ####.######
                             #.#.##..#..
                             ##.##.##..#
                             #.#.###.###
                             #.###.###.#
                             ###.##.#.##
                             """;

        Sut.Part2(input).Should().Be(94);
    }

    [Fact]
    public void Part3()
    {
        const string input = """
                             ####.######
                             #.#.##..#..
                             ##.##.##..#
                             #.#.###.###
                             #.###.###.#
                             ###.##.#.##
                             """;

        Sut.Part3(input).Should().Be(31);
    }
}