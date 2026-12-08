public class Solution
{
    public int MinimumAverageDifference(int[] nums)
    {
        var n = nums.Length;
        var (sumL, sumR) = (0L, 0L);
        
        foreach (var num in nums)
            sumR += num;
        
        var resultIndex = 0;
        var minAvgDiff = long.MaxValue;
        
        for (var i = 0; i < n; i++)
        {
            sumL += nums[i];
            sumR -= nums[i];
            var avgL = sumL / (i + 1);
            var avgR = (n - i - 1) != 0 ? sumR / (n - i - 1) : 0;
            var avgDiff = Math.Abs(avgL - avgR);

            if (minAvgDiff > avgDiff)
            {
                minAvgDiff = avgDiff;
                resultIndex = i;
            }
        }

        return resultIndex;
    }
}