public class Solution
{
    public long MinimumCost(
        int cost1, int cost2, int costBoth,
        int need1, int need2)
    {
        if (need1 > need2)
            return MinimumCost(cost2, cost1, costBoth, need2, need1);

        // 0 units of type3
        var op1 = 1L * cost1 * need1 + 1L * cost2 * need2;

        // min(need1, need2) units of type3
        var op2 = 1L * need1 * costBoth + 1L * (need2 - need1) * cost2;

        // max(need1, need2) units of type3
        var op3 = 1L * need2 * costBoth;

        return Math.Min(op1, Math.Min(op2, op3));
    }
}