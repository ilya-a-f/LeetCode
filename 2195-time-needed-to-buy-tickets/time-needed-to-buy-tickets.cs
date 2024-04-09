public class Solution
{
    public int TimeRequiredToBuy(int[] tickets, int k) =>
        tickets.Select((ticket, i) => i switch
        {
            _ when i == k => ticket,
            _ when i <  k => Math.Min(ticket, tickets[k]),
            _ when i >  k => Math.Min(ticket, tickets[k] - 1),
        }).Sum();
}