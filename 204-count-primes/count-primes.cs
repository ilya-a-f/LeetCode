public class Solution
{
    const int MaxN = 5 * 1_000_000;
    static List<int> primes = new();

    static Solution()
    {
        var prime = new BitArray(MaxN + 1);
        var sqrt = Math.Sqrt(MaxN);
        prime.SetAll(true);
        primes.Add(2);

        for (var i = 3; i <= MaxN; i += 2)
        {
            if (prime[i])
                primes.Add(i);

            if (!prime[i] || i > sqrt)
                continue;

            for (var j = i * i; j < MaxN; j += i + i)
                prime[j] = false;
        }
    }

    public int CountPrimes(int n) => primes.BinarySearch(n) switch
    {
        var i when i >= 0 => i,
        var i when i < 0 => ~i,
    };
}