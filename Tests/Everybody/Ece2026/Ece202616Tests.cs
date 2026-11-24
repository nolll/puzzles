using Pzl.Everybody.Puzzles.Ece2026;

namespace Tests.Everybody.Ece2026;

public class Ece202616Tests : PuzzleTest<Ece202616>
{
    [Fact]
    public void Part1_1() => Sut.Part1("RRGGBBGRRGGBBG").Should().Be(3);
    
    [Fact]
    public void Part1_2() => Sut.Part1("BBRGGRRGBBRGGBRGBBRRBRRRBGGRRRBGBGGBBRGGRRGBBRGGBRGBBRRBRRRBGGRRRBGBGG").Should().Be(26);

    [Fact]
    public void Part2() => Sut.Part2("RRYGYBYG").Should().Be(1053);

    [Fact]
    public void Part3()
    {
        const string input = "";

        Sut.Part3(input).Should().Be(0);
    }
}