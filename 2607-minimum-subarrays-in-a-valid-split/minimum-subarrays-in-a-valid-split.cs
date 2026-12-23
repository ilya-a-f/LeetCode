public class Solution
{
    public int ValidSubarraySplit(int[] nums)
    {
        var n = nums.Length;
        var dp = new int[n + 1];
        Array.Fill(dp, int.MaxValue);
        dp[0] = 0;

        for (var i = 1; i <= n; i++)
        for (var j = 1; j <= i; j++)
        {
            if (dp[j - 1] != int.MaxValue &&
                GCD(nums[j - 1], nums[i - 1]) > 1)
                dp[i] = Math.Min(dp[i], dp[j - 1] + 1);
        }

        return dp[n] == int.MaxValue ? -1 : dp[n];
    }

    int GCD(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        
        return a;
    }
}