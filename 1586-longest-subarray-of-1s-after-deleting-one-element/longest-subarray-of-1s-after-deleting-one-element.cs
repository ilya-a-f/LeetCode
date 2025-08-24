public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var result = 0;
        var lastZero = -1;

        for (int end = 0, beg = 0; end < nums.Length; end++)
        {
            if (nums[end] == 0)
            {
                beg = lastZero + 1;
                lastZero = end;
            }

            result = Math.Max(result, end - beg);
        }

        return result;
    }
}