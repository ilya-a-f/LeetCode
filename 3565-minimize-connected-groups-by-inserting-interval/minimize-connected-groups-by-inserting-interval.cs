public class Solution
{
    public int MinConnectedGroups(int[][] intervals, int k)
    {
        var merged = MergeIntervals(intervals);
        var result = merged.Count;

        for (int left = 0, right = 0; right < merged.Count; right++)
        {
            var maxEnd = merged[right][0] - k;

            while (merged[left][1] < maxEnd)
                left += 1;

            result = Math.Min(result, merged.Count - right + left);
        }

        return result;
    }

    public List<int[]> MergeIntervals(int[][] intervals)
    {
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));
        var merged = new List<int[]>();

        foreach (var interval in intervals)
        {
            if (merged.Count == 0 ||
                merged[^1][1] < interval[0] ||
                merged[^1][0] > interval[1])
            {
                merged.Add([..interval]);
            }
            else
            {
                merged[^1][0] = Math.Min(merged[^1][0], interval[0]);
                merged[^1][1] = Math.Max(merged[^1][1], interval[1]);
            }
        }

        return merged;
    }
}