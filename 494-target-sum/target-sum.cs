public class Solution
{
    Dictionary<(int, int), int> cache = new();

    public int FindTargetSumWays(int[] nums, int target, int i = 0) =>
        cache.TryGetValue((target, i), out var n) ? n :
        cache[(target, i)] = (i == nums.Length ? (target == 0 ? 1 : 0) : 
            FindTargetSumWays(nums, target - nums[i], i + 1) +
            FindTargetSumWays(nums, target + nums[i], i + 1));
}