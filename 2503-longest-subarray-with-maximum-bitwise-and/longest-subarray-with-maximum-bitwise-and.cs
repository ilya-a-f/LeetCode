public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var len = 0;
        var res = 0;
        var max = nums.Max();

        foreach (var num in nums)
        {
            len = num == max ? len + 1 : 0;
            res = Math.Max(res, len);
        }

        return res;
    }
}