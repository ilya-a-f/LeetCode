public class Solution
{
    const int Modulus = 1_000_000_007;

    public int SumDecoded(long[] nums) =>
        (int)(nums.Sum(Decode) % Modulus);

    long Decode(long num)
    {
        var (x, y) = (0, 0);
        var (d, width) = long.DivRem(num, 10);
        var length = (int)Math.Log10(d) + 1;
        Span<char> buf = stackalloc char[length];
        (num / 10).TryFormat(buf, out _);

        for (int i = 0; i < width; i++)
            x = x * 10 + buf[i] - '0';

        for (int i = (int)width; i < length; i++)
            y = y * 10 + buf[i] - '0';

        return (long)BigInteger.ModPow(x, y, Modulus);
    }
}