public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var result = 0;
        var start = 0;
        var zero = -1;

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] == 0)
            {
                start = zero + 1;
                zero = i;
            }

            result = Math.Max(result, i - start);
        }

        return result;
    }
}