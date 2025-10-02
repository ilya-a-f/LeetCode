public class Solution
{
    public int MinOperations(ReadOnlySpan<int> nums) =>
        !nums.IsEmpty && nums.ContainsAnyExcept(nums[0]) ? 1 : 0;
}