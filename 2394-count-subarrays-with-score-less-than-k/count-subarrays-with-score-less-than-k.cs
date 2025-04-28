public class Solution
{
    public long CountSubarrays(int[] nums, long k)
    {
        var sum = 0L;
        var result = 0L;

        for (int left = 0, right = 0; left < nums.Length; left++)
        {
            long NextScore() => (sum + nums[right]) * (right - left + 1);

            while (right < nums.Length && NextScore() < k)
                sum += nums[right++];

            result += right - left;
            sum -= nums[left];
        }

        return result;
    }
}