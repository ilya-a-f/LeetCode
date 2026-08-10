public class Solution
{
    public bool WinnerSquareGame(int n)
    {
        var dp = new BitArray(n + 1);

        for (var i = 1; i <= n; i++)
        for (var j = 1; j * j <= i; j++)
        {
            if (dp[i - j * j] == false)
            {
                dp[i] = true;
                break;
            }
        }

        return dp[n];
    }
}