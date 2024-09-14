public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        var count = 0;
        var max = nums.Max();
        return nums.Max(num => num == max ? count += 1 : count = 0);
    }
}