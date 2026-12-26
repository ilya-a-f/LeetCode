public class Solution
{
    public int Change(int amount, int[] coins)
    {
        var m = amount + 1;
        var n = coins.Length;
        var dp = new int[m];
        dp[0] = 1;

        for (var i = 0; i < n; i++)
        {
            var coin = coins[i];
            
            for (var a = 0; a < m; a++)
            {
                if (a - coin >= 0)
                    dp[a] += dp[a - coin];
            }
        }

        return dp[amount];
    }
}