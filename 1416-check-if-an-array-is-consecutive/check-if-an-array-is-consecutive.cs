public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        Array.Sort(nums);
        var next = nums[0];
        return Array.TrueForAll(nums, n => n == next++);
    }
}