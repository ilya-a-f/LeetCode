public class Solution
{
    public int[] SingleNumber(int[] nums)
    {
        var result = new int[2];
        var xor = nums.Aggregate((acc, num) => acc ^ num);
        var bit = int.TrailingZeroCount(xor);

        foreach (var num in nums)
        {
            var index = num >> bit & 1;
            result[index] ^= num;
        }

        return result;
    }
}