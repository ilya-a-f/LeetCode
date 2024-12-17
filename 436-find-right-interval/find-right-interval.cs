public class Solution
{
    public int[] FindRightInterval(int[][] intervals)
    {
        var starts = intervals.Select(interval => interval[0]).ToArray();
        var indices = Enumerable.Range(0, intervals.Length).ToArray();
        Array.Sort(starts, indices);

        return Array.ConvertAll(intervals, interval =>
        {
            var end = interval[1];
            var i = Array.BinarySearch(starts, end);
            i = i < 0 ? ~i : i;
            return i < indices.Length ? indices[i] : -1;
        });
    }
}