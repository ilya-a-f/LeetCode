public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var result = 0;
        var current = 0;
        var max = int.MinValue;

        foreach (var num in nums)
        {
            if (max < num)
            {
                max = num;
                result = current = 1;
            }
            else if (max == num)
            {
                current += 1;
                result = Math.Max(result, current);
            }
            else
            {
                current = 0;
            }
        }

        return result;
    }
}