public class Solution
{
    public int MaxPalindromes(string s, int k)
    {
        var n = s.Length;
        var dp = new int[n + 1];

        for (var i = 0; i < n; i++)
        for (var j = i + k; j <= i + k + 1; j++)
        {
            dp[i + 1] = Math.Max(dp[i + 1], dp[i]);

            if (IsPalindrome(i, j))
                dp[j] = Math.Max(dp[j], dp[i] + 1);
        }

        return dp[n];

        bool IsPalindrome(int start, int end)
        {
            if (end > s.Length)
                return false;

            for (; start < end; start++, end--)
            {
                if (s[start] != s[end - 1])
                    return false;
            }

            return true;
        }
    }
}