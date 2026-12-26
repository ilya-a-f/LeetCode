public class Solution
{
    public int Change(int amount, int[] coins)
    {
        var dp = new int[amount + 1];
        dp[0] = 1;

        foreach (var coin in coins)
        {
            for (var a = coin; a <= amount; a++)
                dp[a] += dp[a - coin];
        }

        return dp[amount];
    }
}