public class Solution
{
    const int modulo = 1_000_000_007;

    public int NumPrimeArrangements(int n)
    {
        var count = Enumerable.Range(1, n).Count(IsPrime);
        var result = Factorial(count) * Factorial(n - count);
        return (int)(result % modulo);
    }

    public bool IsPrime(int n)
    {
        if (n == 1)
            return false;

        for (var i = 2; i <= n / 2; i++)
            if (n % i == 0)
                return false;

        return true;
    }

    public long Factorial(int n)
    {
        var result = 1L;

        for (var i = 2; i <= n; i++)
        {
            result *= i;
            result %= modulo;
        }

        return result;
    }
}