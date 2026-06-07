public class Solution
{
    public long MaxTotal(int[] nums, string s)
    {
        var dp0 = 0L;
        var dp1 = long.MinValue;

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            if (s[i] == '0')
            {
                dp0 = Math.Max(dp0, dp1 + nums[i]);
                dp1 = long.MinValue;
            }

            if (s[i] == '1')
            {
                dp1 = Math.Max(dp0, dp1 + nums[i]);
                dp0 = dp0 + nums[i];
            }
        }

        return dp0;
    }
}