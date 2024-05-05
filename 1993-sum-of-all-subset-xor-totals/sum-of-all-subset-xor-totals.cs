public class Solution
{
    public int SubsetXORSum(int[] nums)
    {
        var result = 0;

        for (var i = 0; i < 1 << nums.Length; i++)
        {
            var xor = 0;

            for (var j = 0; j < nums.Length; j++)
                if ((i & (1 << j)) != 0)
                    xor ^= nums[j];

            result += xor;
        }

        return result;
    }
}