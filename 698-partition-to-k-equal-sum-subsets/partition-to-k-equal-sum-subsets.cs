public class Solution
{
    public bool CanPartitionKSubsets(int[] nums, int k)
    {
        if (!TryGetPartitionSum(out var partitionSum))
            return false;

        var n = nums.Length;
        var totalMasks = 1 << n;
        var dp = new int[totalMasks];
        Array.Fill(dp, int.MinValue);
        dp[0] = 0;

        for (var mask = 0; mask < totalMasks; mask++)
        {
            if (dp[mask] == int.MinValue)
                continue;

            for (var i = 0; i < n; i++)
            {
                var nextMask = mask | 1 << i;
                var nextSum = dp[mask] + nums[i];

                if (nextMask != mask && nextSum <= partitionSum)
                    dp[nextMask] = nextSum % partitionSum;
            }
        }

        return dp[totalMasks - 1] == 0;

        bool TryGetPartitionSum(out int partitionSum)
        {
            partitionSum = 0;

            if (nums.Length < k)
                return false;

            var (total, max) = (0, 0);

            foreach (var num in nums)
            {
                max = Math.Max(max, num);
                total += num;
            }

            partitionSum = total / k;
            return max <= partitionSum && total % k == 0;
        }
    }
}