public class Solution
{
    public int MaximizeExpressionOfThree(int[] nums)
    {
        var max2 = int.MinValue;
        var max1 = int.MinValue;
        var min1 = int.MaxValue;

        foreach (var num in nums)
        {
            max2 = Math.Max(max2, Math.Min(max1, num));
            max1 = Math.Max(max1, num);
            min1 = Math.Min(min1, num);
        }

        return max1 + max2 - min1;
    }
}