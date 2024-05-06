public class Solution
{
    public int MinimumCost(int[] cost) =>
        cost.OrderDescending().Chunk(3).Sum(c => c.Take(2).Sum());
}