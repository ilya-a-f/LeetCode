public class Solution
{
    public long CountSubarrays(int[] nums, long k)
    {
        var result = 0L;
        var left = 0;
        var sum = 0L;

        for (var right = 0; right < nums.Length; right++)
        {
            sum += nums[right];

            while (sum * (right - left + 1) >= k)
                sum -= nums[left++];

            result += right - left + 1;
        }

        return result;
    }
}