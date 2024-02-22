public class Solution
{
    public uint reverseBits(uint n) =>
        Enumerable.Range(0, sizeof(uint) * 8)
            .Aggregate(0U, (r, i) => (r << 1) | (n >> i & 1));
}