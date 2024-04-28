public class Solution
{
    public int LongestMonotonicSubarray(int[] nums)
    {
        var curInc = 0;
        var curDec = 0;
        var maxInc = 0;
        var maxDec = 0;
        int? pre = null;

        foreach (var num in nums)
        {
            curInc = num > pre ? curInc + 1 : 1;
            curDec = num < pre ? curDec + 1 : 1;
            maxInc = Math.Max(curInc, maxInc);
            maxDec = Math.Max(curDec, maxDec);
            pre = num;
        }

        return Math.Max(maxInc, maxDec);
    }
}