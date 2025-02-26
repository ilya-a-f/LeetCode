public class Solution
{
    public int MaxAbsoluteSum(int[] nums) =>
        Math.Max(nums.Kadane(), nums.Select(num => -num).Kadane());
}

public static class Extensions
{
    public static T Kadane<T>(this IEnumerable<T> nums) where T : INumber<T>
    {
        T cur = T.Zero;
        return nums.Max(num => cur = T.Max(num, cur + num));
    }
}