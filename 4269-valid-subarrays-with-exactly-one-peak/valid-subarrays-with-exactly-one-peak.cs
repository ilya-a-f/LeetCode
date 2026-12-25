public class Solution
{
    public long ValidSubarrays(int[] nums, int k)
    {
        var result = 0L;

        foreach (var (prev, curr, next) in PeakIndices(nums))
        {
            var l = 1L * Math.Max(prev + 1, curr - k);
            var r = 1L * Math.Min(next - 1, curr + k);
            result += (curr - l + 1) * (r - curr + 1);
        }

        return result;
    }

    IEnumerable<(int Prev, int Curr, int Next)> PeakIndices(int[] nums)
    {
        var prev = -1;
        var curr = -1;
        var n = nums.Length;

        for (var i = 1; i + 1 < n; i++)
        {
            if (nums[i] <= nums[i - 1] ||
                nums[i] <= nums[i + 1])
                continue;

            if (curr != -1)
                yield return (prev, curr, i);

            (prev, curr) = (curr, i);
        }

        if (curr != -1)
            yield return (prev, curr, n);
    }
}