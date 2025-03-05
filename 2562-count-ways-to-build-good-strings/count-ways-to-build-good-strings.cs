public class Solution
{
    const int Modulo = 1_000_000_007;

    public int CountGoodStrings(int low, int high, int zero, int one)
    {
        var result = 0;
        var dp = new int[high + 1];
        dp[0] = 1;

        for (var i = 1; i <= high; i++)
        {
            if (i >= zero)
            {
                dp[i] += dp[i - zero];
                dp[i] %= Modulo;
            }
            
            if (i >= one)
            {
                dp[i] += dp[i - one];
                dp[i] %= Modulo;
            }

            if (i >= low && i <= high)
            {
                result += dp[i];
                result %= Modulo;
            }
        }

        return result;
    }
}