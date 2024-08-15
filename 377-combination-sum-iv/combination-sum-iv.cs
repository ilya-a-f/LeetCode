public class Solution
{
    Dictionary<int, int> memo = new();

    public int CombinationSum4(int[] nums, int target) =>
        memo.TryGetValue(target, out var value) ?
            value : memo[target] = target switch
            {
                  0 => 1,
                < 0 => 0,
                > 0 => nums.Sum(n => CombinationSum4(nums, target - n)),
            };
}