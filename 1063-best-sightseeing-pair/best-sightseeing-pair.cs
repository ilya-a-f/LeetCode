public class Solution
{
    public int MaxScoreSightseeingPair(int[] values)
    {
        var res = 0;
        var max = 0;

        foreach (var value in values)
        {
            res = Math.Max(res, value + max);
            max = Math.Max(max, value) - 1;
        }

        return res;
    }
}