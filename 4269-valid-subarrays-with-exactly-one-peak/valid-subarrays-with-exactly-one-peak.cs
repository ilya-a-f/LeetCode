public class Solution
{
    public long ValidSubarrays(int[] nums, int k)
    {
        var result = 0L;
        var n = nums.Length;

        foreach (var (prev, curr, next) in Peaks(nums))
        {
            var l = Math.Max(prev + 1, curr - k);
            var r = Math.Min(next - 1, curr + k);
            result += 1L * (curr - l + 1) * (r - curr + 1);
        }

        return result;

        IEnumerable<(int Prev, int Curr, int Next)> Peaks(int[] nums)
        {
            var prev = -1;
            var curr = -1;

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
                yield return (prev, curr, nums.Length);
        }
    }
}