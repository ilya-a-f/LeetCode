public class Solution
{
    public long[] Distance(int[] nums)
    {
        var n = nums.Length;
        var result = new long[n];
        var dictL = new Dictionary<int, (long, long)>();
        var dictR = new Dictionary<int, (long, long)>();

        for (var i = 0; i < n; i++)
        {
            var (sumL, cntL) = dictL.GetValueOrDefault(nums[i]);
            result[i] += i * cntL - sumL;
            dictL[nums[i]] = (sumL + i, cntL + 1);
        }

        for (var j = n - 1; j >= 0; j--)
        {
            var (sumR, cntR) = dictR.GetValueOrDefault(nums[j]);
            result[j] += sumR - j * cntR;
            dictR[nums[j]] = (sumR + j, cntR + 1);
        }

        return result;
    }
}