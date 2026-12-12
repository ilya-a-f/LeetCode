public class Solution
{
    const long MaxValue = 100_000;

    public long MaxProduct(int[] nums)
    {
        var max1 = 0;
        var max2 = 0;

        foreach (var num in nums)
        {
            var abs = Math.Abs(num);
            var min = Math.Min(max1, abs);
            max2 = Math.Max(max2, min);
            max1 = Math.Max(max1, abs);
        }

        return MaxValue * max1 * max2;
    }
}