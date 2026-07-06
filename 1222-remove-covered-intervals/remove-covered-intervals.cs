public class Solution
{
    static readonly IComparer<int[]> comparer = Comparer<int[]>.Create(
        (a, b) => a[0] != b[0] ? a[0] - b[0] : a[1] - b[1]);

    public int RemoveCoveredIntervals(int[][] intervals)
    {
        Array.Sort(intervals, comparer);
        var curBeg = -1;
        var curEnd = -1;
        var result = 0;

        for (var i = 0; i < intervals.Length; i++)
        {
            var newBeg = intervals[i][0];
            var newEnd = intervals[i][1];

            if (newBeg == curBeg && newEnd > curEnd)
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