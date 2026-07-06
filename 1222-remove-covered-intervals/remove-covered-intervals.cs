public class Solution
{
    static readonly IComparer<int[]> comparer = Comparer<int[]>.Create(
        (a, b) => a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);

    public int RemoveCoveredIntervals(int[][] intervals)
    {
        var result = 0;
        var curBeg = int.MinValue;
        var curEnd = int.MinValue;
        Array.Sort(intervals, comparer);

        foreach (var interval in intervals)
        {
            var newBeg = interval[0];
            var newEnd = interval[1];

            if (newBeg == curBeg)
            {
                curBeg = newBeg;
                curEnd = newEnd;
            }
            else if (newEnd > curEnd)
            {
                result += 1;
                curBeg = newBeg;
                curEnd = newEnd;
            }
        }

        return result;
    }
}