public class Solution
{
    public int TimeRequiredToBuy(int[] tickets, int k) =>
        Enumerable.Range(0, tickets.Length).Sum(i => i switch
        {
            _ when i == k => tickets[k],
            _ when i <  k => Math.Min(tickets[i], tickets[k]),
            _ when i >  k => Math.Min(tickets[i], tickets[k] - 1),
        });
}