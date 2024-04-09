public class Solution
{
    public int TimeRequiredToBuy(int[] tickets, int k) => Enumerable.Range(0, tickets.Length)
        .Sum(i => Math.Min(tickets[i], tickets[k] - (i <= k ? 0 : 1)));
}