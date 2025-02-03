public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var result = 0;
        var sumL = 0L;
        var sumR = 0L;

        foreach (var num in nums)
            sumR += num;

        foreach (var num in nums.AsSpan(..^1))
        {
            sumL += num;
            sumR -= num;
            result += (sumL >= sumR) ? 1 : 0;
        }

        return result;
    }
}