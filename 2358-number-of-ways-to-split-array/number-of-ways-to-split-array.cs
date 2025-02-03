public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var sumL = 0L;
        var sumR = 0L;
        var result = 0;

        foreach (var num in nums)
            sumR += num;

        foreach (var num in nums.AsSpan(..^1))
        {
            sumL += num;
            sumR -= num;
            if (sumL >= sumR)
                result += 1;
        }

        return result;
    }
}