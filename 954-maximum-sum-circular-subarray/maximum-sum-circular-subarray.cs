public class Solution
{
    public int MaxSubarraySumCircular(int[] nums)
    {
        if (nums.All(int.IsNegative))
            return nums.Max();

        var (curMinSum, allMinSum) = (0, int.MaxValue);
        var (curMaxSum, allMaxSum) = (0, int.MinValue);

        foreach (var num in nums)
        {
            curMinSum = Math.Min(curMinSum, 0) + num;
            curMaxSum = Math.Max(curMaxSum, 0) + num;

            allMaxSum = Math.Max(curMaxSum, allMaxSum);
            allMinSum = Math.Min(curMinSum, allMinSum);
        }

        return Math.Max(allMaxSum, nums.Sum() - allMinSum);
    }
}