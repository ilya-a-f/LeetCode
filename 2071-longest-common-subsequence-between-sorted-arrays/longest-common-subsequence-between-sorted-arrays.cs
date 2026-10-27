public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        var queue = new PriorityQueue<IEnumerator<int>, int>();

        foreach (var array in arrays)
        {
            var enumerator = array.AsEnumerable().GetEnumerator();
            if (enumerator.MoveNext())
                queue.Enqueue(enumerator, enumerator.Current);
        }

        var counter = 0;
        var prev = int.MinValue;
        var result = new List<int>();

        while (queue.TryDequeue(out var enumerator, out var priority))
        {
            if (priority != prev)
                counter = 0;

            if (++counter == arrays.Length)
                result.Add(prev);

            if (enumerator.MoveNext())
                queue.Enqueue(enumerator, enumerator.Current);

            prev = priority;
        }

        return result;
    }
}