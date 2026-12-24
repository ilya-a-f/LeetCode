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
        {
            for (var j = 0; j < c; j++)
            {
                var cost = costs[i][j];
                var op0 = j != 0 ? dp[i][0] : int.MaxValue;
                var op1 = j != 1 ? dp[i][1] : int.MaxValue;
                var op2 = j != 2 ? dp[i][2] : int.MaxValue;
                dp[i + 1][j] = Math.Min(op0, Math.Min(op1, op2)) + cost;
            }
        }

        return dp[n].Min();
    }
}