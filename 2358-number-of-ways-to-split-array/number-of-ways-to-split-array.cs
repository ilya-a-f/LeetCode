public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var sumL = 0L;
        var sumR = 0L;
        var result = 0;

        foreach (var num in nums)
            sumR += num;

        var span = nums.AsSpan(..^1);

        foreach (var num in span)
        {
            sumL += num;
            sumR -= num;
            if (sumL >= sumR)
                result += 1;
        }

        return result;
    }
}