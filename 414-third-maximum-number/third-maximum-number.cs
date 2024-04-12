public class Solution
{
    public int ThirdMax(int[] nums)
    {
        int? max1 = null;
        int? max2 = null;
        int? max3 = null;

        foreach (var num in nums)
        {
            if (num != max1 && num != max2 && num != max3)
            {
                max3 = Max(max3 ?? int.MinValue, Min(max2, num));
                max2 = Max(max2 ?? int.MinValue, Min(max1, num));
                max1 = Max(max1 ?? int.MinValue, num);
            }
        }

        return (max3 ?? max1).Value;
    }

    int? Max(int? a, int? b) => a.HasValue && b.HasValue ? Math.Max(a.Value, b.Value) : null;

    int? Min(int? a, int? b) => a.HasValue && b.HasValue ? Math.Min(a.Value, b.Value) : null;
}