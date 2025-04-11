public class Solution
{
    public int MaxSum(int[] nums) =>
        nums.Where(int.IsPositive).Distinct().DefaultIfEmpty(nums.Max()).Sum();
}