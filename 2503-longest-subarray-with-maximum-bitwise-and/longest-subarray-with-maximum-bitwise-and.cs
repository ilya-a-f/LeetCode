public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        int max = int.MinValue;
        int result = 0, current = 0;

        foreach (var num in nums)
        {
            if (max < num)
            {
                max = num;
                result = current = 0;
            }

            current = max == num ? current += 1 : 0;
            result = Math.Max(result, current);
        }

        return result;
    }
}