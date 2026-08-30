public class Solution
{
    public int SumDecoded(long[] nums)
    {
        var result = 0;

        foreach (var num in nums)
        {
            result += Decode(num);
            result %= 1_000_000_007;
        }

        return result;
    }

    int Decode(long num)
    {
        var width = (int)(num % 10);
        Span<char> buf = stackalloc char[20];
        (num / 10).TryFormat(buf, out var length);

        var x = 0;
        var y = 0;

        for (var i = 0; i < width; i++)
            x = x * 10 + buf[i] - '0';

        for (var i = width; i < length; i++)
            y = y * 10 + buf[i] - '0';

        return (int)BigInteger.ModPow(x, y, 1_000_000_007);
    }
}