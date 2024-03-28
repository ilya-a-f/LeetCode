public class Solution
{
    public int MaxSubarrayLength(int[] nums, int k)
    {
        var maxLength = 0;
        var left = 0;
        var right = 0;
        var freq = new Dictionary<int, int>();

        while (right < nums.Length)
        {
            var num = nums[right];
            var f = freq[num] = freq.GetValueOrDefault(num) + 1;

            if (f <= k)
            {
                maxLength = Math.Max(maxLength, right - left + 1);
            }
            else
            {
                while (left <= right)
                {
                    var prev = nums[left];
                    freq[prev] -= 1;
                    left += 1;

                    if (prev == num)
                    {
                        break;
                    }
                }
            }

            right += 1;
        }

        return maxLength;
    }
}