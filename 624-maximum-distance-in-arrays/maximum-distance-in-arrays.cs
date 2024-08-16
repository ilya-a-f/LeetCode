public class Solution
{
    public int MaxDistance(IList<IList<int>> arrays)
    {
        long min = int.MaxValue;
        long max = int.MinValue;
        long res = int.MinValue;

        foreach (var arr in arrays)
        {
            res = Math.Max(res, arr[^1] - min);
            res = Math.Max(res, max - arr[ 0]);
            max = Math.Max(max, arr[^1]);
            min = Math.Min(min, arr[ 0]);
        }

        return (int)res;
    }
}