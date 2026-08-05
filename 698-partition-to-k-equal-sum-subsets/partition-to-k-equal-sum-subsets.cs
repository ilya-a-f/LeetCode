public class Solution
{
    public bool CanPartitionKSubsets(int[] nums, int k)
    {
        if (!TryGetPartitionSum(out var partitionSum))
            return false;

        var n = nums.Length;
        var totalMasks = 1 << n;
        var dp = new int[totalMasks];
        Array.Fill(dp, partitionSum);
        dp[0] = 0;

        for (var mask = 1; mask < totalMasks; mask++)
        for (var tmp = mask; tmp > 0; tmp = tmp & (tmp - 1))
        {
            var lowest = int.TrailingZeroCount(tmp);
            var others = mask ^ 1 << lowest;
            var curSum = dp[others] + nums[lowest];

            if (curSum <= partitionSum)
            {
                dp[mask] = curSum % partitionSum;
                break;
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