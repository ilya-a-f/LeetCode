public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit)
    {
        Array.Reverse(nums);
        var xor = nums.Aggregate((a, n) => a ^ n);
        return nums.Select(num => (xor ^= num) ^ ((1 << maximumBit) - 1) ^ num).ToArray();
    }
}