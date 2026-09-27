public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var pairs = 0;
        var result = 0;
        var dict = new Dictionary<(int F, int S), int>();

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
            {
                pairs += 1;
                continue;
            }

            var min = Math.Min(nums[i], nums[i - 1]);
            var max = Math.Max(nums[i], nums[i - 1]);
            var pair = (min, max);
            var count = dict[pair] = dict.GetValueOrDefault(pair) + 1;
            result = Math.Max(result, count);
        }

        return result + pairs;
    }
}