public class Solution
{
    public int[] EvenOddBit(int n) =>
    [
        BitOperations.PopCount((uint)n & 0b01010101010101010101010101010101),
        BitOperations.PopCount((uint)n & 0b10101010101010101010101010101010)
    ];
}