public class Solution
{
    public int MinOperations(int[] nums, int k) =>
        int.PopCount(nums.Aggregate(k, (a, n) => a ^ n));
}