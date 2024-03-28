public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var maxLength = 0;
        var freq = new Dictionary<int, int>();

        for (int start = 0, end = 0; end < nums.Length; end++)
        {
            var num = nums[end];
            freq[num] = freq.GetValueOrDefault(num) + 1;

            while (freq[num] > k)
            {
                freq[nums[start]] -= 1;
                start += 1;
            }

            maxLength = Math.Max(maxLength, end - start + 1);
        }

        return maxLength;
    }
}