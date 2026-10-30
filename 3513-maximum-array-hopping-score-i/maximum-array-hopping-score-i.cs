public class Solution
{
    public int MaxScore(int[] nums)
    {
        var n = nums.Length;
        var dp = new int[n];

        for (var i = 0; i < n - 1; i++)
        for (var j = i + 1; j < n; j++)
        {
            var score = (j - i) * nums[j];
            dp[j] = Math.Max(dp[j], dp[i] + score);
        }

        return dp[^1];
    }
}