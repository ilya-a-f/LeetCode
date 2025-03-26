public class Solution
{
    public int[][] Merge(int[][] intervals)
    {
        Array.Sort(intervals, (a, b) => a[0] - b[0]);
        var result = new List<int[]>();
        var current = intervals[0];

        for (var i = 0; i < intervals.Length; i++)
        {
            if (current[0] > intervals[i][1] ||
                current[1] < intervals[i][0])
            {
                result.Add(current);
                current = intervals[i];
            }
            else
            {
                current[0] = Math.Min(current[0], intervals[i][0]);
                current[1] = Math.Max(current[1], intervals[i][1]);
            }
        }

        result.Add(current);
        return result.ToArray();
    }
}