public class Solution
{
    public int SubtractProductAndSum(int n) =>
        n.ToString().Aggregate(1, (agg, c) => agg * (c - '0')) -
        n.ToString().Aggregate(0, (agg, c) => agg + (c - '0'));
}