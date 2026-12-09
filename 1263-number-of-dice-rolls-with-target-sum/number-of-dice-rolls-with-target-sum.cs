public class Solution
{
    public int NumRollsToTarget(int n, int k, int t)
    {
        var dp = new int[n + 1, t + 1];
        dp[0, 0] = 1;

        for (var index = 1; index <= n; index++)
        for (var summa = 0; summa <= t; summa++)
        {
            for (var i = 1; i <= k; i++)
            {
                if (summa - i >= 0)
                {
                    dp[index, summa] += dp[index - 1, summa - i];
                    dp[index, summa] %= 1_000_000_007;
                }
            }
        }

        return dp[n, t];
    }
}