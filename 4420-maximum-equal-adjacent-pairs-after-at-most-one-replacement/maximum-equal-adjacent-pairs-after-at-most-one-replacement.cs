using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int MaxEqualAdjacentPairs(int[] nums)
    {
        var existedPairs = 0;
        var maxCreatedPairs = 0;
        var mask1 = Random.Shared.Next();
        var mask2 = Random.Shared.Next();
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
            var pair = ((1L * max << 32) ^ mask1) + (min ^ mask2);
            ref var count = ref GetValueRefOrAddDefault(dict, pair, out _);
            maxCreatedPairs = Math.Max(count += 1, maxCreatedPairs);
        }

        return existedPairs + maxCreatedPairs;
    }
}