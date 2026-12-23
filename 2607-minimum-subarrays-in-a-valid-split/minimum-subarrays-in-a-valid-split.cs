public class Solution
{
    public int ValidSubarraySplit(int[] nums)
    {
        var n = nums.Length;
        var dp = new int[n];
        Array.Fill(dp, int.MaxValue);

        for (var i = 0; i < n; i++)
        for (var j = 0; j <= i; j++)
        {
            if (GCD(nums[j], nums[i]) > 1)
            {
                var split = dp.ElementAtOrDefault(j - 1);
                if (split == int.MaxValue)
                    continue;

                dp[i] = Math.Min(dp[i], split + 1);
            }
        }

        return dp[^1] == int.MaxValue ? -1 : dp[^1];
    }

    int GCD(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        
        return a;
    }
}