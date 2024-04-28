public class Solution
{
    public int LongestMonotonicSubarray(int[] nums)
    {
        var curInc = 0;
        var curDec = 0;
        var maxInc = 0;
        var maxDec = 0;
        int? prev = null;

        foreach (var curr in nums)
        {
            curInc = curr > prev ? curInc + 1 : 1;
            curDec = curr < prev ? curDec + 1 : 1;
            maxInc = Math.Max(curInc, maxInc);
            maxDec = Math.Max(curDec, maxDec);
            prev = curr;
        }

        return Math.Max(maxInc, maxDec);
    }
}