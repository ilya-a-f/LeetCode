public class Solution
{
    Dictionary<int, int> cache = new();

    public int CombinationSum4(int[] nums, int target) =>
        cache.ContainsKey(target) ? cache[target] : cache[target] = target switch
        {
            > 0 => nums.Sum(num => CombinationSum4(nums, target - num)),
            < 0 => 0,
              0 => 1,
        };
}