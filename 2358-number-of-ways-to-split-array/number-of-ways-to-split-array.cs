public class Solution
{
    public int WaysToSplitArray(int[] nums)
    {
        var sumL = 0L;
        var sumR = nums.Sum(num => 1L * num);
        var result = 0;

        for (var i = 0; i < nums.Length - 1; i++)
        {
            sumL += nums[i];
            sumR -= nums[i];
            result += (sumL >= sumR) ? 1 : 0;
        }

        return result;
    }
}