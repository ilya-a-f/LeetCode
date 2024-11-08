public class Solution
{
    public int[] GetMaximumXor(int[] nums, int maximumBit, int xor = 0) => nums
        .Select(num => xor ^= num)
        .Select(num => ((1 << maximumBit) - 1) ^ num)
        .Reverse()
        .ToArray();
}