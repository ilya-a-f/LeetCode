public class Solution
{
    public int MinSubArrayLen(int target, int[] nums)
    {
        int beg = 0, end = 0, sum = 0;
        int result = int.MaxValue;

        while (end < nums.Length)
        {
            sum += nums[end++];

            while (sum >= target)
            {
                result = Math.Min(result, end - beg);
                sum -= nums[beg++];
            }
        }

        return result == int.MaxValue ? 0 : result;
    }
}