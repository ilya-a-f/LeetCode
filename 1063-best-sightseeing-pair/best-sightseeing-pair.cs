public class Solution
{
    public int MaxScoreSightseeingPair(int[] values)
    {
        var max = values[0];
        var res = values[0];

        for (var i = 1; i < values.Length; i++)
        {
            res = Math.Max(res, max + values[i] - i);
            max = Math.Max(max, values[i] + i);
        }

        return res;
    }
}