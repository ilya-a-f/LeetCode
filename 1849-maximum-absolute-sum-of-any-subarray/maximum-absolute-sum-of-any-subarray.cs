public class Solution
{
    public int MaxAbsoluteSum(int[] nums)
    {
        int cur = 0, cum = 0;

        var max = nums.Max(num => cur = Math.Max(num, num + cur));
        var min = nums.Max(num => cum = Math.Max(-num, -num + cum));

        return Math.Max(max, min);
    }
}