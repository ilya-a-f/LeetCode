public class Solution
{
    public double FindMaxAverage(int[] nums, int k)
    {
        var sum = nums.Take(k).Sum();
        var max = (double)sum;

        for (var i = k; i < nums.Length; i++)
        {
            sum -= nums[i - k];
            sum += nums[i];
            max = Math.Max(max, sum);
        }

        return max / k;
    }
}