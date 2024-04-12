public class Solution
{
    public int ThirdMax(int[] nums)
    {
        var max1 = long.MinValue;
        var max2 = long.MinValue;
        var max3 = long.MinValue;

        foreach(var num in nums)
        {
            if (max1 == num || max2 == num || max3 == num)
                continue;

            max3 = Math.Max(max3, Math.Min(max2, num));
            max2 = Math.Max(max2, Math.Min(max1, num));
            max1 = Math.Max(max1, num);
        }

        return max3 != long.MinValue ? (int)max3 : (int)max1;
    }
}