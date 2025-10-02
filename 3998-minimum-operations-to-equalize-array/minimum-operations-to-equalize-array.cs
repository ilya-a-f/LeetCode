public class Solution
{
    public int MinOperations(ReadOnlySpan<int> nums) =>
        nums.IndexOfAnyExcept(nums[0]) == -1 ? 0 : 1;
}