public class Solution
{
    public int MinimumCost(int[] cost) =>
        cost.OrderDescending().Where((c, i) => ((i + 1) % 3 != 0)).Sum();
}