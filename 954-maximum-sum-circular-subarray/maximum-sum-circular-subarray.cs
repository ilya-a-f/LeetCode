public class Solution
{
    public int MaxSubarraySumCircular(int[] nums)
    {
        if (nums.All(int.IsNegative))
            return nums.Max();

        var (curMinSum, minMinSum) = (0, int.MaxValue);
        var (curMaxSum, maxMaxSum) = (0, int.MinValue);

        for (var i = 0; i < nums.Length; i++)
        {
            curMinSum = Math.Min(curMinSum, 0) + nums[i];
            curMaxSum = Math.Max(curMaxSum, 0) + nums[i];

            maxMaxSum = Math.Max(curMaxSum, maxMaxSum);
            minMinSum = Math.Min(curMinSum, minMinSum);
        }

        return Math.Max(maxMaxSum, nums.Sum() - minMinSum);
    }
}