public class Solution
{
    const int Modulo = 1_000_000_007;

    public int CountGoodNumbers(long n)
    {
        var result = 1L;
        result *= pow(5, (n + 1) / 2, Modulo);
        result *= pow(4, n / 2, Modulo);
        return (int)(result % Modulo);
    }

    public long pow(long a, long b, long mod)
    {
        var res = 1L;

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