public class Solution
{
    public int FindPoisonedDuration(int[] timeSeries, int duration)
    {
        var result = duration;

        result += timeSeries.Skip(1).Zip(timeSeries).Sum(p =>
            Math.Min(duration, p.First - p.Second));

        return result;
    }
}