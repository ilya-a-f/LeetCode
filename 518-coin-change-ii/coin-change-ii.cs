public class Solution
{
    public int Change(int amount, int[] coins)
    {
        var dp = new int[amount + 1];
        dp[0] = 1;

        for (var i = 0; i < coins.Length; i++)
        for (var a = coins[i]; a <= amount; a++)
            dp[a] += dp[a - coins[i]];

        return dp[amount];
    }
}