public class Solution
{
    public int[] EvenOddBit(int n) =>
    [
        BitOperations.PopCount((uint)n & 0x55555555),
        BitOperations.PopCount((uint)n & 0xAAAAAAAA)
    ];
}