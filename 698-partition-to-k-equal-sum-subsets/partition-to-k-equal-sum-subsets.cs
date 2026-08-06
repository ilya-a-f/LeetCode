public class Solution
{
    public bool CanPartitionKSubsets(int[] nums, int k)
    {
        var sum = nums.Sum();
        if (sum % k != 0)
            return false;

        var totalMasks = 1 << nums.Length;
        var dp = new int[totalMasks];
        var targetSum = sum / k;

        Array.Fill(dp, targetSum);
        dp[0] = 0;

        for (var currMask = 1; currMask < totalMasks; currMask++)
        for (var tmp = currMask; tmp > 0; tmp = tmp & (tmp - 1))
        {
            var currNum = int.TrailingZeroCount(tmp);
            var prevMask = currMask ^ 1 << currNum;
            var currSum = dp[prevMask] + nums[currNum];

            if (currSum <= targetSum)
            {
                dp[currMask] = currSum % targetSum;
                break;
            }
        }

        return dp[totalMasks - 1] == 0;
    }
}