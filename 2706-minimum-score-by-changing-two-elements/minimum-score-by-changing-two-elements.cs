public class Solution
{
    public int MinimizeSum(int[] nums)
    {
        int max1, max2, max3;
        int min1, min2, min3;
        max1 = max2 = max3 = int.MinValue;
        min1 = min2 = min3 = int.MaxValue;

        foreach (var num in nums)
        {
            max3 = Math.Max(max3, Math.Min(max2, num));
            max2 = Math.Max(max2, Math.Min(max1, num));
            max1 = Math.Max(max1, num);

            min3 = Math.Min(min3, Math.Max(min2, num));
            min2 = Math.Min(min2, Math.Max(min1, num));
            min1 = Math.Min(min1, num);
        }

        var op1 = max1 - min3;
        var op2 = max2 - min2;
        var op3 = max3 - min1;
        return Math.Min(op1, Math.Min(op2, op3));
    }
}