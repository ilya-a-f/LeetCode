public class Solution
{
    public int[] LargestSubarray(int[] nums, int k)
    {
        var max = nums.Take(nums.Length - k + 1).Max();
        var index = Array.IndexOf(nums, max);
        return nums[index..(index + k)];
    }
}