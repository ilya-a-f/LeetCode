public class Solution
{
    public long CountIntersectingIntervals(int[][] intervals)
    {
        var result = 0L;
        var n = intervals.Length;
        var starts = new List<int>(n);
        var ends = new List<int>(n);

        foreach (var interval in intervals)
        {
            starts.Add(interval[0]);
            ends.Add(interval[1]);
        }

        starts.Sort();
        ends.Sort();

        for (int i = 0, j = 0; i < n; i++)
        {
            while (j < n && ends[j] < starts[i])
                j += 1;
            
            result += i - j;
        }

        return result;
    }
}