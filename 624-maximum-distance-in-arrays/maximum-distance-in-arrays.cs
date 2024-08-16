public class Solution
{
    public int MaxDistance(IList<IList<int>> arrays)
    {
        long result = 0L;
        long min = int.MaxValue;
        long max = int.MinValue;

        foreach (var arr in arrays)
        {
            result = Math.Max(result, max - arr[ 0]);
            result = Math.Max(result, arr[^1] - min);
            min = Math.Min(min, arr[ 0]);
            max = Math.Max(max, arr[^1]);
        }

        return (int)result;
    }
}