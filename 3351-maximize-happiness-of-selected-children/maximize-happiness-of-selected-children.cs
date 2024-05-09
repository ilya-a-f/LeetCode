public class Solution
{
    public long MaximumHappinessSum(int[] happiness, int k) =>
        happiness.OrderDescending().Select((h, i) => Math.Max(h - i, 0L)).Take(k).Sum();
}