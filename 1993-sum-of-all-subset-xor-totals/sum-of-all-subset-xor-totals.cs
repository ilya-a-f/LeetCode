public class Solution
{
    public int SubsetXORSum(int[] nums)
    {
        var result = 0;

        for (var mask = 0; mask < 1 << nums.Length; mask++)
        {
            var xor = 0;

            for (var pick = mask; pick != 0; pick &= pick - 1)
                xor ^= nums[int.TrailingZeroCount(pick)];

            result += xor;
        }

        return result;
    }
}