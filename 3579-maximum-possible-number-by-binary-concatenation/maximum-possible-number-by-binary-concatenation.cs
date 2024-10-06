public class Solution
{
    public int MaxGoodNumber(int[] nums) => new[]
    {
        Concat(nums[0], nums[1], nums[2]),
        Concat(nums[0], nums[2], nums[1]),
        Concat(nums[1], nums[0], nums[2]),
        Concat(nums[1], nums[2], nums[0]),
        Concat(nums[2], nums[0], nums[1]),
        Concat(nums[2], nums[1], nums[0]),
    }.Max();

    public int Concat(params int[] nums) =>
        + (nums[0] << (int.Log2(nums[1]) + int.Log2(nums[2]) + 2))
        + (nums[1] << (int.Log2(nums[2]) + 1))
        + (nums[2]);
}