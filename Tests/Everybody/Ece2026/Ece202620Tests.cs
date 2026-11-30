using Pzl.Everybody.Puzzles.Ece2026;

namespace Tests.Everybody.Ece2026;

public class Ece202620Tests : PuzzleTest<Ece202620>
{
    [Fact]
    public void Part1()
    {
        const string input = """
                             5 - 4 = 9 - 8
                             2 + 1 = 3 + 0
                             6 + 7 = 4 + 9
                             1 + 2 = 3 + 4
                             """;

        Sut.Part1(input).Should().Be(75);
    }

    [Fact]
    public void Part2()
    {
        const string input = """
                             10 + 2A = 13 + 27
                             98 - 54 = 76 - 32
                             10 + 12 = 30 - 9
                             20 - 10 = 5 + 5
                             """;

        Sut.Part2(input).Should().Be("101");
    }

    [Fact]
    public void Part3()
    {
        const string input = "";

        Sut.Part3(input).Should().Be(0);
    }
}