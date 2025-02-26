public class Solution
{
    public int MaxAbsoluteSum(int[] nums)
    {
        int min = 0, max = 0, res = 0;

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