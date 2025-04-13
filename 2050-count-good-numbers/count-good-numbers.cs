public class Solution
{
    const int Modulo = 1_000_000_007;

    public int CountGoodNumbers(long n)
    {
        var res = pow(20, n / 2, Modulo);

        if (long.IsOddInteger(n))
            res = res * 5 % Modulo;

        return (int)res;
    }

    public long pow(long a, long b, long mod)
    {
        var res = 1L;

        if (b == 0)
            return res;

        while (b > 0)
        {
            if ((b & 1) != 0)
                res = res * a % mod;

            a = a * a % mod;
            b >>>= 1;
        }

        return res;
    }
}