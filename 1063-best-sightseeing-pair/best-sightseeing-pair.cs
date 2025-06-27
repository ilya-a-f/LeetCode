public class Solution
{
    public int MaxScoreSightseeingPair(int[] values)
    {
        var res = int.MinValue;
        var max = int.MinValue;

        foreach (var value in values)
        {
            res = Math.Max(res, value + max);
            max = Math.Max(max, value) - 1;
        }

        return res;
    }
}