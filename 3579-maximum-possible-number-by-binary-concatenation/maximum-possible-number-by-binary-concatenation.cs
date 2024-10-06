public class Solution
{
    public int MaxGoodNumber(int[] nums) => new[]
    {
        new[] { nums[0], nums[1], nums[2] }.Aggregate(Concat),
        new[] { nums[0], nums[2], nums[1] }.Aggregate(Concat),
        new[] { nums[1], nums[2], nums[0] }.Aggregate(Concat),
        new[] { nums[1], nums[0], nums[2] }.Aggregate(Concat),
        new[] { nums[2], nums[1], nums[0] }.Aggregate(Concat),
        new[] { nums[2], nums[0], nums[1] }.Aggregate(Concat),
    }.Max();

    int Concat(int a, int b) => (a << int.Log2(b) << 1) + b;
}