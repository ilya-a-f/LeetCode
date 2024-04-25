public class Solution
{
    public int[] EvenOddBit(int n) =>
    [
        BitOperations.PopCount((uint)n & 0b0101010101),
        BitOperations.PopCount((uint)n & 0b1010101010)
    ];
}