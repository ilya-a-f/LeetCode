public class Solution
{
    public int CountIntersectingIntervals(int[][] intervals)
    {
        var result = 0;
        var n = intervals.Length;

        for (var i = 0; i < n - 1; i++)
        for (var j = i + 1; j < n; j++)
        {
            var a = intervals[i];
            var b = intervals[j];

            if (a[0] <= b[1] &&
                b[0] <= a[1])
                result += 1;
        }

        return result;
    }
}