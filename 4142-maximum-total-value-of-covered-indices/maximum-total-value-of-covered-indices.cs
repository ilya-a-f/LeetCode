public class Solution
{
    public long MaxTotal(int[] nums, string s)
    {
        // DP state:
        // dp0 - the max total value so far without a token moving left
        // dp1 - the max total value so far with a token moving left
        // long.MinValue - special value for "impossible"

        var dp0 = 0L;
        var dp1 = long.MinValue;

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            if (s[i] == '0')
            {
                dp0 = Math.Max(dp0, dp1 + nums[i]);
                dp1 = long.MinValue;
            }
            else
            {
                dp1 = Math.Max(dp0, dp1 + nums[i]);
                dp0 = dp0 + nums[i];
            }
        }

        return dp0;
    }
}