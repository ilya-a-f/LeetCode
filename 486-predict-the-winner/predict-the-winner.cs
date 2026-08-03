public class Solution
{
    public bool PredictTheWinner(int[] nums)
    {
        var n = nums.Length;
        var dp = new int[n, n];

        for (var left = n - 1; left >= 0; left--)
        for (var right = left; right < n; right++)
        {
            if (left == right)
            {
                dp[left, right] = nums[left];
            }
            else
            {
                var delta1 = -dp[left + 1, right] + nums[left];
                var delta2 = -dp[left, right - 1] + nums[right];
                dp[left, right] = Math.Max(delta1, delta2);
            }
        }

        return dp[0, n - 1] >= 0;
    }
}