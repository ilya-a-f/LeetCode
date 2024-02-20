public class Solution
{
    public int[] SingleNumber(int[] nums)
    {
        var xor = nums.Aggregate((acc, num) => acc ^ num);
        var i = int.TrailingZeroCount(xor);

        var result = nums
            .GroupBy(num => num & 1 << i)
            .Select(g => g.Aggregate((acc, num) => acc ^ num))
            .ToArray();

        return result;
    }
}