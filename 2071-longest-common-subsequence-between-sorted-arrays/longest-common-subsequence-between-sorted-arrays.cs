public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        var elemCounter = 0;
        var elemPrev = int.MinValue;
        var subsequence = new List<int>();
        var queue = new PriorityQueue<IEnumerator<int>, int>();

        foreach (var array in arrays)
        {
            var enumerable = array.AsEnumerable();
            var enumerator = enumerable.GetEnumerator();

            if (enumerator.MoveNext())
                queue.Enqueue(enumerator, enumerator.Current);
        }

        while (queue.TryDequeue(out var enumerator, out var elemCurr))
        {
            if (elemCurr != elemPrev)
                elemCounter = 0;

            if (++elemCounter == arrays.Length)
                subsequence.Add(elemCurr);

            if (enumerator.MoveNext())
                queue.Enqueue(enumerator, enumerator.Current);

            elemPrev = elemCurr;
        }

        return subsequence;
    }
}