public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit, int xor = 0) => nums
        .Select(num => (xor ^= num) ^ ((1 << maximumBit) - 1)).Reverse().ToArray();
}