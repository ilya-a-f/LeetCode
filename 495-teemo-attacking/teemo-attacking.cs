public class Solution
{
    public int FindPoisonedDuration(int[] timeSeries, int duration)
    {
        var result = 0;

        for (var i = 0; i < timeSeries.Length - 1; i++)
        {
            result += Math.Min(duration, timeSeries[i + 1] - timeSeries[i]);
        }

        return result + duration;
    }
}