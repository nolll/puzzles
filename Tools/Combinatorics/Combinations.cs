namespace Pzl.Tools.Combinatorics;

public static class Combinations
{
    public static List<List<T>> GetSubsets<T>(IList<T> list)
    {
        var result = new List<List<T>> { new() };
        result.Last().Add(list[0]);
        if (list.Count == 1)
            return result;
        var tailCombos = GetSubsets(list.Skip(1).ToList());
        tailCombos.ForEach(combo =>
        {
            result.Add([..combo]);
            combo.Add(list[0]);
            result.Add([..combo]);
        });
        return result;
    }

    public static IEnumerable<List<T>> GetSubsetsOfSize<T>(IList<T> list, int size)
    {
        var n = list.Count;
        var result = new int[size];
        var stack = new Stack<int>();
        stack.Push(0);

        while (stack.Count > 0)
        {
            var index = stack.Count - 1;
            var value = stack.Pop();

            while (value < n)
            {
                result[index++] = value++;
                stack.Push(value);

                if (index == size)
                {
                    yield return result.Select(o => list[o]).ToList();
                    break;
                }
            }
        }
    }

    public static IEnumerable<List<T>> GetSubsetsUpTo<T>(IList<T> list, int maxSize)
    {
        var result = new List<List<T>> { new() };
        result.Last().Add(list[0]);
        if (list.Count == 1)
            return result;
        var tailCombos = GetSubsets(list.Skip(1).ToList());
        tailCombos.ForEach(combo =>
        {
            result.Add([..combo]);
            combo.Add(list[0]);
            result.Add([..combo]);
        });
        return result.Where(o => o.Count <= maxSize);
    }

    public static IEnumerable<IList<T>> GetSequences<T>(IList<T> list, int size) => GetSequences(new List<T>(), list, size, 0);

    private static IEnumerable<IList<T>> GetSequences<T>(IList<T> accList, IList<T> list, int size, int i)
    {
        var e = new List<IList<T>>();

        if(i == size)
        {
            e.Add(accList);
            return e;
        }

        foreach (var item in list)
        {
            e.AddRange(
                GetSequences<T>(
                    accList.Concat(new List<T> { item }).ToList(), list, size, i + 1));
        }

        return e;
    }
    
    // Found here: https://stackoverflow.com/questions/3093622/generating-all-possible-combinations/3098381
    public static  IEnumerable<IEnumerable<T>> CartesianProduct<T>(IEnumerable<IEnumerable<T>> sequences)
    {
        IEnumerable<IEnumerable<T>> emptyProduct = [[]];
        return sequences.Aggregate(
            emptyProduct,
            (accumulator, sequence) =>
                from accseq in accumulator 
                from item in sequence
                select accseq.Concat([item])              
        );
    }
    
    public static IEnumerable<List<List<T>>> GetPartitions<T>(List<T> items, int groupSize)
    {
        if (items.Count == 0)
        {
            yield return [];
            yield break;
        }
        
        var first = items[0];
        var rest = items.Skip(1).ToList();
        
        foreach (var others in GetSequences(rest, groupSize - 1))
        {
            List<T> currentGroup = [first, ..others];
            var remaining = rest.Where(x => !others.Contains(x)).ToList();

            foreach (var subGrouping in GetPartitions(remaining, groupSize))
                yield return [currentGroup, .. subGrouping];
        }
    }
    
    public static IList<IEnumerable<T>> GetArrangements<T>(IList<T> list) => [.. GetArrangementsOfSize(list, list.Count)];
    
    public static IEnumerable<IEnumerable<T>> GetArrangementsOfSize<T>(IList<T> list, int length)
    {
        if (length <= 0) return [];
        if (length == 1) return list.Select(t => new[] { t });
        return GetArrangementsOfSize(list, length - 1).SelectMany(t => list.Where(e => !t.Contains(e)), (t1, t2) => t1.Concat([t2]));
    }

    public static IEnumerable<IEnumerable<T>> GetArrangementsUpTo<T>(IList<T> list, int maxLength)
    {
        yield return Enumerable.Empty<T>();
        for (var length = 1; length <= maxLength; length++)
            foreach (var arrangement in GetArrangementsOfSize(list, length))
                yield return arrangement;
    }
}