public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var len = 0;
        var max = nums.Max();
        return nums.Max(num => len = (num == max) ? len + 1 : 0);
    }
}