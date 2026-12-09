using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202609Tests : PuzzleTest<Aoc202609>
{
    private const string SmallInput = """
                                      F-7
                                      |#|
                                      L-J
                                      """;

    private const string MediumInput = """
                                       ...#..
                                       ......
                                       F...F.
                                       L..7..
                                       ......
                                       ...#..
                                       """;

    private const string LargeInput = """
                                      ..........
                                      .|.F..|...
                                      ..|....-..
                                      ...L.F-..J
                                      L...#...-.
                                      .....-...|
                                      ..7#L..|..
                                      |.........
                                      ..||..-.-.
                                      ..........
                                      """;

    [Fact]
    public void Part1_1() => Sut.Part1(SmallInput).Should().Be(50104);

    [Fact]
    public void Part1_2() => Sut.Part1(MediumInput).Should().Be(290521);

    [Fact]
    public void Part1_3() => Sut.Part1(LargeInput).Should().Be(1853455);

    [Fact]
    public void Part2_1() => Sut.Part2(MediumInput).Should().Be(662985);

    [Fact]
    public void Part2_2() => Sut.Part2(LargeInput).Should().Be(2663193);
}