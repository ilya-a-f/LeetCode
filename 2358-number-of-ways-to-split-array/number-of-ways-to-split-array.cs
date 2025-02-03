public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var sumL = 0L;
        var sumR = 0L;
        var result = 0;

        for (var i = 0; i < nums.Length; i++)
            sumR += nums[i];

        for (var i = 0; i < nums.Length - 1; i++)
        {
            sumL += nums[i];
            sumR -= nums[i];

            if (sumL >= sumR)
                result += 1;
        }

        return result;
    }
}