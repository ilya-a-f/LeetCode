public class Solution
{
    public int MaxSubArray(int[] nums)
    {
        var sum = 0;
        var max = int.MinValue;

        foreach (var num in nums)
        {
            max = Math.Max(sum + num, max);
            sum = Math.Max(sum + num, 0);
        }

        return max;
    }
}