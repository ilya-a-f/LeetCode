public class Solution
{
    public bool PredictTheWinner(int[] nums)
    {
        var n = nums.Length;
        if (int.IsEvenInteger(n))
            return true;

        Span<int> dp = stackalloc int[n];
        nums.CopyTo(dp);

        for (var left = n - 1; left >= 0; left--)
        for (var right = left + 1; right < n; right++)
        {
            var diff1 = nums[left] - dp[right];
            var diff2 = nums[right] - dp[right - 1];
            dp[right] = Math.Max(diff1, diff2);
        }

        return dp[n - 1] >= 0;
    }
}