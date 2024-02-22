public class Solution
{
    public uint reverseBits(uint n)
    {
        var result = 0U;

        for (var i = 0; i < sizeof(uint) * 8; i++)
        {
            result <<= 1;
            result |= n >> i & 1;
        }

        return result;
    }
}