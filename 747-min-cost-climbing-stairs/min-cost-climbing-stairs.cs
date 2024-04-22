public class Solution
{
    public int MinCostClimbingStairs(int[] cost) =>
        cost.Aggregate(
            seed: (prev1: 0, prev2: 0),
            func: (a, c) => (c + Math.Min(a.prev1, a.prev2), a.prev1),
            resultSelector: a => Math.Min(a.prev1, a.prev2));
}