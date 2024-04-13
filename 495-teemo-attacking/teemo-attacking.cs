public class Solution
{
    public int FindPoisonedDuration(int[] timeSeries, int duration) =>
        timeSeries.Zip(timeSeries.Skip(1).Append(int.MaxValue), (a, b) => b - a)
            .Sum(p => Math.Min(duration, p));
}