public class Solution
{
    public int FindPoisonedDuration(int[] timeSeries, int duration)
    {
        var result = 0;
        var length = timeSeries.Length;

        for (var i = 0; i < length; i++)
        {
            if (i == timeSeries.Length - 1)
                result += duration;
            else
                result += Math.Min(duration, timeSeries[i + 1] - timeSeries[i]);
        }

        return result;
    }
}