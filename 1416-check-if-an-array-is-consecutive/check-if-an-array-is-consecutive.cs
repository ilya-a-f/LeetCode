public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        Array.Sort(nums);
        return Array.TrueForAll(nums, n => n == nums[0]++);
    }
}