public class Solution
{
    public int[] LargestSubarray(int[] nums, int k)
    {
        var i = Enumerable
            .Range(0, nums.Length - k + 1)
            .MaxBy(i => nums[i]);

        return nums[i..(i + k)];
    }
}