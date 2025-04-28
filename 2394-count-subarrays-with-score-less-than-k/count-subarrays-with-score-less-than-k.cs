public class Solution
{
    public long CountSubarrays(int[] nums, long k)
    {
        var sum = 0L;
        var result = 0L;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            sum += nums[right];

            while (sum * (right - left + 1) >= k)
                sum -= nums[left++];

            result += right - left + 1;
        }

        return result;
    }
}