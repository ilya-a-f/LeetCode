public class Solution
{
    public int[] LargestSubarray(int[] nums, int k)
    {
        var seg = new ArraySegment<int>(nums, 0, nums.Length - k + 1);
        var max = seg.Max();
        var idx = Array.IndexOf(nums, max);
        return nums[idx..(idx + k)];
    }
}