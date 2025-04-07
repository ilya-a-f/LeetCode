public class Solution
{
    public int SubsetXORSum(int[] nums)
    {
        var result = 0;

        for (var subset = 0; subset < (1 << nums.Length); subset++)
        {
            var xor = 0;
            var mask = subset;

            while (mask != 0)
            {
                var i = int.TrailingZeroCount(mask);
                xor ^= nums[i];
                mask &= mask - 1;
            }

            result += xor;
        }

        return result;
    }
}