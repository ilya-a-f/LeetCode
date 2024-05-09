public class Solution
{
    public long MaximumHappinessSum(int[] happiness, int k) =>
        happiness.OrderDescending().Take(k).Select((h, i) => Math.Max(h - i, 0L)).Sum();
}