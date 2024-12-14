public class Solution
{
    public long ContinuousSubarrays(int[] nums)
    {
        var left = 0;
        var right = 0;
        var result = 0L;
        var sorted = new SortedSet<int>();
        var freq = new Dictionary<int, int>();

        while (right < nums.Length)
        {
            freq.TryAdd(nums[right], 0);

            if (freq[nums[right]]++ == 0)
                sorted.Add(nums[right]);

            while (sorted.Count >= 2 && sorted.Max - sorted.Min > 2)
            {
                if (--freq[nums[left]] == 0)
                    sorted.Remove(nums[left]);

                left += 1;
            }

            result += right - left + 1;
            right += 1;
        }

        return result;
    }
}