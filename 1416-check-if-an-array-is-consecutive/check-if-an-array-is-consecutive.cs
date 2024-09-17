public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var index = 0;
        Array.Sort(nums);
        return Array.TrueForAll(nums, n => n == nums[0] + index++);
    }
}