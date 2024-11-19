public class Solution
{
    public int CountPrimes(int n)
    {
        if (n <= 2)
            return 0;

        var primes = new BitArray(n, true);
        primes[0] = primes[1] = false;

        for (var i = 2; i * i < n; i++)
        {
            if (primes[i])
                for (var j = i * i; j < n; j += i)
                    primes[j] = false;
        }

        var count = 0;
        foreach (bool isPrime in primes)
            count += isPrime ? 1 : 0;

        return count;
    }
}