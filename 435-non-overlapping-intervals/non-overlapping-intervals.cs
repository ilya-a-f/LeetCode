public class Solution
{
    public int EraseOverlapIntervals(int[][] intervals)
    {
        var result = 0;
        var prev = int.MinValue;

        Array.Sort(intervals, (a, b) => a[0] - b[0]);

        for (var i = 0; i < intervals.Length; i++)
        {
            var start = intervals[i][0];
            var end   = intervals[i][1];

            if (start < prev)
            {
                result += 1;
                prev = Math.Min(prev, end);
            }
            else
            {
                prev = end;
            }
        }

        return result;
    }
}