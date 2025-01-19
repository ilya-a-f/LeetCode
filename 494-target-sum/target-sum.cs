public class Solution
{
    public int FindTargetSumWays(ReadOnlySpan<int> nums, int target) =>
        nums.IsEmpty ? (target == 0 ? 1 : 0) : 
            FindTargetSumWays(nums[1..], target - nums[0]) +
            FindTargetSumWays(nums[1..], target + nums[0]);
}