public class Solution
{
    public IList<IList<int>> RemoveInterval(int[][] intervals, int[] toBeRemoved)
    {
        var n = intervals.Length;
        var result = new List<IList<int>>(n + 1);

        foreach (var interval in intervals)
        {
            var (a, c) = (interval[0], toBeRemoved[0]);
            var (b, d) = (interval[1], toBeRemoved[1]);

            TryAdd(Math.Min(a, c), Math.Min(b, c));
            TryAdd(Math.Max(a, d), Math.Max(b, d));
        }

        return result;

        void TryAdd(int beg, int end)
        {
            if (beg < end)
                result.Add(new[] { beg, end });
        }
    }
}