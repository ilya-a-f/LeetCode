public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var c = 0;
        var m = nums.Max();
        return nums.Max(n => n == m ? c += 1 : c = 0);
    }
}