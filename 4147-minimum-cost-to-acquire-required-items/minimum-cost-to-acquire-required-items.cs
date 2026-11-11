public class Solution
{
    public long MinimumCost(
        int cost1, int cost2, int costBoth,
        int need1, int need2)
    {
        var op1 = Cost(both: 0);
        var op2 = Cost(both: need1);
        var op3 = Cost(both: need2);

        return Math.Min(op1, Math.Min(op2, op3));

        long Cost(long both) => both * costBoth +
            Math.Max(0, need1 - both) * cost1 +
            Math.Max(0, need2 - both) * cost2;
    }
}