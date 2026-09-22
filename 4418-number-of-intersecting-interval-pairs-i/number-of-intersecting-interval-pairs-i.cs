public class Solution
{
    public int CountIntersectingIntervals(int[][] intervals)
    {
        var result = 0;
        var n = intervals.Length;

        for (var i = 0; i < n - 1; i++)
        for (var j = i + 1; j < n; j++)
        {
            if (IsIntersecting(intervals[i], intervals[j]))
                result += 1;
        }

        return result;
    }

    bool IsIntersecting(int[] a, int[] b) =>
        a[0] <= b[1] && b[0] <= a[1];
}