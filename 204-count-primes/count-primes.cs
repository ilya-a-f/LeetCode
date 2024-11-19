public class Solution
{
    public int CountPrimes(int n)
    {
        var count = 0;
        var primes = new BitArray(n, true);

        for (var i = 2; i < n; i++)
        {
            if (primes[i])
            {
                count += 1;

                for (long j = 1L * i * i; j < n; j += i)
                    primes[(int)j] = false;
            }
        }

        return count;
    }
}