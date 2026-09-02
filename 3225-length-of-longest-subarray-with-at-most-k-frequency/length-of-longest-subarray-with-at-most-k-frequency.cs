public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            freq.TryAdd(nums[end], 0);
            freq[nums[end]] += 1;

            for (; freq[nums[end]] > k; beg++)
            {
                if (--freq[nums[beg]] == 0)
                    freq.Remove(nums[beg]);
            }

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}