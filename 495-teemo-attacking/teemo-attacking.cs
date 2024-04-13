public class Solution
{
    public int FindPoisonedDuration(int[] timeSeries, int duration) => timeSeries
        .Zip(timeSeries.Skip(1).Append(int.MaxValue))
        .Sum(p => Math.Min(duration, p.Second - p.First));
}