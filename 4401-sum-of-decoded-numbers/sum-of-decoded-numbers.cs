public class Solution
{
    const int Modulus = 1_000_000_007;

    public int SumDecoded(long[] nums) =>
        (int)(nums.Sum(Decode) % Modulus);

    long Decode(long num)
    {
        var (x, y) = (0, 0);
        var width = (int)(num % 10);
        Span<char> buf = stackalloc char[20];
        (num / 10).TryFormat(buf, out var length);

        for (var i = 0; i < width; i++)
            x = x * 10 + buf[i] - '0';

        for (var i = width; i < length; i++)
            y = y * 10 + buf[i] - '0';

        return (long)BigInteger.ModPow(x, y, Modulus);
    }
}