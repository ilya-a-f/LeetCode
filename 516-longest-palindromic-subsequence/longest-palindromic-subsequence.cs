public class Solution
{
    public int LongestPalindromeSubseq(string s)
    {
        var n = s.Length;
        var dp = new int[n, n];

        for (var i = n - 1; i >= 0; i--)
        for (var j = i; j <= n - 1; j++)
        {
            if (i == j)
            {
                dp[i, j] = 1;
            }
            else if (s[i] == s[j])
            {
                dp[i, j] = dp[i + 1, j - 1] + 2;
            }
            else
            {
                dp[i, j] = Math.Max(dp[i + 1, j], dp[i, j - 1]);
            }
        }

        return dp[0, n - 1];
    }
}