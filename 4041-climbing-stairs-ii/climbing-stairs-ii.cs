public class Solution
{
    public int ClimbStairs(int n, int[] costs)
    {
        var dp = new int[n + 1];
        Array.Fill(dp, int.MaxValue);
        dp[0] = 0;

        for (var i = 0; i < dp.Length; i++)
        for (var j = i + 1; j <= i + 3; j++)
        {
            if (j < dp.Length)
            {
                var cost = costs[j - 1];
                cost += (j - i) * (j - i);
                dp[j] = Math.Min(dp[j], dp[i] + cost);
            }
        }

        return dp[^1];
    }
}