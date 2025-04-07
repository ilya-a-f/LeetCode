public class Solution
{
    public int SubsetXORSum(ReadOnlySpan<int> nums, int xor = 0) =>
        nums.IsEmpty ? xor : SubsetXORSum(nums[1..], xor ^ nums[0]) + SubsetXORSum(nums[1..], xor);
}