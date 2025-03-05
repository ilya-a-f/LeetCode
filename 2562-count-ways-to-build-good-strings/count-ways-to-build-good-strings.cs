public class Solution
{
    const int Module = 1_000_000_007;

    public int CountGoodStrings(int low, int high, int zero, int one)
    {
        var result = 0;
        var dp = new int[high + 1];
        dp[0] = 1;

        for (var i = 0; i <= high; i++)
        {
            if (i - zero >= 0)
            {
                dp[i] += dp[i - zero];
                dp[i] %= Module;
            }
            
            if (i - one >= 0)
            {
                dp[i] += dp[i - one];                
                dp[i] %= Module;
            }

            if (i >= low && i <= high)
            {
                result += dp[i];
                result %= Module;
            }
        }

        return result;
    }
}