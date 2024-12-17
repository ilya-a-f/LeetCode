public class Solution
{
    public int[] FindRightInterval(int[][] intervals)
    {
        var starts = intervals.Select(interval => interval[0]).ToArray();
        var indices = Enumerable.Range(0, intervals.Length).ToArray();
        Array.Sort(starts, indices);

        return Array.ConvertAll(intervals, interval =>
        {
            var pos = Array.BinarySearch(starts, interval[1]) switch
            {
                var i when i < 0 => ~i,
                var i when i >= 0 => i,
            };

            return pos < indices.Length ? indices[pos] : -1;
        });
    }
}