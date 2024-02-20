public class Solution
{
    public int[] SingleNumber(int[] nums)
    {
        var x = nums.Aggregate((acc, num) => acc ^ num);
        var i = int.TrailingZeroCount(x);

        return nums
            .GroupBy(num => num & 1 << i)
            .Select(g => g.Aggregate((acc, num) => acc ^ num))
            .ToArray();
    }
}