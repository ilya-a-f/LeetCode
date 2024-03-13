public class Solution
{
    public int FindMaxK(int[] nums) => nums
        .Where(int.IsPositive)
        .Intersect(nums.Where(int.IsNegative).Select(int.Abs))
        .DefaultIfEmpty(-1)
        .Max();
}