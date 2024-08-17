public class Solution
{
    public int MaxScoreSightseeingPair(int[] values)
    {
        var res = 0;
        var max = 0;

        for (var i = 0; i < values.Length; i++, max--)
        {
            res = Math.Max(res, values[i] + max);
            max = Math.Max(max, values[i]);
        }

        return res;
    }
}