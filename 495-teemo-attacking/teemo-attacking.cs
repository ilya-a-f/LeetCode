public class Solution
{
    public int FindPoisonedDuration(int[] timeSeries, int duration)
    {
        var result = duration;

        for (var i = 1; i < timeSeries.Length; i++)
            result += Math.Min(duration, timeSeries[i] - timeSeries[i - 1]);

        return result;
    }
}