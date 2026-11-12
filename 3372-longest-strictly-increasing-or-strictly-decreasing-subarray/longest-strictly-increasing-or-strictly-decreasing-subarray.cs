public class Solution
{
    public int LongestMonotonicSubarray(int[] nums)
    {
        int? prev = null;
        var (curInc, maxInc) = (0, 0);
        var (curDec, maxDec) = (0, 0);

        foreach (var num in nums)
        {
            curInc = num > prev ? curInc + 1 : 1;
            curDec = num < prev ? curDec + 1 : 1;
            maxInc = Math.Max(curInc, maxInc);
            maxDec = Math.Max(curDec, maxDec);
            prev = num;
        }

        return Math.Max(maxInc, maxDec);
    }
}