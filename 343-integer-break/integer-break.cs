public class Solution
{
    public int IntegerBreak(int n)
    {
        var dp = new int[n + 1];

        for (var i = 0; i < n; i++)
            dp[i] = i;

        for (var i = 0; i <= n; i++)
        {
            for (var j = 0; j < i; j++)
            {
                var product = j * dp[i - j];
                dp[i] = Math.Max(dp[i], product);
            }
        }

        return dp[n];
    }
}