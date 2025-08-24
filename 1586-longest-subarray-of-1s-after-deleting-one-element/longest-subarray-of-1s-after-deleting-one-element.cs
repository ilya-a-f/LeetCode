public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var result = 0;
        var sum = 0;

        for (int beg = 0, end = 0; end < nums.Length; end++)
        {
            sum += nums[end];

            for (; sum < end - beg; beg++)
                sum -= nums[beg];

            result = Math.Max(result, end - beg);
        }

        return result;
    }
}