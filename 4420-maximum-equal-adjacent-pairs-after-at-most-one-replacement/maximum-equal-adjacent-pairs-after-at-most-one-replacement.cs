using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        int existedPairs = 0, maxCreatedPairs = 0;
        var dict = new Dictionary<long, int>();

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] == nums[i - 1])
            {
                existedPairs += 1;
                continue;
            }

            var max = Math.Max(nums[i], nums[i - 1]);
            var min = Math.Min(nums[i], nums[i - 1]);
            var pair = (1L * max << 32) ^ 0x33333333 + min ^ 0x55555555;
            ref var count = ref GetValueRefOrAddDefault(dict, pair, out _);
            maxCreatedPairs = Math.Max(count += 1, maxCreatedPairs);
        }

        return existedPairs + maxCreatedPairs;
    }
}