public class Solution
{
    const int MaxN = 8;
    static readonly int[] result = Init(MaxN);

    static int[] Init(int n)
    {
        var result = new int[n + 1];
        var dp = new int[n + 1];
        result[0] = dp[0] = 1;

        for (var i = 1; i <= n; i++)
        {
            var totalDigits = (i == 1) ? 9 : 10;
            var freeDigits = totalDigits - i + 1;
            dp[i] = dp[i - 1] * freeDigits;
            result[i] = result[i - 1] + dp[i];
        }

        return result;
    }

    public int CountNumbersWithUniqueDigits(int n) => result[n];
}