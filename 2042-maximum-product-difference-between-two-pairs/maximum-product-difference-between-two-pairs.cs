public class Solution
{
    public int MaxProductDifference(int[] nums)
    {
        int min1 = int.MaxValue, min2 = int.MaxValue;
        int max1 = int.MinValue, max2 = int.MinValue;
        
        foreach (var num in nums)
        {
            max2 = Math.Max(max2, Math.Min(max1, num));
            max1 = Math.Max(max1, num);

            min2 = Math.Min(min2, Math.Max(min1, num));
            min1 = Math.Min(min1, num);
        }

        return max1 * max2 - min1 * min2;
    }
}