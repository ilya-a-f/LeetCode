public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var n = 0;
        var max = nums.Max();
        return nums.Max(num => (num == max) ? ++n : n = 0);
    }
}