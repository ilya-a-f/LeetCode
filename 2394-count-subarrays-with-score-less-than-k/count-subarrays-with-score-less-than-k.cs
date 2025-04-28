public class Solution
{
    public long CountSubarrays(int[] nums, long k)
    {
        var result = 0L;
        var left = 0;
        var length = 0;
        var sum = 0L;

        for (var right = 0; right < nums.Length; right++)
        {
            sum += nums[right];
            length += 1;

            while (sum * length >= k)
            {
                sum -= nums[left];
                length -= 1;
                left += 1;
            }

            result += length;
        }

        return result;
    }
}