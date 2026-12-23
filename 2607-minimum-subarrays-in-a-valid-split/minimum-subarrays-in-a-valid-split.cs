public class Solution
{
    public int ValidSubarraySplit(int[] nums)
    {
        var dp = new int[nums.Length];
        Array.Fill(dp, int.MaxValue);

        for (var index = 0; index < nums.Length; index++)
        {
            for (var i = 0; i <= index; i++)
            {
                if (GCD(nums[i], nums[index]) > 1)
                {
                    var split = i - 1 >= 0 ? dp[i - 1] : 0;
                    if (split != int.MaxValue)
                        dp[index] = Math.Min(dp[index], split + 1);
                }
            }
        }

        var ans = dp[^1];
        return ans == int.MaxValue ? -1 : ans;
    }

    int GCD(int a, int b)
    {
        while (b != 0)
            (a, b) = (b, a % b);
        
        return a;
    }
}