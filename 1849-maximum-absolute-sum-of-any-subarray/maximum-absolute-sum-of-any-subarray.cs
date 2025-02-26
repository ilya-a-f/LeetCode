public class Solution
{
    public int MaxAbsoluteSum(int[] nums)
    {
        var res = 0;
        var max = 0;
        var min = 0;

        foreach (var num in nums)
        {
            max = Math.Max(num, num + max);
            min = Math.Min(num, num + min);

            res = Math.Max(res, +max);
            res = Math.Max(res, -min);
        }

        return res;
    }
}