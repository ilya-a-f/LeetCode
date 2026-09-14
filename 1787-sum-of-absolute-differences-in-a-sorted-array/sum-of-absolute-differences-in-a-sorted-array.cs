public class Solution
{
    public int[] GetSumAbsoluteDifferences(int[] nums)
    {
        var n = nums.Length;
        var result = new int[n];
        var (sumL, sumR) = (0, 0);

        for (var i = 0; i < n; i++)
        {
            var j = n - i - 1;
            result[i] += nums[i] * i - sumL;
            result[j] += sumR - nums[j] * i;
            sumL += nums[i];
            sumR += nums[j];
        }

        return result;
    }
}