public class Solution
{
    const int size = sizeof(uint) * 8;

    public uint reverseBits(uint n) =>
        Enumerable.Range(0, size)
            .Aggregate(0U, (acc, i) =>
                acc |= (n >> i & 1) << (size - 1 - i));
}