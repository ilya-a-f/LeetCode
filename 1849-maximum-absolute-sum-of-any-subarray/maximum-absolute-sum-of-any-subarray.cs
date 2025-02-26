public class Solution
{
    public int MaxAbsoluteSum(int[] nums)
    {
        var result = int.MinValue;
        var curMax = 0;
        var curMin = 0;

        foreach (var num in nums)
        {
            curMax = Math.Max(num, curMax + num);
            curMin = Math.Min(num, curMin + num);            
            result = Math.Max(result, curMax);
            result = Math.Max(result, Math.Abs(curMin));
        }

        return result;
    }
}