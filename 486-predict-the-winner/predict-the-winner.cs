public class Solution
{
    public bool PredictTheWinner(int[] nums)
    {
        var n = nums.Length;
        var dp = new int[n, n + 1];
        return ScoreDelta(0, n) >= 0;

        int ScoreDelta(int left, int right)
        {
            if (left == right)
                return 0;

            if (dp[left, right] != 0)
                return dp[left, right];

            var delta1 = -ScoreDelta(left + 1, right) + nums[left];
            var delta2 = -ScoreDelta(left, right - 1) + nums[right - 1];
            return dp[left, right] = Math.Max(delta1, delta2);
        }
    }
}