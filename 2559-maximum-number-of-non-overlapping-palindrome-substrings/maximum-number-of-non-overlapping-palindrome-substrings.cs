public class Solution
{
    public int MaxPalindromes(string s, int k)
    {
        var n = s.Length;
        var dp = new int[n + 1];
        var oddLen = k % 2 != 0 ? k : k + 1;
        var evnLen = k % 2 == 0 ? k : k + 1;

        for (var i = 0; i < n; i++)
        {
            dp[i + 1] = Math.Max(dp[i + 1], dp[i]);

            if (IsPalindrome(i, i + oddLen))
                dp[i + oddLen] = Math.Max(dp[i + oddLen], dp[i] + 1);

            if (IsPalindrome(i, i + evnLen))
                dp[i + evnLen] = Math.Max(dp[i + evnLen], dp[i] + 1);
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