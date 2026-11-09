public class Solution
{
    const int MaxN = 1_000;
    static List<int> primes = BuildPrimes();
    static List<int> primesSum = BuildPrimesSum();

    static List<int> BuildPrimes()
    {
        var isPrime = new BitArray(MaxN + 1);
        var primes = new List<int>();
        isPrime.SetAll(true);

        for (var i = 2; i <= MaxN; i++)
        {
            if (isPrime[i])
                primes.Add(i);
            else
                continue;

            for (var j = i * i; j <= MaxN; j += i)
                isPrime[j] = false;
        }

        return primes;
    }

    static List<int> BuildPrimesSum()
    {
        var primesSum = new List<int>([0]);

        foreach (var prime in primes)
            primesSum.Add(primesSum[^1] + prime);

        return primesSum;
    }

    public int SumOfPrimesInRange(int n)
    {
        var reverse = 0;

        for (var tmp = n; tmp > 0; tmp /= 10)
            reverse = reverse * 10 + tmp % 10;

        var min = Math.Min(n, reverse);
        var max = Math.Max(n, reverse);

        var i = primes.BinarySearch(min);
        var j = primes.BinarySearch(max);
        var from = Math.Max(i, ~i);
        var to = Math.Abs(j + 1);
        return primesSum[to] - primesSum[from];
    }
}