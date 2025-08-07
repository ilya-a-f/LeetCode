public class Solution
{
    public int MinSizeSubarray(int[] nums, int target)
    {
        var sum = 0;
        var result = int.MaxValue;

        for (int beg = 0, end = 0; beg < nums.Length || end < nums.Length; end++)
        {
            sum += nums[end % nums.Length];

            for (; sum > target; beg++)
                sum -= nums[beg % nums.Length];

            if (sum == target)
                result = Math.Min(result, end - beg + 1);
        }

        return result == int.MaxValue ? -1 : result;
    }
}