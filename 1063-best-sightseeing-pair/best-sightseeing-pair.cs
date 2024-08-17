public class Solution
{
    public int MaxScoreSightseeingPair(int[] values)
    {
        var max = int.MinValue;
        var res = int.MinValue;

        for (var i = 0; i < values.Length; i++)
        {
            res = Math.Max(res, max + values[i] - i);
            max = Math.Max(max, values[i] + i);
        }

        return res;
    }
}