public class Solution
{
    public int MinCostClimbingStairs(int[] cost) =>
        cost.Aggregate(
            seed: (minus2: 0, minus1: 0),
            func: (a, c) => (a.minus1, c + Math.Min(a.minus2, a.minus1)),
            resultSelector: a => Math.Min(a.minus2, a.minus1));
}