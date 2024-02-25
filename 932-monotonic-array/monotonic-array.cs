public class Solution
{
    public bool IsMonotonic(int[] nums) =>
        Enumerable.Range(1, nums.Length - 1).All(i => nums[i - 1] <= nums[i]) ||
        Enumerable.Range(1, nums.Length - 1).All(i => nums[i - 1] >= nums[i]);
}