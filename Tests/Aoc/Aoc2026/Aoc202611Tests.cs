using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202611Tests : PuzzleTest<Aoc202611>
{
    private const string Input = """
                                 acc = acc + 48 if acc < 460
                                 acc = 1538 - acc
                                 acc = 2109 - acc if acc > 1055
                                 acc = acc + 513
                                 acc = acc + -8 if acc > 1554
                                 acc = 3937 - acc
                                 acc = 4773 - acc if acc > 2385
                                 acc = acc + 1 if acc > 2380
                                 acc = 4765 - acc if acc < 2382
                                 acc = acc + -1 if acc < 2384
                                 acc = 4769 - acc if acc < 2385
                                 acc = acc + -359
                                 """;

    [Fact]
    public void Part1() => Sut.Part1(Input).Should().Be(3545);

    [Fact]
    public void Part2() => Sut.Part2(Input).Should().Be(40);
}