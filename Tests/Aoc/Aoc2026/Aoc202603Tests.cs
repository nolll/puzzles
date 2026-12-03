using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202603Tests : PuzzleTest<Aoc202603>
{
    [Fact]
    public void Part1()
    {
        const string input = """
                             #.###
                             .##.#
                             ##.##
                             .#.#.
                             .##.#
                             """;

        Sut.Part1(input).Should().Be(1);
    }

    [Fact]
    public void Part2_1()
    {
        const string input = """
                             .#...
                             ....#
                             .....
                             #....
                             ...#.
                             """;

        Sut.Part2(input).Should().Be(1);
    }
    
    [Fact]
    public void Part2_2()
    {
        const string input = """
                             ..#....
                             ....#..
                             .#....#
                             ...#...
                             #....#.
                             ..#....
                             ....#..
                             """;

        Sut.Part2(input).Should().Be(6);
    }
    
    [Fact]
    public void Part2_3()
    {
        const string input = """
                             #######
                             #######
                             #######
                             #######
                             #######
                             #######
                             #######
                             """;

        Sut.Part2(input).Should().Be(196);
    }
}