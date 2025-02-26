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
            result = new[] { result, curMax, Math.Abs(curMin) }.Max();
        }

        return result;
    }
}