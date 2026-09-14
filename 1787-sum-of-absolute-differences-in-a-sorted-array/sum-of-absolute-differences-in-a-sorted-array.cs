public class Solution
{
    public int[] GetSumAbsoluteDifferences(int[] nums)
    {
        var sumL = 0;
        var sumR = 0;
        var n = nums.Length;
        var result = new int[n];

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