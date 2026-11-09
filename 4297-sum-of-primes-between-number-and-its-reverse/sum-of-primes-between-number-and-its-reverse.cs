public class Solution
{
    const int MaxN = 1_000;
    static List<int> primes = [];
    static List<int> prefixSum = [0];

    static Solution()
    {
        var isPrime = new BitArray(MaxN + 1, true);
        //isPrime.SetAll(true);
        //prefixSum.Add(0);

        // sieve of eratosthenes
        for (var i = 2; i <= MaxN; i++)
        {
            if (!isPrime[i])
                continue;

            primes.Add(i);
            prefixSum.Add(prefixSum[^1] + i);

            for (var j = i * i; j <= MaxN; j += i)
                isPrime[j] = false;
        }
    }

    public int SumOfPrimesInRange(int n)
    {
        var reverse = 0;

        for (var tmp = n; tmp > 0; tmp /= 10)
            reverse = reverse * 10 + tmp % 10;

        var min = Math.Min(n, reverse);
        var i = primes.BinarySearch(min);
        var beg = Math.Max(i, ~i); // lower bound

        var max = Math.Max(n, reverse);
        var j = primes.BinarySearch(max);
        var end = Math.Abs(j + 1); // upper bound

        return prefixSum[end] - prefixSum[beg];
    }
}