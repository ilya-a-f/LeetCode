public class Solution
{
    public double MinimumAverage(int[] nums) => nums
        .OrderDescending()
        .Zip(nums.Order())
        .Min(p => (p.First + p.Second) / 2d);
}