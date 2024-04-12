public class Solution
{
    public int ThirdMax(int[] nums)
    {
        var max1 = null as long?;
        var max2 = null as long?;
        var max3 = null as long?;

        foreach(var num in nums)
        {
            if (max1 == num || max2 == num || max3 == num)
                continue;

            max3 = Math.Max(max3 ?? long.MinValue, Math.Min(max2 ?? long.MinValue, num));
            max2 = Math.Max(max2 ?? long.MinValue, Math.Min(max1 ?? long.MinValue, num));
            max1 = Math.Max(max1 ?? long.MinValue, num);
        }

        return max3 != long.MinValue ? (int)max3 : (int)max1;
    }
}