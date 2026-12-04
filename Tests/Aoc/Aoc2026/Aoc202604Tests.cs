using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202604Tests : PuzzleTest<Aoc202604>
{
    [Fact]
    public void Part1()
    {
        const string input = """
                             rgbrgbrgbr
                             ?rv
                             o??v???y
                             ??bg?v??
                             ??b?????
                             ???
                             """;

        Sut.Part1(input).Should().Be(16);
    }
    
    [Fact]
    public void Part1_2()
    {
        const string input = """
                             rgbrgbrgbr
                             """;

        Sut.Part1(input).Should().Be(3);
    }
    
    [Fact]
    public void Part1_3()
    {
        const string input = """
                             ?rv
                             """;

        Sut.Part1(input).Should().Be(2);
    }

    [Fact]
    public void Part2()
    {
        const string input = """
                             rro??
                             ?g
                             ?g???
                             ??r?????
                             ??g?
                             ??
                             yy?v?o
                             ???v
                             b?g??
                             ?y??v?or
                             ????r?o
                             ??
                             ?????
                             ?r??v?r
                             """;

        Sut.Part2(input).Should().Be(16);
    }
}