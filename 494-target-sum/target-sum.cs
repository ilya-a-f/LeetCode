public class Solution
{
    Dictionary<(int, int), int> cache = new();

    public int FindTargetSumWays(int[] nums, int target)
    {
        return Search(0, target);

        int Search(int index, int target)
        {
            if (cache.TryGetValue((index, target), out var ways))
                return ways;

            if (index == nums.Length)
                return target == 0 ? 1 : 0;

            ways += Search(index + 1, target - nums[index]);
            ways += Search(index + 1, target + nums[index]);
            return cache[(index, target)] = ways;
        }
    }
}