public class Solution
{
    public int MinCostClimbingStairs(int[] cost) =>
        cost.Skip(2).Aggregate(
            seed: (minus2: cost[0], minus1: cost[1]),
            func: (a, c) => (a.minus1, c + Math.Min(a.minus2, a.minus1)),
            resultSelector: a => Math.Min(a.minus2, a.minus1));
}