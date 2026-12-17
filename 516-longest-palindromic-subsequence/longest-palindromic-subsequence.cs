public class Solution
{
    public int LongestPalindromeSubseq(string s)
    {
        var n = s.Length;
        var dp = new int[n, n];

        for (var i = n - 1; i >= 0; i--)
        for (var j = 0; j <= n - 1; j++)
        {
            if (i > j)
            {
                dp[i, j] = 0;
            }
            else if (i == j)
            {
                dp[i, j] = 1;
            }
            else if (s[i] == s[j])
            {
                var prev = i + 1 < n && j - 1 >= 0 ? dp[i + 1, j - 1] : 0;
                dp[i, j] = prev + 2;
            }
            else
            {
                var op1 = i + 1 <  n ? dp[i + 1, j] : 0;
                var op2 = j - 1 >= 0 ? dp[i, j - 1] : 0;
                dp[i, j] = Math.Max(op1, op2);
            }
        }

        return dp[0, n - 1];
    }
}