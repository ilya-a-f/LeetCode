public class Solution
{
    public int NumRollsToTarget(int n, int k, int t)
    {
        var dp = new int[t + 1];
        dp[0] = 1;

        for (var index = 1; index <= n; index++)
        for (var summa = t; summa >= 0; summa--)
        {
            dp[summa] = 0;
            var min = Math.Min(k, summa);

            for (var i = 1; i <= min; i++)
            {
                dp[summa] += dp[summa - i];
                dp[summa] %= 1_000_000_007;
            }
        }

        return dp[t];
    }
}