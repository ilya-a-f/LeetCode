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
            var a = nums[right] - dp[right - 1];
            var b = nums[left] - dp[right];
            dp[right] = Math.Max(a, b);
        }

        return dp[n - 1] >= 0;
    }
}