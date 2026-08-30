public class Solution
{
    const int Modulus = 1_000_000_007;

    public int SumDecoded(long[] nums)
    {
        var result = 0L;

        foreach (var num in nums)
            result += Decode(num);

        return (int)(result % Modulus);
    }

    long Decode(long num)
    {
        var (d, width) = long.DivRem(num, 10);
        var length = (long)Math.Log10(d) + 1;
        var power = (long)Math.Pow(10, length - width);
        var (x, y) = long.DivRem(d, power);
        return ModPow(x, y, Modulus);
    }

    long ModPow(long x, long y, int mod)
    {
        var res = 1L;

        while (y > 0)
        {
            if ((y & 1) != 0)
                res = (res * x) % mod;

            x = (x * x) % mod;
            y = y >> 1;
        }

        return res;
    }
}