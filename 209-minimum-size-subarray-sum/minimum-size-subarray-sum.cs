public class Solution
{
    public int MinSubArrayLen(int target, int[] nums)
    {
        var sum = 0;
        var result = int.MaxValue;

        for (int left = 0, right = 0; right < nums.Length; right++)
        {
            sum += nums[right];

            while (sum >= target)
            {
                result = Math.Min(result, right - left + 1);
                sum -= nums[left++];
            }
        }

        return result == int.MaxValue ? 0 : result;
    }
}