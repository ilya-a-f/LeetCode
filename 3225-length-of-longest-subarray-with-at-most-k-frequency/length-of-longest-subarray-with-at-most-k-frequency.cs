public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var left = 0;
        var length = 0;
        var maxLength = 0;
        var freq = new Dictionary<int, int>();

        foreach (var num in nums)
        {
            length += 1;
            freq[num] = freq.GetValueOrDefault(num) + 1;

            while (freq[num] > k)
            {
                length -= 1;
                freq[nums[left++]] -= 1;
            }

            maxLength = Math.Max(maxLength, length);
        }

        return maxLength;
    }
}