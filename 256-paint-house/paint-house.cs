public class Solution
{
    public int MinCost(int[][] costs)
    {
        var n = costs.Length;
        var c = costs[0].Length;
        var dp = new int[n + 1][];
        dp[0] = [0, 0, 0];

        for (var i = 1; i <= n; i++)
            dp[i] = [int.MaxValue, int.MaxValue, int.MaxValue];

        for (var i = 0; i < n; i++)
        for (var j = 0; j < c; j++)
        for (var k = 0; k < c; k++)
        {
            if (j != k)
                dp[i + 1][j] = Math.Min(dp[i + 1][j], dp[i][k] + costs[i][j]);
        }

        return dp[n].Min();
    }
}