public class Solution
{
    public int MaxGoodNumber(int[] nums) => new[]
    {
        nums[0].Concat(nums[1]).Concat(nums[2]),
        nums[0].Concat(nums[2]).Concat(nums[1]),
        nums[1].Concat(nums[0]).Concat(nums[2]),
        nums[1].Concat(nums[2]).Concat(nums[0]),
        nums[2].Concat(nums[0]).Concat(nums[1]),
        nums[2].Concat(nums[1]).Concat(nums[0]),
    }.Max();
}

public static class Extensions
{
    public static int Concat(this int a, int b) =>
        (a << int.Log2(b) << 1) + b;
}