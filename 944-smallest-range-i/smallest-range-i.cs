public class Solution
{
    public int SmallestRangeI(int[] nums, int k) =>
        Math.Max(nums.Max() - nums.Min() - 2 * k, 0);
}