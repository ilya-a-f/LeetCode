public class Solution
{
    public int MaxSubArray(int[] nums)
    {
        var sum = 0;
        var max = int.MinValue;

        foreach (var num in nums)
        {
            max = Math.Max(max, sum + num);
            sum = Math.Max(0, sum + num);
        }

        return max;
    }
}