public class Solution
{
    public int CountNumbersWithUniqueDigits(int n)
    {
        Span<int> dp = stackalloc int[n + 1];
        var result = dp[0] = 1;

        for (var i = 1; i <= n; i++)
        {
            var digits = (i == 1) ? 9 : 10;
            var available = digits - i + 1;
            dp[i] = dp[i - 1] * available;
            result += dp[i];
        }

        return result;
    }
}