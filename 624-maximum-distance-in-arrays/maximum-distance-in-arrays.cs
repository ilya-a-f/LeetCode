public class Solution
{
    public int MaxDistance(IList<IList<int>> arrays)
    {
        var result = 0;
        var min = arrays[0][ 0];
        var max = arrays[0][^1];

        foreach (var arr in arrays.Skip(1))
        {
            result = Math.Max(result, max - arr[ 0]);
            result = Math.Max(result, arr[^1] - min);
            min = Math.Min(min, arr[ 0]);
            max = Math.Max(max, arr[^1]);
        }

        return result;
    }
}