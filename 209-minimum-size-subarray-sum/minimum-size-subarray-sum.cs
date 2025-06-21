public class Solution
{
    public int MinSubArrayLen(int target, int[] nums)
    {
        var sum = 0;
        var result = int.MaxValue;

        for (int left = 0, right = 0; left < nums.Length; left++)
        {
            while (sum < target && right < nums.Length)
                sum += nums[right++];
            
            if (sum >= target)
                result = Math.Min(result, right - left);

            sum -= nums[left];

        }

        return result == int.MaxValue ? 0 : result;
    }
}