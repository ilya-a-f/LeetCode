public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var maxLength = 0;
        var freq = new Dictionary<int, int>();

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            var num = nums[right];
            freq[num] = freq.GetValueOrDefault(num) + 1;

            while (freq[num] > k)
            {
                freq[nums[left++]]--;
            }

            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }
}