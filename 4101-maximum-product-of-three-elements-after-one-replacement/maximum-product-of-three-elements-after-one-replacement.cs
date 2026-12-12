public class Solution
{
    const long Value = 100_000;

    public long MaxProduct(int[] nums)
    {
        var max1 = 0;
        var max2 = 0;

        foreach (var num in nums)
        {
            max2 = Math.Max(max2, Math.Min(max1, Math.Abs(num)));
            max1 = Math.Max(max1, Math.Abs(num));
        }

        return Value * max1 * max2;
    }
}