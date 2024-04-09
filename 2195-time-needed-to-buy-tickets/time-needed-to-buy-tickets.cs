public class Solution
{
    public int TimeRequiredToBuy(int[] tickets, int k) =>
        tickets.ElementAt(k) +
        tickets.Take(k).Sum(t => Math.Min(t, tickets[k])) +
        tickets.Skip(k + 1).Sum(t => Math.Min(t, tickets[k] - 1));
}