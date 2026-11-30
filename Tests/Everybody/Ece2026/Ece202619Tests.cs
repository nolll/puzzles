using Pzl.Everybody.Puzzles.Ece2026;

namespace Tests.Everybody.Ece2026;

public class Ece202619Tests : PuzzleTest<Ece202619>
{
    [Fact]
    public void Part1()
    {
        const string input = """
                             CCCCC
                             MMMMM
                             YYYYY
                             KKKKK
                             CCMYY
                             
                             CMYKC
                             CMYKC
                             CMYKC
                             CMYKC
                             CMYKC
                             """;

        Sut.Part1(input).Should().Be(144);
    }

    [Fact]
    public void Part2()
    {
        const string input = """
                             CCCCC
                             MMMMM
                             YYYYY
                             KKKKK
                             CCMYY
                             
                             14231
                             14231
                             14231
                             14231
                             14231
                             """;

        Sut.Part2(input).Should().Be(180);
    }

    [Fact]
    public void Part3()
    {
        const string input = """
                             CCCCYMMM
                             CCMMMYYY
                             CCCYYYMM
                             MMCCCYYY
                             YYYMMMCC
                             CCYYMMKK
                             MMYYCCKK
                             YYYCCMMM
                             """;

        Sut.Part3(input).Should().Be(8000);
    }
}