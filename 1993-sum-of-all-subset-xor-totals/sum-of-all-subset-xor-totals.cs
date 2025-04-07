public class Solution
{
    public int SubsetXORSum(int[] nums)
    {
        var result = 0;

        for (var mask = 0; mask < (1 << nums.Length); mask++)
        {
            var xor = 0;

            for (var i = 0; i < nums.Length; i++)
                if ((mask >> i & 1) != 0)
                    xor ^= nums[i];

            result += xor;
        }

        return result;
    }
}