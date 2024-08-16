public class Solution
{
    public int MaxDistance(IList<IList<int>> arrays)
    {
        long res = 0L;
        long min = int.MaxValue;
        long max = int.MinValue;

        foreach (var arr in arrays)
        {
            res = Math.Max(res, max - arr[ 0]);
            res = Math.Max(res, arr[^1] - min);
            min = Math.Min(min, arr[ 0]);
            max = Math.Max(max, arr[^1]);
        }

        return (int)res;
    }
}