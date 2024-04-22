public class Solution
{
    public int MinCostClimbingStairs(int[] cost)
    {
        var result = cost.Append(0).ToList();

        for (var i = 2; i < result.Count; i++)
        {
            result[i] += Math.Min(result[i - 1], result[i - 2]);
        }

        return result[^1];
    }
}