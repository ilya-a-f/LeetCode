public class Solution
{
    public int[] SingleNumber(int[] nums)
    {
        var xor = 0;
        var result = new int[2];

        foreach (var num in nums)
        {
            xor ^= num;
        }

        var bit = int.TrailingZeroCount(xor);

        foreach (var num in nums)
        {
            var index = num >> bit & 1;
            result[index] ^= num;
        }

        return result;
    }
}