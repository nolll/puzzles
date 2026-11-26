using Pzl.Common;
using Pzl.Tools.Queues;

namespace Pzl.Everybody.Puzzles.Ece2026;

// Queue idea from Ok-Builder-2348 for part 3. Was going there, but not sure how. Solved with brute force though, 1h 40 minutes
[Name("The Sortcery")]
public class Ece202616 : EverybodyEventPuzzle
{
    [Puzzle("1253c1ef81aed55fcf4b53d93eaaf254")]
    public long Part1(string input) => Solve(input).FlipCount;

    [Puzzle("7edd3cc49cdce2b9b4162b4441fca4c6")]
    public long Part2(string input) => Solve(string.Concat(Enumerable.Repeat(input, 10))).ItemFlipCount;

    [Puzzle("0da3b1fab0bc5a56cafb4f1ee953ecb1")]
    public long Part3(string input) => Solve(string.Concat(Enumerable.Repeat(input, 100))).ItemFlipCount;

    private static (long FlipCount, long ItemFlipCount) Solve(string input)
    {
        var flipCount = 0L;
        var flipItemCount = 0L;

        var tablets = new Dequeue<char>(input);
        
        while (!tablets.IsEmpty)
        {
            var tail = new Dequeue<char>();
            var c = tablets.First;
            var rev = true;
            
            Process(tablets, tail, c);

            while (!tablets.IsEmpty)
            {
                flipCount++;
                flipItemCount += tablets.Count;
                if (rev)
                    ProcessReverse(tablets, tail, c);
                else
                    Process(tablets, tail, c);

                rev = !rev;
            }

            tablets = tail;
        }

        return (flipCount, flipItemCount);
    }

    private static void Process(Dequeue<char> tablets, Dequeue<char> tail, char c)
    {
        while (!tablets.IsEmpty && tablets.First == c)
            tablets.PopLeft();
        while (!tablets.IsEmpty && tablets.Last != c)
            tail.AppendLeft(tablets.Pop());
    }
    
    private static void ProcessReverse(Dequeue<char> tablets, Dequeue<char> tail, char c)
    {
        while (!tablets.IsEmpty && tablets.Last == c)
            tablets.Pop();
        while (!tablets.IsEmpty && tablets.First != c)
            tail.AppendLeft(tablets.PopLeft());
    }
}