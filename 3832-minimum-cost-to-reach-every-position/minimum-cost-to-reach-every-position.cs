public class Solution
{
    public int[] MinCosts(int[] costs)
    {
        for (var i = 1; i < costs.Length; i++)
            costs[i] = Math.Min(costs[i], costs[i - 1]);

        return costs;
    }
        //Array.ConvertAll(costs, cost => min = Math.Min(cost, min));
}