public class Solution
{
    public int MaxDistance(IList<IList<int>> arrays)
    {
        var min1 = int.MaxValue;
        var min2 = int.MaxValue;
        var max1 = int.MinValue;
        var max2 = int.MinValue;

        foreach (var arr in arrays)
        {
            min2 = Math.Min(min2, Math.Max(min1, arr[0]));
            min1 = Math.Min(min1, arr[0]);

            max2 = Math.Max(max2, Math.Min(max1, arr[^1]));
            max1 = Math.Max(max1, arr[^1]);
        }

        if (!arrays.Any(arr => arr[0] == min1 && arr[^1] == max1))
            return max1 - min1;

        return Math.Max(max2 - min1, max1 - min2);
    }
}