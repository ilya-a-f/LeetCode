public class Solution
{
    public int MaxSum(int[] nums) =>
        Math.Max(nums.Distinct().Where(num => num > 0).DefaultIfEmpty(int.MinValue).Sum(), nums.Max());
}