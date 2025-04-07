public class Solution
{
    public int SubsetXORSum(ReadOnlySpan<int> nums, int xor = 0) => nums switch
    {
        [] => xor,
        [var num, ..] => SubsetXORSum(nums[1..], xor ^ num) + SubsetXORSum(nums[1..], xor),
    };
}