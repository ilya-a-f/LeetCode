public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var n = 0;
        var max = nums.Max();
        return nums.Max(num => n = (num == max) ? n + 1 : 0);
    }
}