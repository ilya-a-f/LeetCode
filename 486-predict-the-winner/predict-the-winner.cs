public class Solution
{
    public bool PredictTheWinner(int[] nums)
    {
        var n = nums.Length;
        var dp = new int[n];

        for (var left = n - 1; left >= 0; left--)
        for (var right = left; right < n; right++)
        {
            if (left == right)
            {
                dp[right] = nums[right];
            }
            else
            {
                var delta1 = -dp[right] + nums[left];
                var delta2 = -dp[right - 1] + nums[right];
                dp[right] = Math.Max(delta1, delta2);
            }
        }

        return dp[n - 1] >= 0;
    }
}