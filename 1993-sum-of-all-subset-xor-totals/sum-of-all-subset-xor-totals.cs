public class Solution
{
    public int SubsetXORSum(int[] nums)
    {
        var result = 0;

        for (var subset = 0; subset < (1 << nums.Length); subset++)
        {
            var xor = 0;

            for (var mask = subset; mask != 0; mask &= mask - 1)
                xor ^= nums[int.TrailingZeroCount(mask)];

            result += xor;
        }

        return result;
    }
}