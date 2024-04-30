public class Solution
{
    const int modulo = 1_000_000_007;

    public int NumPrimeArrangements(int n)
    {
        var count = Enumerable.Range(1, n).Count(IsPrime);
        var result = 1L * Factorial(count) * Factorial(n - count) % modulo;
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

    public int Factorial(int n)
    {
        var result = 1L;

        for (var i = 2; i <= n; i++)
        {
            result *= i;
            result %= modulo;
        }

        return (int)result;
    }
}