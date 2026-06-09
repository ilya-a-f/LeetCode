public class Solution
{
    public long MaxTotalValue(int[] nums, int k) =>
        1L * k * (nums.Max() - nums.Min());
}