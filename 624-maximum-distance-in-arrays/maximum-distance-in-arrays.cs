public class Solution
{
    public int MaxDistance(IList<IList<int>> arrays)
    {
        var (min1, i1) = (int.MaxValue, -1);
        var (min2, i2) = (int.MaxValue, -1);
        var (max1, j1) = (int.MinValue, -1);
        var (max2, j2) = (int.MinValue, -1);

        foreach (var array in arrays)
        {
            min2 = Math.Min(min2, Math.Max(min1, array[0]));
            min1 = Math.Min(min1, array[0]);

            max2 = Math.Max(max2, Math.Min(max1, array[^1]));
            max1 = Math.Max(max1, array[^1]);
        }

        //Console.WriteLine($"{min1} {min2} {max1} {max2}");

        if (!arrays.Any(array => array[0] == min1 && array[^1] == max1))
            return max1 - min1;
        
        return Math.Max(max2 - min1, max1 - min2);
    }
}