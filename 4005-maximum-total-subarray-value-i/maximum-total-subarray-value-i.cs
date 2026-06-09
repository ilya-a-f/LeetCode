public class Solution
{
    public long MaxTotalValue(int[] nums, int k)
    {
        var min = nums.Min();
        var max = nums.Max();
        return 1L * k * (max - min);
    }
}