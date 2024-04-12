public class Solution
{
    public int ThirdMax(int[] nums)
    {
        var max1 = null as int?;
        var max2 = null as int?;
        var max3 = null as int?;

        foreach(var num in nums)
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

    int? Max(int? a, int? b) => (a == null || b == null) ? null : Math.Max(a.Value, b.Value);

    int? Min(int? a, int? b) => (a == null || b == null) ? null : Math.Min(a.Value, b.Value);
}