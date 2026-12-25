public class Solution
{
    public int EraseOverlapIntervals(int[][] intervals)
    {
        var result = 0;
        var prevEnd = int.MinValue;

        Array.Sort(intervals, (a, b) => a[0] - b[0]);

        for (var i = 0; i < intervals.Length; i++)
        {
            var start = intervals[i][0];
            var end   = intervals[i][1];

            if (start < prevEnd)
            {
                result += 1;
                prevEnd = Math.Min(prevEnd, end);
            }

            if (start >= prevEnd)
            {
                prevEnd = end;
            }
        }

        return result;
    }
}