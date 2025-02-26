public class Solution
{
    public int MaxAbsoluteSum(int[] nums)
    {
        var hi = nums.Kadane();
        var lo = nums.Select(num => -num).Kadane();
        return Math.Max(hi, lo);
    }
}

public static class Extensions
{
    public static T Kadane<T>(this IEnumerable<T> nums)
        where T : INumber<T>, IMinMaxValue<T>
    {
        var cur = T.Zero;
        var max = T.MinValue;

        foreach (var num in nums)
        {
            cur = T.Max(num, cur + num);
            max = T.Max(max, cur);
        }

        return max;
    }
}