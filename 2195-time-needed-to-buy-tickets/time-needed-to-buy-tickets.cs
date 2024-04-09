public class Solution
{
    public int TimeRequiredToBuy(int[] tickets, int k) => tickets[k] +
        tickets.Take(k).Sum(t => Math.Min(t, tickets[k])) +
        tickets.Skip(k + 1).Sum(t => t < tickets[k] ? t : (tickets[k] - 1));
}