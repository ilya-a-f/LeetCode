public class Solution
{
    public int LongestPalindromeSubseq(string s)
    {
        var prev = 0;
        var n = s.Length;
        var dp = new int[n];

        for (var i = n - 1; i >= 0; i--, prev = 0)
        for (var j = i; j <= n - 1; j++)
        {
            var curr = dp[j];

            if (i == j)
            {
                dp[j] = 1;
            }
            else if (s[i] == s[j])
            {
                dp[j] = prev + 2;
            }
            else
            {
                dp[j] = Math.Max(dp[j], dp[j - 1]);
            }

            prev = curr;
        }

        return dp[n - 1];
    }
}