public class Solution
{
    public int[] MinCosts(int[] costs, int min = int.MaxValue) =>
        Array.ConvertAll(costs, cost => min = Math.Min(cost, min));
}