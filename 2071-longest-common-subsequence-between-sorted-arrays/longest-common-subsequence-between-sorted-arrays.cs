public class Solution
{
    public IList<int> LongestCommonSubsequence(int[][] arrays)
    {
        var elementCounter = 0;
        var elementPrev = int.MinValue;
        var subsequence = new List<int>();
        var queue = new PriorityQueue<IEnumerator<int>, int>();

        foreach (var array in arrays)
        {
            var enumerable = array.AsEnumerable();
            var enumerator = enumerable.GetEnumerator();

            if (enumerator.MoveNext())
                queue.Enqueue(enumerator, enumerator.Current);
        }

        while (queue.TryDequeue(out var enumerator, out var element))
        {
            if (elementPrev != element)
                elementCounter = 0;

            if (++elementCounter == arrays.Length)
                subsequence.Add(element);

            if (enumerator.MoveNext())
                queue.Enqueue(enumerator, enumerator.Current);

            elementPrev = element;
        }

        return subsequence;
    }
}