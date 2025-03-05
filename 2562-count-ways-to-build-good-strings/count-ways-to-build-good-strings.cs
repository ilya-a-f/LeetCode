public class Solution
{
    const int Module = 1_000_000_007;

    public int CountGoodStrings(int low, int high, int zero, int one)
    {
        /*
        var result = 0;
        var dict = new Dictionary<int, int>();

        for (var len = low; len <= high; len++)
        {
            result += Count(len - zero);
            result %= Module;
            result += Count(len - one);
            result %= Module;
        }

        return result;

        int Count(int len)
        {
            if (len < 0)
                return 0;
            
            if (len == 0)
                return 1;

            if (dict.TryGetValue(len, out var value))
                return value;
            
            dict[len] = (Count(len - zero) + Count(len - one)) % Module;
            return dict[len];
        }
        */

        var dp = new int[high + 1];
        dp[0] = 1;

        for (var i = 1; i <= high; i++)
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
        }

        var result = 0;
        for (var i = low; i <= high; i++)
        {
            result += dp[i];
            result %= Module;
        }

        return result;
    }
}