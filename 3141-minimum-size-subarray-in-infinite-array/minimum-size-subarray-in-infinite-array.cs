public class Solution
{
    public int MinSizeSubarray(int[] nums, int target)
    {
        var sum = 0;
        var result = int.MaxValue;
        var totalSum = 0L;
        foreach (var num in nums)
            totalSum += num;

        var fullPeriod = (int)(target / totalSum);
        target -= (int)(fullPeriod * totalSum);

        for (int beg = 0, end = 0; beg < nums.Length || end < nums.Length; end++)
        {
            sum += nums[end % nums.Length];

            for (; sum > target; beg++)
                sum -= nums[beg % nums.Length];

            if (sum == target)
                result = Math.Min(result, end - beg + 1);
        }

        return result == int.MaxValue ? -1 : result + fullPeriod * nums.Length;
    }
}