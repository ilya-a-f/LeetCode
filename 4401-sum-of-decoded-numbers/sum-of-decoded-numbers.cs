public class Solution
{
    const int Modulus = 1_000_000_007;

    public int SumDecoded(long[] nums)
    {
        var result = BigInteger.Zero;

        foreach (var num in nums)
            result += Decode(num);

        return (int)(result % Modulus);
    }

    BigInteger Decode(long num)
    {
        var (d, width) = long.DivRem(num, 10);
        var length = (int)Math.Log10(d) + 1;
        var power = (int)Math.Pow(10, length - width);
        var (x, y) = BigInteger.DivRem(d, power);
        return BigInteger.ModPow(x, y, Modulus);
    }
}