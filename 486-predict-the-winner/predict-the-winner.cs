public class Solution
{
    public bool PredictTheWinner(int[] nums)
    {
        var dp = new int[nums.Length];

        for (var left = nums.Length - 1; left >= 0; left--)
        for (var right = left; right < nums.Length; right++)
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

        return dp[nums.Length - 1] >= 0;
    }
}