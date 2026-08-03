public class Solution
{
    public bool PredictTheWinner(int[] nums)
    {
        var n = nums.Length;
        var dp = new int[n];

        for (var left = n - 1; left >= 0; left--)
        for (var right = left; right < n; right++)
        {
            if (right == left)
            {
                dp[right] = nums[left];
            }
            else
            {
                var delta1 = nums[left] - dp[right];
                var delta2 = nums[right] - dp[right - 1];
                dp[right] = Math.Max(delta1, delta2);
            }
        }

        return dp[n - 1] >= 0;
    }
}