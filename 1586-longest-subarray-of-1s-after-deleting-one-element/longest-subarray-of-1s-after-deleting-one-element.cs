public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var result = 0;
        var start = 0;
        var lastZero = -1;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 0)
            {
                start = lastZero + 1;
                lastZero = i;
            }

            result = Math.Max(result, i - start);
        }

        return result;
    }
}