public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var result = 0;
        var freq = new Dictionary<int, int>();

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            var num = nums[end];
            freq[num] = freq.GetValueOrDefault(num) + 1;

            for (; freq[num] > k; beg++)
                freq[nums[beg]] -= 1;

            result = Math.Max(result, end - beg + 1);
        }

        return result;
    }
}