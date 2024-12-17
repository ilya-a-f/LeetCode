public class Solution
{
    public int[] FindRightInterval(int[][] intervals)
    {
        var starts = new int[intervals.Length];
        var indices = new int[intervals.Length];

        for (var i = 0; i < intervals.Length; i++)
        {
            indices[i] = i;
            starts[i] = intervals[i][0];
        }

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