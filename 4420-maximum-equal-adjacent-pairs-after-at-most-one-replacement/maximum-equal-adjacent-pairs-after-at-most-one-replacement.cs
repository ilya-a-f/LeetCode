public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var createdPairs = 0;
        var existingPairs = 0;
        var dict = new Dictionary<(int, int), int>();

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
            {
                existingPairs += 1;
                continue;
            }

            var max = Math.Max(nums[i], nums[i - 1]);
            var min = Math.Min(nums[i], nums[i - 1]);
            var pair = (max, min);
            var count = dict[pair] = dict.GetValueOrDefault(pair) + 1;
            createdPairs = Math.Max(createdPairs, count);
        }

        return createdPairs + existingPairs;
    }
}