public class Solution
{
    public int[][] Merge(int[][] intervals)
    {
        Array.Sort(intervals, (a, b) => a[0] - b[0]);
        var result = new List<int[]>();
        var current = intervals[0];

        foreach (var interval in intervals.Skip(1))
        {
            if (current[0] > interval[1] ||
                current[1] < interval[0])
            {
                result.Add(current);
                current = interval;
            }
            else
            {
                current[0] = Math.Min(current[0], interval[0]);
                current[1] = Math.Max(current[1], interval[1]);
            }
        }

        result.Add(current);
        return result.ToArray();
    }
}