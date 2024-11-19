public class Solution
{
    public int CountPrimes(int n)
    {
        var count = 0;
        var limit = (int)Math.Sqrt(n);
        var primes = new BitArray(n, true);

        for (var i = 2; i < n; i++)
        {
            if (primes[i])
            {
                count += 1;

                for (var j = i * i; i <= limit && j < n; j += i)
                    primes[j] = false;
            }
        }

        return count;
    }
}