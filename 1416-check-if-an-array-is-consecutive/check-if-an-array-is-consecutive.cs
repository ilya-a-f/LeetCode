public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        Array.Sort(nums);
        var prev = nums[0];
        return Array.TrueForAll(nums, n => prev++ == n);
    }
}