public class Solution
{
    public long ValidSubarrays(int[] nums, int k)
    {
        var result = 0L;
        var n = nums.Length;
        var peaks = new List<int>();

        for (var i = 1; i + 1 < n; i++)
        {
            if (nums[i] > nums[i - 1] &&
                nums[i] > nums[i + 1])
                peaks.Add(i);
        }

        var m = peaks.Count;

        for (var i = 0; i < m; i++)
        {
            var prev = i - 1 >= 0 ? peaks[i - 1] : -1;
            var next = i + 1 <  m ? peaks[i + 1] : n;
            var l = Math.Max(prev + 1, peaks[i] - k);
            var r = Math.Min(next - 1, peaks[i] + k);
            result += 1L * (peaks[i] - l + 1) * (r - peaks[i] + 1);
        }

        return result;
    }
}