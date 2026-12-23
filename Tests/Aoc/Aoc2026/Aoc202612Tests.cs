using Pzl.Aoc.Puzzles.Aoc2026;

namespace Tests.Aoc.Aoc2026;

public class Aoc202612Tests : PuzzleTest<Aoc202612>
{
    private const string Input = """
                                 Room "T":

                                 92tt9
                                 2929t
                                 TTt2T
                                 ttt29
                                 99t9t

                                 ##.##
                                 ##..#
                                 ..#..
                                 #...#
                                 ##.##


                                 Room "t":

                                 t9tt9
                                 9t2tt
                                 t9t9t
                                 tt22t
                                 9tt29

                                 ##.##
                                 ##..#
                                 ..#..
                                 #..##
                                 ##.##


                                 Room "9":

                                 92229
                                 ttt9t
                                 t2ttt
                                 t9t29
                                 9tt9t

                                 ##.##
                                 ###.#
                                 ..#..
                                 #.###
                                 ##.##


                                 Room "2":

                                 92299
                                 222t2
                                 222t2
                                 9t222
                                 29229

                                 ##.##
                                 #..##
                                 ..#..
                                 ##..#
                                 ##.##
                                 """;

    [Fact]
    public void Part1_Plain() => Sut.Part1(Input, 1).Should().Be(40);
    
    [Fact]
    public void Part1_Recursive() => Sut.Part1(Input, 9).Should().Be(19472200);
}