public class Solution
{
    public int SmallestRangeI(int[] nums, int k) =>
        int.Clamp(nums.Max() - nums.Min() - 2 * k, 0, int.MaxValue);
}