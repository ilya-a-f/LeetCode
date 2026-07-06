public class Solution
{
    static readonly IComparer<int[]> comparer = Comparer<int[]>.Create(
        (a, b) => a[0] != b[0] ? a[0] - b[0] : b[1] - a[1]);

    public int RemoveCoveredIntervals(int[][] intervals)
    {
        var result = 0;
        var curEnd = int.MinValue;
        Array.Sort(intervals, comparer);

        foreach (var interval in intervals)
        {
            var newEnd = interval[1];

            if (curEnd < newEnd)
            {
                curEnd = newEnd;
                result += 1;
            }
        }

        return result;
    }
}