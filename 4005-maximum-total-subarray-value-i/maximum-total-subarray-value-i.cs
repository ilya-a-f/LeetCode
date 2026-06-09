public class Solution
{
    public long MaxTotalValue(int[] nums, int k) =>
        k * (long)(nums.Max() - nums.Min());
}