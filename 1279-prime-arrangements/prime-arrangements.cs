public class Solution
{
    const int module = 1_000_000_007;

    public int NumPrimeArrangements(int n)
    {
        var count = Enumerable.Range(1, n).Count(IsPrime);
        var result = 1L;

        for (var i = 1; i <= count; i++)
        {
            result *= i;
            result %= module;
        }

        for (var i = 1; i <= n - count; i++)
        {
            result *= i;
            result %= module;
        }

        return (int)result;
    }

    public bool IsPrime(int n)
    {
        if (n == 1)
            return false;

        for (var i = 2; i < n; i++)
            if (n % i == 0)
                return false;

        return true;
    }
}