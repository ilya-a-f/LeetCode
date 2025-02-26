public class Solution
{
    public int MaxAbsoluteSum(int[] nums) =>
        Math.Max(nums.Kadane(), nums.Select(num => -num).Kadane());
}

public static class Extensions
{
    public static T Kadane<T>(this IEnumerable<T> nums) where T : INumber<T>
    {
        T max = T.Zero;
        T cur = T.Zero;

        foreach (var num in nums)
        {
            cur = T.Max(num, cur + num);
            max = T.Max(max, cur);
        }

        return max;
    }
}