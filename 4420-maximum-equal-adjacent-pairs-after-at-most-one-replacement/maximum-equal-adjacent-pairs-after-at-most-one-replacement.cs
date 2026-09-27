using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var existedPairs = 0;
        var maxCreatedPairs = 0;
        var dict = new Dictionary<(int, int), int>();

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
            {
                existedPairs += 1;
                continue;
            }

            var max = Math.Max(nums[i], nums[i - 1]);
            var min = Math.Min(nums[i], nums[i - 1]);
            ref var count = ref GetValueRefOrAddDefault(dict, (max, min), out _);
            maxCreatedPairs = Math.Max(count += 1, maxCreatedPairs);
        }

        return existedPairs + maxCreatedPairs;
    }
}