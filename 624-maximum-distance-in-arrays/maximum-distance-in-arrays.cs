public class Solution
{
    public int MaxDistance(IList<IList<int>> arrays)
    {
        var result = 0L;
        var min = int.MaxValue;
        var max = int.MinValue;

        foreach (var arr in arrays)
        {
            result = Math.Max(result, (long)max - arr[ 0]);
            result = Math.Max(result, arr[^1] - (long)min);
            min = Math.Min(min, arr[ 0]);
            max = Math.Max(max, arr[^1]);
        }

        return (int)result;
    }
}