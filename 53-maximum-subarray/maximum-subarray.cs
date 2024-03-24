public class Solution
{
    public int MaxSubArray(int[] nums)
    {
        var sum = 0;
        var max = 0;

        foreach (var num in nums)
        {
            sum = Math.Max(0, sum + num);
            max = Math.Max(max, sum);
        }

        return max != 0 ? max : nums.Max();
    }
}