public class Solution
{
    public int MaxAbsoluteSum(int[] nums)
    {
        var resMax = int.MinValue;
        var resMin = int.MaxValue;
        var curMax = 0;
        var curMin = 0;

        foreach (var num in nums)
        {
            curMax = Math.Max(num, curMax + num);
            curMin = Math.Min(num, curMin + num);            
            resMax = Math.Max(resMax, curMax);
            resMin = Math.Min(resMin, curMin);
        }

        return Math.Max(resMax, Math.Abs(resMin));
    }
}