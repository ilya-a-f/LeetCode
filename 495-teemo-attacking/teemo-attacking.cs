public class Solution
{
    public int FindPoisonedDuration(int[] timeSeries, int duration) =>
        timeSeries.Skip(1).Append(int.MaxValue).Zip(timeSeries).Sum(p =>
            Math.Min(duration, p.First - p.Second));
}