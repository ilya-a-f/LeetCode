public class Solution
{
    public int MaxSubarraySumCircular(int[] nums)
    {
        if (nums.All(int.IsNegative))
            return nums.Max();

        var (curMinSum, minMinSum) = (0, int.MaxValue);
        var (curMaxSum, maxMaxSum) = (0, int.MinValue);

        foreach (var num in nums)
        {
            curMinSum = Math.Min(curMinSum, 0) + num;
            curMaxSum = Math.Max(curMaxSum, 0) + num;

            maxMaxSum = Math.Max(curMaxSum, maxMaxSum);
            minMinSum = Math.Min(curMinSum, minMinSum);
        }

        return Math.Max(maxMaxSum, nums.Sum() - minMinSum);
    }
}