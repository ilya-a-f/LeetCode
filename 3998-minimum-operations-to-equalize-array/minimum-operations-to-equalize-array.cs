public class Solution
{
    public int MinOperations(int[] nums) =>
        nums.AsSpan().LastIndexOfAnyExcept(nums[0]) == -1 ? 0 : 1;
}