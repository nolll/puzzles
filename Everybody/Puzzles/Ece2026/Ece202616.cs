using System.Numerics;
using Pzl.Common;
using Pzl.Tools.Queues;

namespace Pzl.Everybody.Puzzles.Ece2026;

[Name("The Sortcery")]
public class Ece202616 : EverybodyEventPuzzle
{
    [Puzzle("1253c1ef81aed55fcf4b53d93eaaf254")]
    public BigInteger Part1(string input) => Solve(input).FlipCount;

    [Puzzle("7edd3cc49cdce2b9b4162b4441fca4c6")]
    public BigInteger Part2(string input) => Solve(string.Concat(Enumerable.Repeat(input, 10))).ItemFlipCount;

    [Puzzle("0da3b1fab0bc5a56cafb4f1ee953ecb1")]
    public BigInteger Part3(string input) => Solve(string.Concat(Enumerable.Repeat(input, 100))).ItemFlipCount;

    private static (BigInteger FlipCount, BigInteger ItemFlipCount) Solve(string input)
    {
        var flipCount = new BigInteger(0);
        var flipItemCount = new BigInteger(0);

        var tablets = new Dequeue<char>(input);
        
        while (!tablets.IsEmpty)
        {
            var tail = new Dequeue<char>();
            var c = tablets.First;
            var rev = true;
            
            while (!tablets.IsEmpty && tablets.First == c)
                tablets.PopLeft();
            while (!tablets.IsEmpty && tablets.Last != c)
                tail.AppendLeft(tablets.Pop());
            
            while (!tablets.IsEmpty)
            {
                flipCount++;
                flipItemCount += tablets.Count;
                if (rev)
                {
                    while (!tablets.IsEmpty && tablets.Last == c)
                        tablets.Pop();
                    while (!tablets.IsEmpty && tablets.First != c)
                        tail.AppendLeft(tablets.PopLeft());
                }
                else
                {
                    while (!tablets.IsEmpty && c == tablets.First)
                        tablets.PopLeft();
                    while (!tablets.IsEmpty && c != tablets.Last)
                        tail.AppendLeft(tablets.Pop());
                }

                rev = !rev;
            }

            tablets = tail;
        }

        return (flipCount, flipItemCount);
    }
}
