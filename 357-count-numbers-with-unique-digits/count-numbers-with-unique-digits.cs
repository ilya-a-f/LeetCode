public class Solution
{
    public int CountNumbersWithUniqueDigits(int n)
    {
        var result = 1;
        Span<int> dp = stackalloc int[n + 1];
        dp[0] = 1;

        for (var i = 1; i <= n; i++)
        {
            var digits = i == 1 ? 9 : 10;
            var left = digits - i + 1;
            dp[i] = dp[i - 1] * left;
            result += dp[i];
        }

        return result;
    }
}