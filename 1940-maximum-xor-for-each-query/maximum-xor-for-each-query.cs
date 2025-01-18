public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit, int xor = 0) =>
        nums.Select(num => (1 << maximumBit) - (xor ^= num) - 1).Reverse().ToArray();
}