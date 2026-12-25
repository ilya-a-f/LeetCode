public class Solution
{
    public int MaxSubarraySumCircular(int[] nums)
    {
        var sum = 0;
        var curMax = 0;
        var totalSum = 0;
        var n = nums.Length;
        var max = int.MinValue;
        var min = int.MaxValue;

        for (var i = 0; i < n; i++)
        {
            totalSum += nums[i];
            sum = Math.Min(sum + nums[i], nums[i]);
            curMax = Math.Max(curMax + nums[i], nums[i]);
            max = Math.Max(max, curMax);
            min = Math.Min(min, sum);
        }

        if (totalSum == min)
            return max;

        return Math.Max(max, totalSum - min);
    }
}