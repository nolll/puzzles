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
    public void Part3_1()
    {
        const string input = """
                             1 + 1 = 5 - 1
                             1 + 1 = 3 - 3
                             0 - 1 = 1 + 7
                             1 + 1 = 1 - 6
                             1 + 1 = 2 - 1
                             1 + 1 = 5 + 7
                             1 + 4 = 9 - 9
                             1 + 1 = 2 + 9
                             1 + 1 = 1 + 2
                             """;

        Sut.Part3(input).Should().Be("125");
    }
    
    [Fact]
    public void Part3_2()
    {
        const string input = """
                             4469 - 5934 = 1631 - 2AA7
                             8471 - 2276 = 4510 + 2736
                             A767 - 6104 = 1825 + 2538
                             9961 + 1140 = 5963 + 2974
                             9188 - 406A = 3598 + 1533
                             96A6 - 1606 = 4676 - 3524
                             9114 - 15A2 = 5258 + 2371
                             7023 - 2209 = 1433 + 3436
                             921A - 2696 = 2A91 + 3688
                             8492 - 2055 = 4186 + 3260
                             1234 + 4567 = 8901 + 2345
                             """;

        Sut.Part3(input).Should().Be("693");
    }
}