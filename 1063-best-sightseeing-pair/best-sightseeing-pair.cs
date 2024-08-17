public class Solution
{
    public int MaxScoreSightseeingPair(int[] values)
    {
        var res = int.MinValue;
        var max = int.MinValue;

        for (var i = 0; i < values.Length; i++, max--)
        {
            res = Math.Max(res, values[i] + max);
            max = Math.Max(max, values[i]);
        }

        return res;
    }
}