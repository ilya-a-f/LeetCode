public class Solution
{
    Dictionary<int, int> cache = new();

    public int CombinationSum4(int[] nums, int target) =>
        cache.TryGetValue(target, out var value) ?
            value : cache[target] = target switch
            {
                  0 => 1,
                < 0 => 0,
                > 0 => nums.Sum(num => CombinationSum4(nums, target - num)),
            };
}