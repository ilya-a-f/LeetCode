public class Solution
{
    public int MaxSum(int[] nums) =>
        nums.Distinct().Where(int.IsPositive).DefaultIfEmpty(nums.Max()).Sum();
}