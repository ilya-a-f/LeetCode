public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var sumL = 0L;
        var sumR = nums.Sum(Convert.ToInt64);
        var result = 0;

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