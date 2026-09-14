public class Solution
{
    public int[] GetSumAbsoluteDifferences(int[] nums)
    {
        var sumL = 0;
        var sumR = nums.Sum();
        var n = nums.Length;
        var result = new int[n];

        for (var i = 0; i < n; i++)
        {
            sumR -= nums[i];
            result[i] += nums[i] * i - sumL;
            result[i] += sumR - nums[i] * (n - i - 1);
            sumL += nums[i];
        }

        return result;
    }
}