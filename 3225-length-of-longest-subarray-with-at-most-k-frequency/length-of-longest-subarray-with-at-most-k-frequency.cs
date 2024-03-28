public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var left = 0;
        var maxLength = 0;
        var freq = new Dictionary<int, int>();

        for (var right = 0; right < nums.Length; right++)
        {
            var num = nums[right];
            freq[num] = freq.GetValueOrDefault(num) + 1;

            while (freq[num] > k && left <= right)
            {
                var prev = nums[left];
                freq[prev] -= 1;
                left += 1;

                if (prev == num)
                {
                    break;
                }
            }

            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength;
    }
}