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
                var op1 = dp[i + 1, j];
                var op2 = dp[i, j - 1];
                dp[i, j] = Math.Max(op1, op2);
            }
        }

        return dp[0, n - 1];
    }
}