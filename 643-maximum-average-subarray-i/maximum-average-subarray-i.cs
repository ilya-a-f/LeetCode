public class Solution
{
    public double FindMaxAverage(int[] nums, int k)
    {
        var sum = nums.Take(k).Sum(Convert.ToDouble);
        var max = sum;

        for (var i = k; i < nums.Length; i++)
        {
            sum += nums[i];
            sum -= nums[i - k];
            max = Math.Max(max, sum);
        }

        return max / k;
    }
}