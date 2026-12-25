public class Solution
{
    public int MaxSubarraySumCircular(int[] nums)
    {
        var totalSum = 0;
        var curMinSum = 0;
        var curMaxSum = 0;
        var minMinSum = int.MaxValue;
        var maxMaxSum = int.MinValue;

        for (var i = 0; i < nums.Length; i++)
        {
            totalSum += nums[i];

            curMinSum = Math.Min(curMinSum, 0) + nums[i];
            curMaxSum = Math.Max(curMaxSum, 0) + nums[i];

            maxMaxSum = Math.Max(curMaxSum, maxMaxSum);
            minMinSum = Math.Min(curMinSum, minMinSum);
        }

        if (maxMaxSum < 0)
            return maxMaxSum;

        return Math.Max(maxMaxSum, totalSum - minMinSum);
    }
}