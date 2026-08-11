public class Solution
{
    public int TwoEggDrop(int n)
    {
        var dp = new int[n + 1];
        Array.Fill(dp, int.MaxValue);

        for (var i = 0; i <= n; i++)
        for (var j = 1; j <= i; j++)
        {
            var prev = dp[i - j] + 1;
            var op = Math.Max(j, prev);
            dp[i] = Math.Min(dp[i], op);
        }

        return dp[n];
    }
}