public class Solution
{
    public int MinimumAverageDifference(int[] nums)
    {
        var sumL = 0L;
        var sumR = 0L;
        var n = nums.Length;
        var resultIndex = 0;
        var resultValue = long.MaxValue;

        foreach (var num in nums)
            sumR += num;

        for (var i = 0; i < n; i++)
        {
            sumL += nums[i];
            sumR -= nums[i];

            var avgL = Average(sumL, i + 1);
            var avgR = Average(sumR, n - i - 1);
            var avgDiff = Math.Abs(avgL - avgR);

            if (resultValue > avgDiff)
            {
                resultValue = avgDiff;
                resultIndex = i;
            }
        }

        return resultIndex;

        static long Average(long sum, int c) =>
            c == 0 ? 0 : sum / c;
    }
}